using System.Net;
using Jellyfin.Plugin.AppGuide.Api;
using Jellyfin.Plugin.AppGuide.Configuration;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Net;
using MediaBrowser.Model.Branding;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.AppGuide;

/// <summary>
/// Adds (or removes) a guide link in Jellyfin's login disclaimer (Dashboard → General → Branding).
/// Only the text between the plugin's own markers is ever touched, so anything the admin wrote there stays.
/// </summary>
internal static class LoginLink
{
    internal const string StartMarker = "<!-- app-guide:start (managed by the App Guide plugin) -->";
    internal const string EndMarker = "<!-- app-guide:end -->";
    private const string BrandingKey = "branding";

    internal static void Apply(IConfigurationManager configManager, PluginConfiguration config, ILogger logger)
    {
        try
        {
            var branding = configManager.GetConfiguration<BrandingOptions>(BrandingKey);
            var block = config.ShowLoginLink ? BuildBlock(config, configManager.GetNetworkConfiguration().BaseUrl) : null;
            var updated = UpdateDisclaimer(branding.LoginDisclaimer, block);
            if (!string.Equals(updated, branding.LoginDisclaimer ?? string.Empty, StringComparison.Ordinal))
            {
                branding.LoginDisclaimer = updated;
                configManager.SaveConfiguration(BrandingKey, branding);
                logger.LogInformation(block is null ? "Removed the guide link from the login screen" : "Updated the guide link on the login screen");
            }
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Could not update the guide link on the login screen");
        }
    }

    internal static string BuildBlock(PluginConfiguration config, string? baseUrl)
    {
        var href = (baseUrl ?? string.Empty).TrimEnd('/') + "/guide";
        var text = string.IsNullOrWhiteSpace(config.LoginLinkText) ? GuidePage.DefaultLinkText : config.LoginLinkText.Trim();
        return StartMarker + "\n"
               + "<a href=\"" + WebUtility.HtmlEncode(href) + "\" style=\"color:#00a4dc\">" + WebUtility.HtmlEncode(text) + "</a>\n"
               + EndMarker;
    }

    internal static string UpdateDisclaimer(string? current, string? block)
    {
        var text = current ?? string.Empty;
        var start = text.IndexOf(StartMarker, StringComparison.Ordinal);
        if (start >= 0)
        {
            var end = text.IndexOf(EndMarker, start, StringComparison.Ordinal);
            if (end >= 0)
            {
                text = text[..start].TrimEnd() + "\n\n" + text[(end + EndMarker.Length)..].TrimStart();
            }
        }

        text = text.Trim();
        if (block is not null)
        {
            text = text.Length == 0 ? block : text + "\n\n" + block;
        }

        return text;
    }
}
