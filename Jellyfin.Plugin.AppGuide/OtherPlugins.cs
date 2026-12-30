using System.Collections;
using Jellyfin.Plugin.AppGuide.Configuration;
using MediaBrowser.Common.Net;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Controller;
using MediaBrowser.Controller.Configuration;
using MediaBrowser.Controller.Plugins;
using MediaBrowser.Model.Plugins;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.AppGuide;

/// <summary>
/// Puts a link to the guide in the settings of other plugins: the sidebar (Tabs and Menus, or the older Custom Menu Links) and the approval email and
/// welcome guide (Account Requests). Wizarr Invites has its own setting for the guide. Plugins can't reference each other's DLLs,
/// so their settings are reached by name. A link is only taken out again when its box is unticked, and nothing else in
/// those settings is touched.
/// </summary>
internal static class OtherPlugins
{
    /// <summary>
    /// The plugins that can show a link in the sidebar, with their list of links. Custom Menu Links was merged into Tabs
    /// and Menus (whose DLL is still called CustomTabs), so that one comes first while both are loaded.
    /// </summary>
    private static readonly (string Plugin, string Setting)[] MenuLinks = [("CustomTabs", "MenuLinks"), ("CustomMenuLinks", "Links")];

    private const string AccountRequests = "AccountRequests";
    private const string Wizarr = "Wizarr";
    private const string LinkText = "Get the apps";

    private const string EmailStart = "<!-- app-guide:start -->";
    private const string EmailEnd = "<!-- app-guide:end -->\n";
    private const string PasswordResetNote = "{passwordResetNote}";
    private const string EmailBlock = EmailStart
        + "<p style=\"margin:10px 0 0;color:#777;font-size:14px\">Watching on a phone or TV? <a href=\"{serverUrl}/guide\" style=\"color:{accentColor}\">Get the apps</a> for your devices.</p>"
        + EmailEnd;

    private const string WelcomeLink = "{serverUrl}/guide";
    private const string WelcomeText = "## Watch on your devices\n\nPick your phone, TV or computer and follow a few short steps.\n\n[[button:Get the apps|" + WelcomeLink + "]]";

    private static readonly object Gate = new();

    /// <summary>Which of the other plugins are here: "ready", "missing", or "old" when the installed version can't take the link.</summary>
    internal static object States() => new
    {
        SidebarLink = State(MenuPlugin().Plugin, MenuPlugin().Setting),
        ApprovalEmailLink = State(AccountRequests, "ApproveBody"),
        WelcomeGuideLink = State(AccountRequests, "WelcomeSteps"),
        InviteSteps = State(Wizarr, "GuideMode")
    };

    /// <summary>Adds the links that are switched on, and removes those that were switched off since <paramref name="before"/>.</summary>
    internal static void Apply(PluginConfiguration? before, PluginConfiguration now, string? baseUrl, ILogger logger)
    {
        var menuUrl = (baseUrl ?? string.Empty).Trim().TrimEnd('/') + "/guide";
        lock (Gate)
        {
            var (menuPlugin, menuSetting) = MenuPlugin();
            Change(menuPlugin, now.SidebarLink, before?.SidebarLink, (c, on) => SetMenuLink(c, menuSetting, menuUrl, on), logger);
            Change(AccountRequests, now.ApprovalEmailLink, before?.ApprovalEmailLink, SetEmail, logger);
            Change(AccountRequests, now.WelcomeGuideLink, before?.WelcomeGuideLink, SetWelcomeStep, logger);
        }
    }

    private static void Change(string plugin, bool on, bool? wasOn, Func<object, bool, bool> set, ILogger logger)
    {
        if (!on && wasOn != true)
        {
            return;
        }

        try
        {
            if (Find(plugin) is { } p && set(p.Configuration, on))
            {
                p.UpdateConfiguration(p.Configuration);
                logger.LogInformation("{Action} the guide link in {Plugin}", on ? "Added" : "Removed", plugin);
            }
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Could not change the guide link in {Plugin}", plugin);
        }
    }

    /// <summary>The first of the sidebar plugins that is here. Custom Tabs before version 2.1 has no list of links, so it doesn't count.</summary>
    private static (string Plugin, string Setting) MenuPlugin()
    {
        foreach (var candidate in MenuLinks)
        {
            if (State(candidate.Plugin, candidate.Setting) == "ready")
            {
                return candidate;
            }
        }

        return MenuLinks[^1];
    }

