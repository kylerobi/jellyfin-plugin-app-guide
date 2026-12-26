using System.Net;
using System.Text;
using Jellyfin.Plugin.AppGuide.Configuration;

namespace Jellyfin.Plugin.AppGuide.Api;

/// <summary>
/// The public guide page: pick a device, follow the steps. It needs no sign-in, and works without scripts; the one small
/// script only adds the Copy button and scrolls to the steps on a phone.
/// </summary>
internal static class GuidePage
{
    internal const string DefaultTitle = "Watch on any device";
    internal const string DefaultIntro = "Choose your device, then follow the steps. It only takes a few minutes.";
    internal const string DefaultLinkText = "How to watch on your devices";

    private const string Css = """
        :root{--bg:#101010;--box:transparent;--card:#1c1c1c;--field:#2a2a2a;--line:rgba(255,255,255,.09);--fg:#f4f4f4;--dim:#a9a9a9;--acc:#00a4dc;--acc2:#2bb8ea;--on-acc:#00141b;--radius:12px;--btn-radius:999px}
        *{box-sizing:border-box}
        html{background:var(--bg);-webkit-text-size-adjust:100%}
        body{margin:0;color:var(--fg);font:16px/1.55 system-ui,-apple-system,"Segoe UI",Roboto,sans-serif;padding:clamp(12px,4vw,48px) 12px}
        main{max-width:54rem;margin:0 auto;background:var(--box);border-radius:var(--radius);padding:clamp(12px,4vw,40px)}
        h1{font-size:clamp(1.9rem,6vw,2.75rem);line-height:1.12;letter-spacing:-.02em;font-weight:700;margin:0 0 .35em;text-wrap:balance}
        .lead{color:var(--dim);font-size:clamp(1.02rem,2.6vw,1.15rem);margin:0 0 2rem;max-width:36em;text-wrap:pretty}
        .pick{position:absolute;opacity:0;pointer-events:none}
        .devices{display:grid;grid-template-columns:repeat(5,1fr);gap:.6rem}
        .devices label{display:flex;flex-direction:column;align-items:center;justify-content:center;gap:.5rem;min-height:6.6rem;padding:.8rem .5rem;text-align:center;font-size:.9rem;line-height:1.25;font-weight:500;color:var(--dim);background:var(--card);border:1px solid var(--line);border-radius:var(--radius);cursor:pointer;transition:color .15s,border-color .15s,background .15s}
        .devices label:hover{color:var(--fg)}
        .devices svg{width:1.9rem;height:1.9rem}
        svg{fill:none;stroke:currentColor;stroke-width:1.5;stroke-linecap:round;stroke-linejoin:round}
        .guide{display:none;margin-top:1.2rem;padding:clamp(1.2rem,4vw,2.2rem);background:var(--card);border:1px solid var(--line);border-radius:var(--radius);scroll-margin-top:12px}
        h2{font-size:1.45rem;letter-spacing:-.01em;line-height:1.25;margin:0 0 1.4rem}
        h3{font-size:1.08rem;line-height:1.4;margin:0 0 .2rem}
        p{margin:0;color:var(--dim)}p b,li b{color:var(--fg);font-weight:600}
        .steps{list-style:none;margin:0;padding:0;counter-reset:s}
        .steps>li{position:relative;padding:0 0 1.6rem 3.2rem;counter-increment:s}
        .steps>li:last-child{padding-bottom:0}
        .steps>li::before{content:counter(s);position:absolute;left:0;top:-.15rem;width:2.1rem;height:2.1rem;display:grid;place-items:center;border-radius:50%;border:1.5px solid var(--acc);color:var(--fg);font-weight:600;font-size:.98rem}
        .steps>li:not(:last-child)::after{content:"";position:absolute;left:1.05rem;top:2.3rem;bottom:.5rem;width:1px;background:var(--line)}
        .btn{display:inline-block;margin-top:.8rem;padding:.6rem 1.35rem;border:0;border-radius:var(--btn-radius);background:var(--acc);color:var(--on-acc);font:inherit;font-weight:600;text-decoration:none;cursor:pointer}
        .btn:hover{background:var(--acc2)}
        .btn.quiet{background:var(--field);color:var(--fg)}
        .btn.quiet:hover{background:var(--field);filter:brightness(1.25)}
        .addr{display:flex;align-items:center;gap:.6rem;margin-top:.8rem;padding:.35rem .35rem .35rem 1rem;min-height:3.1rem;background:var(--field);border-radius:min(var(--radius),12px)}
        .addr code{flex:1;min-width:0;font:600 1.02rem/1.4 ui-monospace,Menlo,Consolas,monospace;color:var(--fg);overflow-wrap:anywhere;user-select:all;-webkit-user-select:all}
        .addr .btn{margin:0;flex:none;padding:.45rem 1.1rem;background:var(--acc)}
        .tip{margin-top:.9rem;padding-left:.9rem;border-left:2px solid var(--acc)}
        .tip a{color:var(--fg)}
        .extra{margin-top:2rem;padding-top:1.8rem;border-top:1px solid var(--line)}
        .extra h2{font-size:1.2rem;margin-bottom:.35rem}.extra>p{margin-bottom:1.4rem}
        .app{display:flex;align-items:center;justify-content:space-between;gap:1rem}.app+.app{margin-top:1.1rem}
        .app .btn{margin:0;flex:none}
        .ico{width:1.25em;height:1.25em;vertical-align:-.25em;color:var(--fg)}
        .foot{margin-top:1.6rem;text-align:center;font-size:.95rem}
        [hidden]{display:none!important}
        a:focus-visible,button:focus-visible{outline:2px solid var(--fg);outline-offset:3px}
        @media(max-width:760px){.devices{grid-template-columns:repeat(2,1fr)}.devices label{min-height:3.6rem;flex-direction:row;justify-content:flex-start;text-align:left;padding:.6rem .8rem;gap:.65rem}.devices svg{width:1.5rem;height:1.5rem;flex:none}.steps>li{padding-left:2.9rem}.lead{margin-bottom:1.4rem}}
        """;

