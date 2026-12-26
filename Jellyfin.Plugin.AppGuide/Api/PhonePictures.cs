using System.Net;

namespace Jellyfin.Plugin.AppGuide.Api;

/// <summary>
/// Drawings of an iPhone in Safari and an Android phone in Chrome, with the button to tap circled. Drawn rather than screenshots so they stay sharp,
/// follow the page's colours and show this server's own address. Parts that differ between phones are left as plain shapes.
/// </summary>
internal static class PhonePictures
{
    private const string Body = "<rect class='p-body' x='4' y='-80' width='232' height='{0}' rx='34'/><rect class='p-screen' x='10' y='-80' width='220' height='{1}' rx='28'/>";
    private const string ShareShape = "<path class='p-line' d='M7 9V0M4 3l3-3 3 3M4 6H2v9h10V6h-2'/>";

    /// <summary>Safari's bar with the menu button circled.</summary>
    internal static string Menu(string site) => Picture(176, "The menu button is at the left end of the address bar, at the bottom of the screen",
        "<rect class='p-soft' x='24' y='10' width='92' height='34' rx='8'/><rect class='p-soft' x='124' y='10' width='92' height='34' rx='8'/><rect class='p-soft' x='24' y='52' width='192' height='20' rx='8'/>"
        + Bar(site, 132)
        + "<path class='p-arrow' d='M73 84v18M66 96l7 7 7-7'/>" + Ring(73, 132, 17));

    /// <summary>The menu that opens, with Share circled.</summary>
    internal static string Share(string site) => Picture(216, "Share is in the menu that opens",
        Bar(site, 172)
        + "<rect class='p-panel' x='22' y='20' width='158' height='124' rx='18'/>"
        + "<g transform='translate(38 34)'>" + ShareShape + "</g><text class='p-text' x='62' y='46'>Share</text>"
        + Rows(38, 72, 3)
        + "<rect class='p-ring' x='28' y='26' width='146' height='31' rx='15.5'/>");

    /// <summary>The share sheet with Add to Home Screen circled.</summary>
    internal static string AddToHome(string site) => Picture(216, "Add to Home Screen is one of the choices under Share",
        "<rect class='p-panel' x='13' y='16' width='214' height='191' rx='25'/><rect class='p-chip' x='26' y='30' width='26' height='26' rx='7'/>"
        + "<text class='p-text' x='60' y='47'>" + Host(site) + "</text>"
        + Round(46) + Round(96) + Round(146) + Round(196)
        + "<path class='p-line' d='M89 86h14v14H89zM96 89.5v7M92.5 93h7'/>"
        + "<text class='p-small' x='96' y='126'>Add to</text><text class='p-small' x='96' y='137'>Home Screen</text>"
        + Label(46) + Label(146) + Label(196)
        + Rows(26, 164, 2) + Ring(96, 93, 21));

    /// <summary>The last screen, with Add circled.</summary>
    internal static string Confirm(string server) => Picture(176, "Open as Web App is on, and Add is in the top corner",
        "<rect class='p-panel' x='13' y='12' width='214' height='155' rx='25'/>"
        + "<text class='p-text p-mid' x='112' y='40'>Add to Home Screen</text><text class='p-text p-mid p-bold' x='202' y='40'>Add</text>"
        + "<rect class='p-chip' x='26' y='66' width='34' height='34' rx='9'/><text class='p-text' x='70' y='87'>" + Short(server, 20) + "</text>"
        + "<path class='p-rule' d='M26 114h188'/><text class='p-text' x='26' y='140'>Open as Web App</text>"
        + "<rect class='p-on' x='180' y='125' width='34' height='20' rx='10'/><circle class='p-knob' cx='204' cy='135' r='8'/>"
        + "<rect class='p-ring' x='182' y='22' width='40' height='28' rx='14'/>");

    /// <summary>Chrome's bar with the ⋮ menu circled.</summary>
    internal static string ChromeMenu(string site) => TopPicture(160, "The menu button is at the right end of the address bar, at the top of the screen",
        ChromeBar(site) + "<path class='p-arrow' d='M208 92v-18M201 80l7-7 7 7'/>" + Ring(208, 46, 17)
        + "<rect class='p-soft' x='24' y='82' width='150' height='20' rx='8'/><rect class='p-soft' x='24' y='112' width='92' height='34' rx='8'/><rect class='p-soft' x='124' y='112' width='92' height='34' rx='8'/>");

    /// <summary>Chrome's menu with the install choice circled.</summary>
    internal static string ChromeInstall(string site) => TopPicture(216, "Install and create shortcut is in the menu that opens",
        ChromeBar(site) + "<rect class='p-panel' x='32' y='30' width='192' height='168' rx='14'/>" + Rows(48, 48, 2)
        + "<path class='p-line' d='M50 121h10M55 109v8M52 114l3 3 3-3'/><text class='p-text' x='70' y='120'>Install and create shortcut</text>"
        + "<rect class='p-ring' x='38' y='100' width='180' height='31' rx='15.5'/>" + Rows(48, 144, 2));

