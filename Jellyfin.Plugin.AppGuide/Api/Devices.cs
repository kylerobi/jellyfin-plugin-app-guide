using Jellyfin.Plugin.AppGuide.Configuration;

namespace Jellyfin.Plugin.AppGuide.Api;

/// <summary>How a device's steps are written.</summary>
internal enum DeviceKind
{
    /// <summary>Installs from a store on the device itself; also gets the home-screen steps.</summary>
    Phone,

    /// <summary>Installs with a remote or controller, so people search the store and can use Quick Connect.</summary>
    Tv,

    /// <summary>Downloads from a website, and the browser works too.</summary>
    Computer
}

/// <summary>One device in the guide.</summary>
/// <param name="Key">Short name used in settings and in <c>/guide?device=</c>.</param>
/// <param name="Name">Name on the button.</param>
/// <param name="Noun">The device inside a sentence, after "your".</param>
/// <param name="Store">Where its apps come from.</param>
/// <param name="Kind">How its steps are written.</param>
/// <param name="Icon">SVG shapes on a 24 by 24 grid.</param>
/// <param name="Apps">The built-in recommendations, best first.</param>
internal sealed record Device(string Key, string Name, string Noun, string Store, DeviceKind Kind, string Icon, IReadOnlyList<GuideApp> Apps);

internal static class Devices
{
    private const string Tv = "<rect x='3' y='5' width='18' height='12' rx='1.5'/>";

    private const string MoonfinNote = "Free, with a modern look you can make your own.";
    private const string MoonfinApple = "https://apps.apple.com/app/moonfin/id6761283970";
    private const string MoonfinAndroid = "https://play.google.com/store/apps/details?id=org.moonfin.androidtv";
    private const string MoonfinAmazon = "https://www.amazon.com/Moonfin/dp/B0H76BG3DW";
    private const string MoonfinRoku = "https://channelstore.roku.com/details/92a83c9f4112b76a7bcee3dc076254ca:3251a91bf7af7339652d5409ccfdcb39/moonfin";
    private const string MoonfinMicrosoft = "https://apps.microsoft.com/detail/9plb327dd51d";

    /// <summary>Moonfin's page for every computer. The guide swaps it for one button per system (<see cref="MoonfinDownloads"/>).</summary>
    internal const string MoonfinComputer = "https://github.com/Moonfin-Client/Moonfin-Core/releases/latest";

    /// <summary>How to put Moonfin on TVs whose store doesn't have it. The guide writes a different install step for it.</summary>
    internal const string MoonfinManual = "https://github.com/Moonfin-Client/Smart-TV/wiki/Installation-and-Sideloading";

    internal static readonly IReadOnlyList<(string System, string Url)> MoonfinDownloads =
    [
        ("Windows", MoonfinMicrosoft),
        ("Mac", MoonfinApple),
        ("Linux", "https://flathub.org/apps/io.moonfin.moonfin")
    ];