    private const string Script = """
        (function(){
          if(navigator.clipboard&&window.isSecureContext){document.querySelectorAll('[data-copy]').forEach(function(b){b.hidden=false;b.onclick=function(){navigator.clipboard.writeText(b.dataset.copy).then(function(){b.textContent='Copied';setTimeout(function(){b.textContent='Copy'},2000)})}})}
          document.querySelectorAll('.pick').forEach(function(r){r.addEventListener('change',function(){if(matchMedia('(max-width:760px)').matches){document.getElementById('g-'+r.value).scrollIntoView({behavior:matchMedia('(prefers-reduced-motion:reduce)').matches?'auto':'smooth'})}})});
        })();
        """;

    private const string ShareIcon = "<svg class=\"ico\" viewBox=\"0 0 24 24\" aria-hidden=\"true\"><path d='M12 15V3M8 6.5L12 3l4 3.5M8 10H6v11h12V10h-2'/></svg>";

    internal static bool IsWebLink(string? value) =>
        Uri.TryCreate(value, UriKind.Absolute, out var u) && (u.Scheme == Uri.UriSchemeHttp || u.Scheme == Uri.UriSchemeHttps);

    private static string E(string? s) => WebUtility.HtmlEncode(s ?? string.Empty);

    /// <summary>Everything the page needs besides the settings.</summary>
    /// <param name="SiteUrl">The Jellyfin address people type into an app.</param>
    /// <param name="Device">The device to open on; an unknown one opens the first.</param>
    /// <param name="QuickConnect">Whether this server accepts Quick Connect.</param>
    /// <param name="Nonce">Allows the page's own script.</param>
    /// <param name="CssHref">The custom CSS, if any.</param>
    internal sealed record View(string SiteUrl, string? Device, bool QuickConnect, string Nonce, string? CssHref);