    /// <summary>Chrome's question before it installs, with Install circled. It shows the name from Jellyfin's own web app details.</summary>
    internal static string ChromeConfirm(string site) => TopPicture(208, "Install is at the bottom of the box that opens",
        ChromeBar(site) + "<rect class='p-shade' x='10' y='10' width='220' height='220' rx='28'/><g transform='translate(0 24)'><rect class='p-panel' x='22' y='44' width='196' height='122' rx='20'/>"
        + "<text class='p-text p-bold' x='38' y='68'>Install app</text><rect class='p-chip' x='38' y='80' width='32' height='32' rx='8'/>"
        + "<text class='p-text' x='80' y='94'>Jellyfin</text><text class='p-host p-left' x='80' y='108'>" + Host(site) + "</text>"
        + "<text class='p-text p-mid' x='134' y='145'>Cancel</text><text class='p-text p-mid p-bold' x='186' y='145'>Install</text><rect class='p-ring' x='160' y='127' width='52' height='28' rx='14'/></g>");

    // The top half of a phone, where Chrome keeps its bar.
    private static string TopPicture(int height, string label, string shapes) =>
        "<svg class=\"phone top\" viewBox=\"0 0 240 " + height + "\" role=\"img\" aria-label=\"" + label + "\">"
        + "<rect class='p-body' x='4' y='4' width='232' height='" + (height + 80) + "' rx='34'/><rect class='p-screen' x='10' y='10' width='220' height='" + (height + 80) + "' rx='28'/><circle class='p-chip' cx='120' cy='21' r='4'/>"
        + shapes + "</svg>";

    // Home, the address, the tabs button and the menu.
    private static string ChromeBar(string site) =>
        "<path class='p-line' d='M22 46l7-6 7 6M24 45v7h10v-7'/><rect class='p-chip' x='46' y='32' width='118' height='28' rx='14'/><text class='p-host' x='105' y='49.5'>" + Host(site)
        + "</text><rect class='p-line' x='173' y='40' width='12' height='12' rx='2.5'/><circle class='p-knob' cx='208' cy='40' r='1.7'/><circle class='p-knob' cx='208' cy='46' r='1.7'/><circle class='p-knob' cx='208' cy='52' r='1.7'/>";

    private static string Picture(int height, string label, string shapes) =>
        "<svg class=\"phone\" viewBox=\"0 0 240 " + height + "\" role=\"img\" aria-label=\"" + label + "\">"
        + string.Format(System.Globalization.CultureInfo.InvariantCulture, Body, height + 78, height + 72) + shapes + "</svg>";

    // Back, the address with the menu button and reload, then the tabs button.
    private static string Bar(string site, int y) =>
        "<g transform='translate(0 " + y + ")'><circle class='p-chip' cx='34' cy='0' r='15'/><path class='p-line' d='M37 -5l-5 5 5 5'/>"
        + "<rect class='p-chip' x='55' y='-15' width='130' height='30' rx='15'/><path class='p-line' d='M67 -7h7v5h-7zM67 2h12M67 6h8'/>"
        + "<text class='p-host' x='129' y='3.5'>" + Host(site) + "</text><path class='p-line' d='M175 -1a5 5 0 1 0 0 3M175.5 -5v4h-4'/>"
        + "<circle class='p-chip' cx='206' cy='0' r='15'/><path class='p-line' d='M200 -6h8v8h-8zM203 5h8v-8'/></g>";

    private static string Ring(int x, int y, int r) => "<circle class='p-ring' cx='" + x + "' cy='" + y + "' r='" + r + "'/>";

    private static string Round(int x) => "<circle class='p-chip' cx='" + x + "' cy='93' r='18'/>";

    private static string Label(int x) => "<rect class='p-soft' x='" + (x - 14) + "' y='119' width='28' height='6' rx='3'/>";

    private static string Rows(int x, int y, int count) => string.Concat(Enumerable.Range(0, count).Select(i =>
        "<rect class='p-soft' x='" + x + "' y='" + (y + (i * 24)) + "' width='14' height='14' rx='4'/><rect class='p-soft' x='" + (x + 24) + "' y='" + (y + 4 + (i * 24)) + "' width='" + (86 - (i * 14)) + "' height='6' rx='3'/>"));

    private static string Host(string site) => Short(Uri.TryCreate(site, UriKind.Absolute, out var u) ? u.Host : string.Empty, 14);

    private static string Short(string text, int max) => WebUtility.HtmlEncode(text.Length > max ? text[..(max - 1)] + "…" : text);
}
