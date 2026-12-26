using System.Net;
using System.Text;
using Jellyfin.Plugin.AppGuide.Configuration;

namespace Jellyfin.Plugin.AppGuide.Api;

/// <summary>
/// The public app guide page:
/// It needs no sign-in, and only shows what the administrator entered.
/// </summary>
internal static class GuidePage
{
    internal const string DefaultTitle = "Get the app";
    internal const string DefaultIntro = "You can watch in any web browser, but an app is usually smoother. Here are the ones we suggest.";
    internal const string DefaultLinkText = "Which app should I use?";

    internal const string DefaultApps =
        "Jellyfin | Android phones and tablets | https://play.google.com/store/apps/details?id=org.jellyfin.mobile | The official app\n"
        + "Swiftfin | iPhone and iPad | https://apps.apple.com/app/swiftfin/id1604098728 | The official app for Apple devices\n"
        + "Infuse | iPhone, iPad and Apple TV | https://apps.apple.com/app/infuse-video-player/id1136220934 | Plays almost any file format\n"
        + "Jellyfin for Android TV | Android TV, Google TV and Fire TV | https://play.google.com/store/apps/details?id=org.jellyfin.androidtv | The official TV app\n"
        + "Jellyfin Desktop | Windows, Mac and Linux | https://jellyfin.org/downloads/desktop | Or just use your browser";

    internal sealed record App(string Name, string Devices, string? Url, string Note);

    internal static List<App> ParseApps(string? text)
    {
        var apps = new List<App>();
        var source = string.IsNullOrWhiteSpace(text) ? DefaultApps : text;
        foreach (var raw in source.Split('\n'))
        {
            var line = raw.Trim();
            if (line.Length == 0)
            {
                continue;
            }

            var parts = line.Split('|').Select(p => p.Trim()).ToArray();
            if (parts[0].Length == 0)
            {
                continue;
            }

            string? url = parts.Length > 2 && IsWebLink(parts[2]) ? parts[2] : null;
            apps.Add(new App(parts[0], parts.Length > 1 ? parts[1] : string.Empty, url, parts.Length > 3 ? parts[3] : string.Empty));
        }

        return apps;
    }

    internal static bool IsWebLink(string value) =>
        Uri.TryCreate(value, UriKind.Absolute, out var u) && (u.Scheme == Uri.UriSchemeHttp || u.Scheme == Uri.UriSchemeHttps);

    private static string E(string s) => WebUtility.HtmlEncode(s);