    internal static string Render(PluginConfiguration cfg, View view)
    {
        var title = string.IsNullOrWhiteSpace(cfg.Title) ? DefaultTitle : cfg.Title.Trim();
        var intro = string.IsNullOrWhiteSpace(cfg.Intro) ? DefaultIntro : cfg.Intro.Trim();
        var site = view.SiteUrl.TrimEnd('/');

        var shown = Devices.All
            .Select(d => (Device: d, Settings: Devices.For(d, cfg)))
            // A TV without an app has no steps to show; a phone still has the website, and a computer the browser.
            .Where(x => x.Settings.Shown && (x.Settings.Apps.Count > 0 || x.Device.Kind == DeviceKind.Computer
                                             || (x.Device.Kind == DeviceKind.Phone && cfg.ShowWebApp)))
            .ToList();
        var current = shown.Exists(x => x.Device.Key == view.Device) ? view.Device : shown.FirstOrDefault().Device?.Key;

        var sb = new StringBuilder();
        sb.Append("<!doctype html><html lang=\"en\"><head><meta charset=\"utf-8\">")
          .Append("<meta name=\"viewport\" content=\"width=device-width,initial-scale=1\">")
          .Append("<meta name=\"color-scheme\" content=\"dark\"><title>").Append(E(title)).Append("</title><style>").Append(Css);
        foreach (var (d, _) in shown)
        {
            sb.Append("#d-").Append(d.Key).Append(":checked~#g-").Append(d.Key).Append("{display:block}")
              .Append("#d-").Append(d.Key).Append(":checked~.devices label[for=d-").Append(d.Key).Append("]{color:var(--fg);border-color:var(--acc);box-shadow:inset 0 0 0 1px var(--acc)}")
              .Append("#d-").Append(d.Key).Append(":focus-visible~.devices label[for=d-").Append(d.Key).Append("]{outline:2px solid var(--fg);outline-offset:3px}\n");
        }

        sb.Append("</style>");
        if (!string.IsNullOrEmpty(view.CssHref))
        {
            sb.Append("<link rel=\"stylesheet\" href=\"").Append(E(view.CssHref)).Append("\">");
        }

        sb.Append("</head><body><main><h1>").Append(E(title)).Append("</h1><p class=\"lead\">").Append(E(intro)).Append("</p>");

        foreach (var (d, _) in shown)
        {
            sb.Append("<input class=\"pick\" type=\"radio\" name=\"device\" value=\"").Append(d.Key).Append("\" id=\"d-").Append(d.Key).Append('"')
              .Append(d.Key == current ? " checked" : string.Empty).Append('>');
        }

        sb.Append("<div class=\"devices\">");
        foreach (var (d, _) in shown)
        {
            sb.Append("<label for=\"d-").Append(d.Key).Append("\"><svg viewBox=\"0 0 24 24\" aria-hidden=\"true\">").Append(d.Icon).Append("</svg><span>").Append(E(d.Name)).Append("</span></label>");
        }

        sb.Append("</div>");
        foreach (var (d, settings) in shown)
        {
            sb.Append("<section class=\"guide\" id=\"g-").Append(d.Key).Append("\">");
            Guide(sb, d, settings.Apps, cfg.ShowWebApp, site, view.QuickConnect);
            sb.Append("</section>");
        }

        sb.Append("<p class=\"foot\">Need a hand? Ask the person who runs this server.</p></main><script nonce=\"").Append(view.Nonce).Append("\">").Append(Script).Append("</script></body></html>");
        return sb.ToString();
    }

