using MediaBrowser.Model.Plugins;

namespace Jellyfin.Plugin.AppGuide.Configuration;

public class PluginConfiguration : BasePluginConfiguration
{
    /// <summary>Gets or sets the page heading. Blank = "Get the app".</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the text under the heading. Blank = a short default.</summary>
    public string Intro { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the recommended players, one per line as <c>Name | Devices | Link | Note</c> (Link and Note optional).
    /// Blank = the built-in list.
    /// </summary>
    public string Apps { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether the page shows how to add the website to a home screen.</summary>
    public bool ShowWebApp { get; set; } = true;

    /// <summary>
    /// Gets or sets the public Jellyfin address shown to people (and linked for the home-screen steps).
    /// Blank = the address the page was opened on.
    /// </summary>
    public string PublicUrl { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether the sign-in page gets a link to the guide.</summary>
    public bool ShowLoginLink { get; set; }

    /// <summary>Gets or sets the sign-in link text. Blank = "Which app should I use?".</summary>
    public string LoginLinkText { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets CSS added after the guide's own styles. Anyone who opens the guide downloads it, so it must not
    /// contain anything private.
    /// </summary>
    public string CustomCss { get; set; } = string.Empty;
}