    private static IHasPluginConfiguration? Find(string plugin) => AppDomain.CurrentDomain.GetAssemblies()
        .Where(a => a.GetName().Name == "Jellyfin.Plugin." + plugin)
        .Select(a => (a.GetType("Jellyfin.Plugin." + plugin + ".Plugin") ?? a.GetType("Jellyfin.Plugin." + plugin + "." + plugin + "Plugin"))?.GetProperty("Instance")?.GetValue(null) as IHasPluginConfiguration)
        .FirstOrDefault(p => p is not null);

    private static string State(string plugin, string setting) =>
        Find(plugin) is not { } p ? "missing" : p.Configuration.GetType().GetProperty(setting) is null ? "old" : "ready";

    private static T Get<T>(object o, string name) => (T)o.GetType().GetProperty(name)!.GetValue(o)!;

    private static void Set(object o, string name, object value) => o.GetType().GetProperty(name)!.SetValue(o, value);

    /// <summary>A link to the guide that's already there is left as it is, so its name, icon and place can be changed.</summary>
    private static bool SetMenuLink(object config, string setting, string url, bool on) => SetEntry(
        config,
        setting,
        x => string.Equals(Get<string?>(x, "Url")?.Trim(), url, StringComparison.OrdinalIgnoreCase),
        new() { ["Name"] = LinkText, ["Icon"] = "devices", ["Url"] = url },
        on);

    private static bool SetWelcomeStep(object config, bool on) => SetEntry(
        config,
        "WelcomeSteps",
        x => Get<string?>(x, "Markdown")?.Contains(WelcomeLink, StringComparison.OrdinalIgnoreCase) == true,
        new() { ["Title"] = LinkText, ["Markdown"] = WelcomeText },
        on);

    private static bool SetEntry(object config, string listName, Func<object, bool> isOurs, Dictionary<string, object> values, bool on)
    {
        var list = Get<IList>(config, listName);
        if (list.Cast<object>().Any(isOurs) == on)
        {
            return false;
        }

        // A changed copy, as a page may be reading the current list.
        var copy = (IList)Activator.CreateInstance(list.GetType())!;
        foreach (var item in list)
        {
            if (on || !isOurs(item))
            {
                copy.Add(item);
            }
        }

        if (on)
        {
            var added = Activator.CreateInstance(list.GetType().GetGenericArguments()[0])!;
            foreach (var (name, value) in values)
            {
                Set(added, name, value);
            }

            copy.Add(added);
        }

        Set(config, listName, copy);
        return true;
    }

    private static bool SetEmail(object config, bool on)
    {
        var body = Get<string>(config, "ApproveBody");
        var updated = UpdateEmail(body, on);
        if (updated == body)
        {
            return false;
        }

        Set(config, "ApproveBody", updated);
        return true;
    }

    /// <summary>Adds or removes the guide line. Removing it gives back exactly the text it was added to.</summary>
    internal static string UpdateEmail(string body, bool on)
    {
        // The line break after the end marker may have been edited away or saved as \r\n.
        var start = body.IndexOf(EmailStart, StringComparison.Ordinal);
        if (on)
        {
            if (start >= 0)
            {
                return body;
            }

            var note = body.IndexOf(PasswordResetNote, StringComparison.OrdinalIgnoreCase);
            return note >= 0 ? body.Insert(note, EmailBlock) : body + EmailBlock;
        }

        var marker = EmailEnd.TrimEnd();
        var end = start < 0 ? -1 : body.IndexOf(marker, start, StringComparison.Ordinal);
        if (end < 0)
        {
            return body;
        }

        end += marker.Length;
        end += body.AsSpan(end).StartsWith("\r\n") ? 2 : body.AsSpan(end).StartsWith("\n") ? 1 : 0;
        return body.Remove(start, end - start);
    }
}

/// <summary>Registers <see cref="LinksStartup"/> with Jellyfin.</summary>
public class PluginServiceRegistrator : IPluginServiceRegistrator
{
    public void RegisterServices(IServiceCollection serviceCollection, IServerApplicationHost applicationHost)
        => serviceCollection.AddHostedService<LinksStartup>();
}

/// <summary>
/// Re-applies the links when Jellyfin starts, e.g. after one of the other plugins was installed or the base URL changed.
/// </summary>
public class LinksStartup : IHostedService
{
    public Task StartAsync(CancellationToken cancellationToken)
    {
        Plugin.Instance?.ApplyLinks(null);
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