    /// <summary>
    /// Builds the page. <paramref name="siteUrl"/> is the Jellyfin address people should add to their home screen.
    /// </summary>
    internal static string Render(PluginConfiguration cfg, string siteUrl)
    {
        var title = string.IsNullOrWhiteSpace(cfg.Title) ? DefaultTitle : cfg.Title.Trim();
        var intro = string.IsNullOrWhiteSpace(cfg.Intro) ? DefaultIntro : cfg.Intro.Trim();
        var webUrl = siteUrl.TrimEnd('/') + "/web/";
        var sb = new StringBuilder();
        sb.Append("<!doctype html><html lang=\"en\"><head><meta charset=\"utf-8\">")
          .Append("<meta name=\"viewport\" content=\"width=device-width,initial-scale=1\">")
          .Append("<meta name=\"color-scheme\" content=\"dark light\"><title>").Append(E(title)).Append("</title><style>")
          .Append(":root{--acc:#096b48;--acc2:#0e8a5d;--fg:#fff;--dim:#b4b9bd;--field:#333}")
          .Append("*{box-sizing:border-box}html{background:#000 url('/Branding/Splashscreen?format=jpg&foregroundLayer=20.0') top left/200% fixed;animation:drift 150s infinite alternate}")
          .Append("@keyframes drift{0%{background-position:top left}25%{background-position:bottom right}50%{background-position:bottom left}100%{background-position:top left}}")
          .Append("@media(prefers-reduced-motion:reduce){html{animation:none}}")
          .Append("body{margin:0;min-height:100vh;color:var(--fg);font:16px/1.5 system-ui,-apple-system,Segoe UI,Roboto,sans-serif;display:flex;align-items:center;justify-content:center;padding:21px}")
          .Append("main{width:100%;max-width:44rem;background:#000000bf;border-radius:10px;padding:3em}@media(max-width:600px){body{padding:12px}main{padding:1.5em}}")
          .Append("h1{font-size:32px;font-weight:700;margin:0 0 .3em}h2{font-size:1.25rem;margin:2rem 0 .6em}h3{margin:1.1rem 0 .2rem;font-size:1.05rem}p{margin:.4rem 0}")
          .Append(".lead{color:var(--dim);margin:0 0 1rem}")
          .Append(".app{display:flex;gap:1rem;align-items:center;justify-content:space-between;background:var(--field);border-radius:8px;padding:.8rem 1rem;margin:.6rem 0}")
          .Append(".app b{display:block}.app span{color:var(--dim);font-size:.92rem;display:block}")
          .Append("a.btn{flex:none;background:var(--acc);color:#fff;text-decoration:none;padding:.55rem 1.4rem;border-radius:999px;font-weight:600}a.btn:hover,a.btn:focus-visible{background:var(--acc2)}")
          .Append("ol{margin:.3rem 0 0;padding-left:1.3rem}li{margin:.35rem 0}")
          .Append(".addr{display:block;margin:.6rem 0;padding:.8rem 1rem;border-radius:8px;background:var(--field);color:#fff;word-break:break-all;font-family:ui-monospace,Menlo,monospace;font-size:.95rem;text-decoration:none}a.addr{color:#fff;text-decoration:underline}")
          .Append("</style></head><body><main>");
        sb.Append("<h1>").Append(E(title)).Append("</h1><p class=\"lead\">").Append(E(intro)).Append("</p>");

        var apps = ParseApps(cfg.Apps);
        if (apps.Count > 0)
        {
            sb.Append("<section><h2 style=\"margin-top:1.4rem\">Recommended apps</h2>");
            foreach (var a in apps)
            {
                sb.Append("<div class=\"app\"><div><b>").Append(E(a.Name)).Append("</b>");
                if (a.Devices.Length > 0)
                {
                    sb.Append("<span>").Append(E(a.Devices)).Append("</span>");
                }

                if (a.Note.Length > 0)
                {
                    sb.Append("<span>").Append(E(a.Note)).Append("</span>");
                }

                sb.Append("</div>");
                if (a.Url is not null)
                {
                    sb.Append("<a class=\"btn\" rel=\"noopener noreferrer\" href=\"").Append(E(a.Url)).Append("\">Get</a>");
                }

                sb.Append("</div>");
            }

            sb.Append("<p class=\"lead\" style=\"margin-top:1rem\">When the app asks for the server address, enter:</p><code class=\"addr\">")
              .Append(E(siteUrl.TrimEnd('/'))).Append("</code></section>");
        }

        if (cfg.ShowWebApp)
        {
            sb.Append("<section><h2>Add the website to your home screen</h2>")
              .Append("<p class=\"lead\">No app needed: this puts an icon on your phone or tablet that opens Jellyfin full screen, like an app.</p>")
              .Append("<p>Open this address in your browser first:</p><a class=\"addr\" href=\"").Append(E(webUrl)).Append("\">").Append(E(webUrl)).Append("</a>")
              .Append("<h3>iPhone and iPad (Safari)</h3><ol>")
              .Append("<li>Tap the <b>Share</b> button (a square with an arrow pointing up).</li>")
              .Append("<li>Scroll down and tap <b>Add to Home Screen</b>.</li>")
              .Append("<li>Tap <b>Add</b>. The icon appears on your home screen.</li></ol>")
              .Append("<h3>Android phones and tablets (Chrome)</h3><ol>")
              .Append("<li>Tap the <b>⋮</b> menu in the top corner.</li>")
              .Append("<li>Tap <b>Add to Home screen</b> (or <b>Install app</b>).</li>")
              .Append("<li>Tap <b>Install</b> or <b>Add</b> to confirm.</li></ol>")
              .Append("<p class=\"lead\">Other browsers have the same option in their menu. If you don't see it, open the address in Safari (iPhone/iPad) or Chrome (Android).</p></section>");
        }

        sb.Append("</main></body></html>");
        return sb.ToString();
    }
}