    internal static readonly IReadOnlyList<Device> All = new List<Device>
    {
        new("iphone", "iPhone & iPad", "iPhone or iPad", "App Store", DeviceKind.Phone,
            "<rect x='7' y='2.5' width='10' height='19' rx='2.5'/><path d='M10.5 5h3'/>",
            [
                App("Moonfin", MoonfinApple, MoonfinNote + " Needs iOS 18 or newer."),
                App("Swiftfin", "https://apps.apple.com/app/swiftfin/id1604098728", "It's free and made by the Jellyfin team."),
                App("Infuse", "https://apps.apple.com/app/infuse-video-player/id1136220934", "A polished player with a free version. Some formats need a paid upgrade.")
            ]),
        new("android", "Android phone & tablet", "Android phone or tablet", "Play Store", DeviceKind.Phone,
            "<rect x='7' y='2.5' width='10' height='19' rx='2'/><path d='M12 5v.01M10.5 18.5h3'/>",
            [
                App("Moonfin", MoonfinAndroid, MoonfinNote),
                App("Jellyfin for Android", "https://play.google.com/store/apps/details?id=org.jellyfin.mobile", "It's free and made by the Jellyfin team.")
            ]),
        new("appletv", "Apple TV", "Apple TV", "App Store", DeviceKind.Tv,
            "<rect x='3' y='8' width='18' height='8' rx='2.5'/><path d='M12 12v.01'/>",
            [
                App("Neptune Media Player", "https://apps.apple.com/us/app/neptune-media-player/id6756797773", "Made for Apple TV. Free, with optional paid extras. Needs tvOS 26 or newer."),
                App("Moonfin", MoonfinApple, MoonfinNote + " Needs tvOS 18 or newer."),
                App("Swiftfin", "https://apps.apple.com/app/swiftfin/id1604098728", "It's free and made by the Jellyfin team."),
                App("Infuse", "https://apps.apple.com/app/infuse-video-player/id1136220934", "A polished player with a free version. Some formats need a paid upgrade.")
            ]),
        new("androidtv", "Android TV & Google TV", "TV or streaming box", "Play Store", DeviceKind.Tv,
            Tv + "<path d='M8 20.5h8'/>",
            [
                App("Moonfin", MoonfinAndroid, MoonfinNote),
                App("Jellyfin for Android TV", "https://play.google.com/store/apps/details?id=org.jellyfin.androidtv", "It's free and made by the Jellyfin team.")
            ]),
        new("firetv", "Fire TV", "Fire TV", "Amazon Appstore", DeviceKind.Tv,
            "<rect x='8.5' y='7' width='7' height='14' rx='1.5'/><path d='M10.5 7V3h3v4M12 10.5v.01'/>",
            [
                App("Moonfin", MoonfinAmazon, MoonfinNote),
                App("Jellyfin for Android TV", "https://www.amazon.com/gp/aw/d/B07TX7Z725", "It's free and made by the Jellyfin team. Some of the newest Fire TV Sticks can't run it.")
            ]),
        new("roku", "Roku", "Roku", "Channel Store", DeviceKind.Tv,
            "<rect x='8' y='2.5' width='8' height='19' rx='2.5'/><circle cx='12' cy='8' r='2'/><path d='M10.7 13.5v.01M13.3 13.5v.01M10.7 16.5v.01M13.3 16.5v.01'/>",
            [
                App("Moonfin", MoonfinRoku, MoonfinNote),
                App("Jellyfin", "https://channelstore.roku.com/details/592369/jellyfin", "It's free and made by the Jellyfin team.")
            ]),
        new("samsung", "Samsung TV", "Samsung TV", "Samsung app store", DeviceKind.Tv,
            Tv + "<path d='M9 17l-1.5 3.5M15 17l1.5 3.5'/>",
            [
                App("Jellyfin", "https://www.samsung.com/us/tvs/smart-tv/samsung-tv-apps-detail/?appId=3202007021208", "It's free and made by the Jellyfin team. You need a TV from about 2021 or newer."),
                App("Moonfin", MoonfinManual, "Free, and lets you request movies and shows if this server offers it. Setting it up takes a computer.")
            ]),
        new("lg", "LG TV", "LG TV", "LG Content Store", DeviceKind.Tv,
            Tv + "<path d='M12 17v3.5M8 20.5h8'/>",
            [
                App("Jellyfin", "https://us.lgappstv.com/main/tvapp/detail?appId=1030579", "It's free and made by the Jellyfin team."),
                App("Moonfin", MoonfinManual, "Free, and lets you request movies and shows if this server offers it. Setting it up takes a computer.")
            ]),
        new("computer", "Windows, Mac & Linux", "computer", "website", DeviceKind.Computer,
            "<rect x='4.5' y='5' width='15' height='10.5' rx='1.5'/><path d='M2.5 19h19'/>",
            [
                App("Moonfin", MoonfinComputer, MoonfinNote + " Plays more file formats than a browser can."),
                App("Jellyfin desktop app", "https://jellyfin.org/downloads", "Free, and it plays more file formats than a browser can.")
            ]),
        new("xbox", "Xbox", "Xbox", "Microsoft Store", DeviceKind.Tv,
            "<path d='M7.5 7h9a4.5 4.5 0 0 1 4.4 3.6l.9 4.6a2.4 2.4 0 0 1-4.2 2L15.7 15H8.3l-1.9 2.2a2.4 2.4 0 0 1-4.2-2l.9-4.6A4.5 4.5 0 0 1 7.5 7zM8 9.7v2.6M6.7 11h2.6M15.5 10v.01M17 12v.01'/>",
            [
                App("Moonfin", MoonfinMicrosoft, MoonfinNote),
                App("Jellyfin", "https://apps.microsoft.com/detail/9P2DRTG62QF8", "It's free and made by the Jellyfin team.")
            ])
    };

    private static GuideApp App(string name, string url, string note) => new() { Name = name, Url = url, Note = note };

    /// <summary>The device's apps and whether it is shown: the administrator's version if they changed it.</summary>
    internal static (bool Shown, IReadOnlyList<GuideApp> Apps) For(Device device, PluginConfiguration cfg)
    {
        var own = cfg.Devices.Find(d => string.Equals(d.Key, device.Key, StringComparison.OrdinalIgnoreCase));
        return own is null
            ? (true, device.Apps)
            : (!own.Hidden, own.Apps.Where(a => !string.IsNullOrWhiteSpace(a.Name)).ToList());
    }

    /// <summary>
    /// Guesses the visitor's device from the browser, so the guide opens on it. A wrong guess only means one more tap
    /// (an iPad calls itself a Mac, for example).
    /// </summary>
    internal static string Guess(string? userAgent)
    {
        var ua = userAgent ?? string.Empty;
        bool Has(string s) => ua.Contains(s, StringComparison.OrdinalIgnoreCase);

        // Most specific first: TV browsers also claim to be Android or Linux.
        return Has("iPhone") || Has("iPad") ? "iphone"
            : Has("Xbox") ? "xbox"
            : Has("Tizen") || Has("SMART-TV") ? "samsung"
            : Has("Web0S") || Has("webOS") ? "lg"
            : Has("Roku") ? "roku"
            : Has("; AFT") ? "firetv"
            : Has("Android") ? (Has("TV") ? "androidtv" : "android")
            : "computer";
    }
}