    private static void Guide(StringBuilder sb, Device d, IReadOnlyList<GuideApp> apps, bool webApp, string site, bool quickConnect)
    {
        var web = site + "/web/";
        if (d.Kind == DeviceKind.Computer)
        {
            sb.Append("<h2>Watch on your computer</h2><ol class=\"steps\">");
            Step(sb, "Open Jellyfin in your browser", "There is nothing to install. Bookmark the page so it's easy to find again.", Button(web, "Open Jellyfin"));
            Step(sb, "Sign in", "Use the username and password you were given for this server.");
            sb.Append("</ol>");
            Others(sb, apps, "Prefer an app?", "When it asks for a server, enter <b>" + E(site) + "</b>.");
            return;
        }

        // On a phone the website comes first: it needs no app store and no address to type.
        if (d.Kind == DeviceKind.Phone && webApp)
        {
            sb.Append("<h2 style=\"margin-bottom:.35rem\">Add Jellyfin to your home screen</h2>")
              .Append("<p>The quickest way to start, with nothing to install. You get a Jellyfin icon that opens full screen, just like an app.</p><ol class=\"steps\" style=\"margin-top:1.4rem\">");
            if (d.Key == "iphone")
            {
                Step(sb, "Open Jellyfin in Safari", "Use Safari for this, even if you normally use another browser.", Button(web, "Open Jellyfin"));
                Step(sb, "Tap Share " + ShareIcon, "If you don't see it, tap the <b>•••</b> button next to the address first.");
                Step(sb, "Tap Add to Home Screen", "You may need to scroll down. If you see <b>Open as Web App</b>, leave it on, then tap <b>Add</b>.");
            }
            else
            {
                Step(sb, "Open Jellyfin in Chrome", "Other browsers work too, but their menus look a little different.", Button(web, "Open Jellyfin"));
                Step(sb, "Tap the ⋮ menu", "It's in the top corner of the screen.");
                Step(sb, "Tap Add to Home screen", "On some phones it's called <b>Install app</b>. Tap <b>Install</b> or <b>Add</b> to confirm.");
            }

            Step(sb, "Sign in and start watching", "Open Jellyfin from your home screen and use the username and password you were given for this server.");
            sb.Append("</ol>");
        }

        if (apps.Count > 0)
        {
            var app = apps[0];
            var name = "<b>" + E(app.Name) + "</b>";
            var second = d.Kind == DeviceKind.Phone && webApp;
            sb.Append(second ? "<div class=\"extra\"><h2 style=\"margin-bottom:1.4rem\">Or use an app</h2>" : "<h2>Watch on your " + E(d.Noun) + "</h2>").Append("<ol class=\"steps\">");
            var note = string.IsNullOrWhiteSpace(app.Note) ? string.Empty : " " + E(app.Note);
            if (d.Kind == DeviceKind.Phone)
            {
                Step(sb, "Install " + E(app.Name), "Get " + name + " from the " + E(d.Store) + "." + note, IsWebLink(app.Url) ? Button(app.Url, "Get " + app.Name, second) : string.Empty);
            }
            else
            {
                Step(sb, "Install " + E(app.Name), "On your " + E(d.Noun) + ", open the " + E(d.Store) + ", search for " + name + " and install it." + note, IsWebLink(app.Url) ? Button(app.Url, "See it in the store", true) : string.Empty);
            }

            Step(sb, "Enter the server address", "Open the app. When it asks for a server, enter this address exactly:", Address(site));
            var tip = d.Kind == DeviceKind.Tv && quickConnect
                ? "<p class=\"tip\"><b>Skip typing with the remote.</b> If the app offers Quick Connect, choose it and your TV shows a code. Then open <a href=\"" + E(web) + "#/quickconnect\">Quick Connect</a> on your phone, sign in, and enter the code.</p>"
                : string.Empty;
            Step(sb, "Sign in and start watching", "Use the username and password you were given for this server.", tip);
            sb.Append(second ? "</ol></div>" : "</ol>");
        }

        Others(sb, apps.Skip(1).ToList(), "Another good option", "It connects to the same address with the same username and password.");
    }

    // Title and text are HTML: callers encode anything that came from the settings.
    private static void Step(StringBuilder sb, string title, string text, string after = "") =>
        sb.Append("<li><h3>").Append(title).Append("</h3><p>").Append(text).Append("</p>").Append(after).Append("</li>");

    private static string Button(string url, string text, bool quiet = false) =>
        "<a class=\"btn" + (quiet ? " quiet" : string.Empty) + "\" target=\"_blank\" rel=\"noopener noreferrer\" href=\"" + E(url) + "\">" + E(text) + "</a>";

    private static string Address(string site) =>
        "<div class=\"addr\"><code>" + E(site) + "</code><button type=\"button\" class=\"btn\" data-copy=\"" + E(site) + "\" hidden>Copy</button></div>";

    private static void Others(StringBuilder sb, IReadOnlyList<GuideApp> apps, string title, string text)
    {
        if (apps.Count == 0)
        {
            return;
        }

        sb.Append("<div class=\"extra\"><h2>").Append(title).Append("</h2><p>").Append(text).Append("</p>");
        foreach (var a in apps)
        {
            sb.Append("<div class=\"app\"><div><h3>").Append(E(a.Name)).Append("</h3><p>").Append(E(a.Note)).Append("</p></div>")
              .Append(IsWebLink(a.Url) ? Button(a.Url, "Get", true) : string.Empty).Append("</div>");
        }

        sb.Append("</div>");
    }
}
