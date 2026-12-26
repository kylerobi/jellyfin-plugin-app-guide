using MediaBrowser.Model.Plugins;

namespace Jellyfin.Plugin.AppGuide.Configuration;

public class PluginConfiguration : BasePluginConfiguration
{
    /// <summary>Gets or sets the page heading. Blank = the built-in one.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the text under the heading. Blank = a short default.</summary>
    public string Intro { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the devices the administrator changed. A device that isn't here uses the built-in apps, so it keeps
    /// following plugin updates.
    /// </summary>
    public List<DeviceApps> Devices { get; set; } = new();

    /// <summary>Gets or sets a value indicating whether the page shows how to add the website to a home screen.</summary>
    public bool ShowWebApp { get; set; } = true;

    /// <summary>
    /// Gets or sets the public Jellyfin address shown to people (and linked for the home-screen steps).
    /// Blank = the address the page was opened on.
    /// </summary>
    public string PublicUrl { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether the sign-in page gets a link to the guide.</summary>
    public bool ShowLoginLink { get; set; }

    /// <summary>Gets or sets the sign-in link text. Blank = the built-in one.</summary>
    public string LoginLinkText { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether Custom Menu Links gets a guide link for the sidebar.</summary>
    public bool SidebarLink { get; set; }

    /// <summary>Gets or sets a value indicating whether Account Requests' approval email gets a guide link.</summary>
    public bool ApprovalEmailLink { get; set; }

    /// <summary>Gets or sets a value indicating whether Account Requests' welcome guide gets a step with a guide link.</summary>
    public bool WelcomeGuideLink { get; set; }

    /// <summary>Gets or sets a value indicating whether Wizarr Invites shows a guide link on its sign-up steps.</summary>
    public bool InviteLink { get; set; }

    /// <summary>
    /// Gets or sets CSS added after the guide's own styles. Anyone who opens the guide downloads it, so it must not
    /// contain anything private.
    /// </summary>
    public string CustomCss { get; set; } = string.Empty;
}

/// <summary>The administrator's choices for one device.</summary>
public class DeviceApps
{
    /// <summary>Gets or sets the device, e.g. "iphone" or "roku".</summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether the guide leaves this device out.</summary>
    public bool Hidden { get; set; }

    /// <summary>Gets or sets the apps, the recommended one first.</summary>
    public List<GuideApp> Apps { get; set; } = new();
}

/// <summary>One app.</summary>
public class GuideApp
{
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the store or download link. Only http and https links get a button.</summary>
    public string Url { get; set; } = string.Empty;

    /// <summary>Gets or sets a short note shown with the app.</summary>
    public string Note { get; set; } = string.Empty;
}
