using Jellyfin.Plugin.AppGuide.Configuration;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Controller.Configuration;
using MediaBrowser.Model.Plugins;
using MediaBrowser.Model.Serialization;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.AppGuide;

/// <summary>
/// A public page recommending Jellyfin apps, with steps for adding the website to a phone or tablet's home screen.
/// </summary>
public class Plugin : BasePlugin<PluginConfiguration>, IHasWebPages
{
    public const string PluginGuid = "4436b420-d0ed-41e4-8c63-80342fafaeaa";

    private readonly IServerConfigurationManager _serverConfig;
    private readonly ILogger<Plugin> _logger;

    public Plugin(
        IApplicationPaths applicationPaths,
        IXmlSerializer xmlSerializer,
        IServerConfigurationManager serverConfig,
        ILogger<Plugin> logger)
        : base(applicationPaths, xmlSerializer)
    {
        _serverConfig = serverConfig;
        WebClientPath = applicationPaths.WebPath;
        _logger = logger;
        Instance = this;
    }

    public static Plugin? Instance { get; private set; }

    public override string Name => "Jellyfin App Guide";

    public override string Description => "A public page with the Jellyfin apps you recommend and how to add your website to a phone or tablet's home screen.";

    public override Guid Id => Guid.Parse(PluginGuid);

    /// <summary>Gets a value indicating whether this server accepts Quick Connect.</summary>
    internal bool QuickConnectOn => _serverConfig.Configuration.QuickConnectAvailable;

    /// <summary>Gets the folder with Jellyfin's web client.</summary>
    internal string? WebClientPath { get; }

    /// <summary>Gets the server name from Dashboard → General, or "Jellyfin" when none is set.</summary>
    internal string ServerName => _serverConfig.Configuration.ServerName is { } name && !string.IsNullOrWhiteSpace(name) ? name.Trim() : "Jellyfin";

    public override void UpdateConfiguration(BasePluginConfiguration configuration)
    {
        base.UpdateConfiguration(configuration);
        ApplyLoginLink();
    }

    /// <summary>Adds, updates or removes the guide link in Jellyfin's login disclaimer to match the settings.</summary>
    internal void ApplyLoginLink() => LoginLink.Apply(_serverConfig, Configuration, _logger);

    public IEnumerable<PluginPageInfo> GetPages()
    {
        return new[]
        {
            new PluginPageInfo
            {
                Name = Name,
                DisplayName = "Jellyfin App Guide",
                EmbeddedResourcePath = $"{GetType().Namespace}.Web.configPage.html",
                EnableInMainMenu = true,
                MenuIcon = "phone_iphone"
            }
        };
    }
}
