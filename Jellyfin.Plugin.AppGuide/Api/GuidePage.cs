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
        .joined{display:flex;align-items:center;gap:.75rem;margin:0 0 1.75rem;padding:.9rem 1.1rem;background:var(--card);border:1px solid var(--acc);border-radius:var(--radius)}.joined svg{flex:none;width:1.4rem;height:1.4rem;color:var(--acc2,var(--acc))}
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
        .btns{display:flex;flex-wrap:wrap;gap:0 .6rem}
        .btn.quiet{background:var(--field);color:var(--fg)}
        .btn.quiet:hover{background:var(--field);filter:brightness(1.25)}
        .addr{display:flex;align-items:center;gap:.6rem;margin-top:.8rem;padding:.35rem .35rem .35rem 1rem;min-height:3.1rem;background:var(--field);border-radius:min(var(--radius),12px)}
        .addr code{flex:1;min-width:0;font:600 1.02rem/1.4 ui-monospace,Menlo,Consolas,monospace;color:var(--fg);overflow-wrap:anywhere;user-select:all;-webkit-user-select:all}
        .addr .btn{margin:0;flex:none;padding:.45rem 1.1rem;background:var(--acc)}
        .ways{display:grid;grid-template-columns:repeat(auto-fit,minmax(min(100%,15rem),1fr));gap:.7rem;margin-top:.9rem}
        .way{padding:1rem 1.1rem 1.1rem;background:var(--field);border:1px solid var(--line);border-radius:min(var(--radius),12px)}
        h4{font-size:1rem;line-height:1.4;margin:0 0 .4rem}
        .code{margin:0;padding-left:1.25rem;color:var(--dim)}.code li+li{margin-top:.35rem}.code b{color:var(--fg);font-weight:600}.where .code{margin-top:.5rem}
        .choose{margin:-1rem 0 1.2rem}
        .option{border:1px solid var(--line);border-radius:var(--radius);overflow:hidden}.option+.option{margin-top:.7rem}
        .option[open]{border-color:var(--acc)}
        summary{display:flex;align-items:center;justify-content:space-between;gap:1rem;padding:1rem 1.2rem;background:var(--field);cursor:pointer;list-style:none}
        summary::-webkit-details-marker{display:none}
        summary:hover .title{text-decoration:underline;text-underline-offset:.2em;text-decoration-thickness:1px}
        summary:focus-visible{outline:2px solid var(--fg);outline-offset:-3px;border-radius:var(--radius)}
        .what,.sum{display:block}.title{display:flex;flex-wrap:wrap;align-items:center;gap:.3rem .7rem;font-size:1.08rem;font-weight:600;line-height:1.4}
        .sum{color:var(--dim);font-size:.95rem;line-height:1.45;margin-top:.15rem}
        .badge{padding:.12rem .65rem;border-radius:999px;background:var(--acc);color:var(--on-acc);font-size:.78rem;font-weight:600;text-decoration:none;display:inline-block}
        .chev{flex:none;width:1.4rem;height:1.4rem;color:var(--dim);transition:transform .2s}.option[open] .chev{transform:rotate(180deg)}
        .body{padding:1.5rem 1.2rem 1.4rem}
        @media(prefers-reduced-motion:reduce){.chev{transition:none}}
        .ico{width:1.25em;height:1.25em;vertical-align:-.25em;color:var(--fg)}
        .add{margin-bottom:1.6rem}.add .btn{display:block;width:100%;margin:0;padding:.8rem 1.35rem}.add p{margin:.7rem 0 0;text-align:center;font-size:.95rem;color:var(--dim)}
        dialog{width:min(26rem,calc(100% - 2rem));padding:1.6rem 1.4rem;border:1px solid var(--line);border-radius:var(--radius);background:#1c1c1c;color:var(--fg)}
        dialog::backdrop{background:rgba(0,0,0,.7)}dialog h2{margin:0 0 .4rem;outline:0}dialog .steps{margin-bottom:.6rem}dialog>p{margin:0 0 1.4rem;color:var(--dim)}dialog .btn{display:block;width:100%}
        .where{margin-top:.6rem}.where summary{display:inline-block;padding:.3rem 0;background:none;color:var(--fg);font-size:.95rem;font-weight:600;text-decoration:underline;text-underline-offset:.25em;cursor:pointer;list-style:none}.where summary::-webkit-details-marker{display:none}
        .where p{font-size:.88rem;margin:.5rem 0 0}.phone{display:block;width:100%;max-width:17rem;margin-top:.7rem;-webkit-mask-image:linear-gradient(transparent,#000 14%);mask-image:linear-gradient(transparent,#000 14%)}.phone.top{-webkit-mask-image:linear-gradient(#000 86%,transparent);mask-image:linear-gradient(#000 86%,transparent)}
        .phone *{stroke:none}.phone .p-panel{stroke:#ffffff1f;stroke-width:1}.p-body{fill:#4a4a4d}.p-screen{fill:#0b0b0c}.p-soft{fill:#ffffff24}.p-chip{fill:#48484b}.p-panel{fill:#2a2a2d}.phone .p-line,.phone .p-rule{fill:none;stroke:#fff;stroke-width:1.5;stroke-linecap:round;stroke-linejoin:round}.phone .p-rule{stroke:#ffffff24}
        .p-text,.p-small{fill:#fff;font-size:11.5px}.p-small{font-size:9px;text-anchor:middle}.p-mid,.p-host{text-anchor:middle}.p-host{fill:#fff;font-size:10px}.p-left{text-anchor:start;fill:#ffffffa6}.p-shade{fill:#0009}.p-bold{font-weight:700}.p-on{fill:#34c759}.p-knob{fill:#fff}
        .phone .p-ring,.phone .p-arrow{fill:none;stroke:var(--line-acc,var(--acc));stroke-width:3.5;stroke-linecap:round;stroke-linejoin:round}
        .foot{margin-top:1.6rem;text-align:center;font-size:.95rem}
        [hidden]{display:none!important}
        a:focus-visible,button:focus-visible{outline:2px solid var(--fg);outline-offset:3px}
        @media(max-width:760px){.devices{grid-template-columns:repeat(2,1fr)}.devices label{min-height:3.6rem;flex-direction:row;justify-content:flex-start;text-align:left;padding:.6rem .8rem;gap:.65rem}.devices svg{width:1.5rem;height:1.5rem;flex:none}.steps>li{padding-left:2.9rem}.lead{margin-bottom:1.4rem}}
        """;

    private const string Script = """
        (function(){
          if(navigator.clipboard&&window.isSecureContext){document.querySelectorAll('[data-copy]').forEach(function(b){b.hidden=false;b.onclick=function(){navigator.clipboard.writeText(b.dataset.copy).then(function(){b.textContent='Copied';setTimeout(function(){b.textContent='Copy'},2000)})}})}
          addButtons();
          document.querySelectorAll('.pick').forEach(function(r){r.addEventListener('change',function(){if(matchMedia('(max-width:760px)').matches){document.getElementById('g-'+r.value).scrollIntoView({behavior:matchMedia('(prefers-reduced-motion:reduce)').matches?'auto':'smooth'})}})});

          // The page carries a web app manifest that opens Jellyfin, so adding this page to the home screen adds Jellyfin.
          function addButtons(){
            var site=document.body.dataset.site,ua=navigator.userAgent,ready=null;
            var here=(location.origin+location.pathname).replace(/\/guide\/?$/i,'')===site;
            var app=navigator.standalone===true||matchMedia('(display-mode:standalone)').matches;
            // An iPhone that saved the guide's address instead still ends up in Jellyfin.
            if(here&&app&&!document.referrer&&history.length<2){location.replace(site+'/web/');return}
            var apple=/iPhone|iPad|iPod/.test(ua)||(/Macintosh/.test(ua)&&navigator.maxTouchPoints>1);
            var key=apple?'iphone':/Android/.test(ua)&&window.isSecureContext?'android':'';
            var box=document.getElementById('add-'+key),sheet=document.getElementById('sheet-'+key);
            if(!here||app||!box||!sheet.showModal){return}
            var now=sheet.querySelector('[data-now]');
            function install(){var e=ready;ready=null;if(now){now.hidden=true}sheet.close();e.prompt()}
            addEventListener('beforeinstallprompt',function(e){e.preventDefault();ready=e;if(now){now.hidden=false}});
            addEventListener('appinstalled',function(){box.hidden=true;if(sheet.open){sheet.close()}});
            box.querySelector('button').onclick=function(){if(ready){install()}else{sheet.showModal()}};
            sheet.querySelector('[data-close]').onclick=function(){sheet.close()};
            if(now){now.onclick=install}
            box.hidden=false;
          }
        })();
        """;

    // Safari's page menu button: a small page above two lines.
    private const string MenuIcon = "<svg class=\"ico\" viewBox=\"0 0 24 24\" aria-hidden=\"true\"><rect x='4' y='4' width='11' height='7' rx='1.5'/><path d='M4 15.5h16M4 20h11'/></svg>";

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
    /// <param name="WebPath">Jellyfin's web client on the address this page was opened at.</param>
    /// <param name="ServerName">What the guide calls this server.</param>
    internal sealed record View(string SiteUrl, string? Device, bool QuickConnect, string Nonce, string? CssHref, string WebPath, string ServerName, bool Joined);

    internal static string Render(PluginConfiguration cfg, View view)
    {
        var title = string.IsNullOrWhiteSpace(cfg.Title) ? DefaultTitle : cfg.Title.Trim();
        var intro = string.IsNullOrWhiteSpace(cfg.Intro) ? DefaultIntro : cfg.Intro.Trim();
        var site = view.SiteUrl.TrimEnd('/');
        var server = E(view.ServerName);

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

        if (cfg.ShowWebApp)
        {
            // Jellyfin's web app details with the server's name: adding this page to a home screen adds Jellyfin.
            sb.Append("<link rel=\"manifest\" href=\"").Append(E(view.WebPath)).Append("../guide/app.webmanifest\">")
              .Append("<link rel=\"apple-touch-icon\" href=\"").Append(E(view.WebPath)).Append("favicons/touchicon512.png\">")
              .Append("<meta name=\"apple-mobile-web-app-capable\" content=\"yes\"><meta name=\"apple-mobile-web-app-title\" content=\"").Append(E(view.ServerName)).Append("\">");
        }

        sb.Append("</head><body data-site=\"").Append(E(site)).Append("\"><main>").Append(view.Joined ? "<p class=\"joined\" role=\"status\"><svg viewBox=\"0 0 24 24\" aria-hidden=\"true\"><path d=\"M5 12.5l4.5 4.5L19 7.5\"/></svg><span><b>Your " + server + " account is ready.</b> Set up your devices below.</span></p>" : string.Empty).Append("<h1>").Append(E(title)).Append("</h1><p class=\"lead\">").Append(E(intro)).Append("</p>");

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
            Guide(sb, d, settings.Apps, cfg.ShowWebApp, site, server, view.QuickConnect);
            sb.Append("</section>");
        }

        sb.Append("<p class=\"foot\">Need a hand? Ask the person who runs this server.</p></main><script nonce=\"").Append(view.Nonce).Append("\">").Append(Script).Append("</script></body></html>");
        return sb.ToString();
    }

    /// <summary>One way to watch on a device: a row people click to see its steps.</summary>
    private sealed record Option(string Title, string Summary, string Steps);

    // The server name is already encoded in every method below.
    private static void Guide(StringBuilder sb, Device d, IReadOnlyList<GuideApp> apps, bool webApp, string site, string server, bool quickConnect)
    {
        // The first option is the recommended one: the website where it works well, otherwise the first app.
        var web = d.Kind switch
        {
            DeviceKind.Computer => new Option("Your web browser", "Nothing to install.", BrowserSteps(site, server, quickConnect)),
            DeviceKind.Phone when webApp => new Option("Home screen web app", "Nothing to install. Opens full screen, just like an app.", WebAppSteps(d, site, server, quickConnect)),
            _ => null
        };
        var several = apps.Count + (web is null ? 0 : 1) > 1;
        var options = apps.Select(a => new Option(E(a.Name), E(a.Note), AppSteps(d, a, site, server, quickConnect, !several))).ToList();
        if (web is not null)
        {
            options.Insert(0, web);
        }

        sb.Append("<h2>Watch on your ").Append(E(d.Noun)).Append("</h2>");
        if (!several)
        {
            sb.Append(options[0].Steps);
            return;
        }

        sb.Append("<p class=\"choose\">Choose how you'd like to watch.</p>");
        for (var i = 0; i < options.Count; i++)
        {
            // The shared name makes the browser close one option when another opens.
            sb.Append("<details class=\"option\" name=\"o-").Append(d.Key).Append('"').Append(i == 0 ? " open" : string.Empty)
              .Append("><summary><span class=\"what\"><span class=\"title\">").Append(options[i].Title)
              .Append(i == 0 ? "<span class=\"badge\">Recommended</span>" : string.Empty).Append("</span>");
            if (options[i].Summary.Length > 0)
            {
                sb.Append("<span class=\"sum\">").Append(options[i].Summary).Append("</span>");
            }

            sb.Append("</span><svg class=\"chev\" viewBox=\"0 0 24 24\" aria-hidden=\"true\"><path d='M6 9l6 6 6-6'/></svg></summary><div class=\"body\">")
              .Append(options[i].Steps).Append("</div></details>");
        }
    }

    private static string BrowserSteps(string site, string server, bool quickConnect) => Steps(
        Step("Open " + server + " in your browser", "Bookmark the page so it's easy to find again.", Button(site + "/web/", "Open " + WebUtility.HtmlDecode(server))),
        Step("Sign in and start watching", "Use your " + server + " username and password.", quickConnect ? CodeInstead() : string.Empty));

    private static string WebAppSteps(Device d, string site, string server, bool quickConnect)
    {
        var open = Button(site + "/web/", "Open " + WebUtility.HtmlDecode(server));
        var signIn = Step("Sign in and start watching", "Open it from your home screen and sign in with your " + server + " username and password.", quickConnect ? CodeInstead() : string.Empty);
        return AddButton(d, site, server) + (d.Key == "iphone"
            ? Steps(
                Step("Open " + server + " in Safari", "Use Safari for this, even if you normally use another browser.", open),
                SafariTaps(site, server),
                signIn)
            : Steps(
                Step("Open " + server + " in Chrome", "Other browsers work too, but their menus look a little different.", open),
                ChromeTaps(site, server),
                signIn));
    }

    // Where Share is depends on the iOS version and on Safari's tab layout, which a website can't see, so this covers each.
    private static string SafariTaps(string site, string server) =>
        Step("Tap the menu button " + MenuIcon, "It's at the left end of the address bar. On some iPhones it's <b>•••</b> on the right instead. If you already see " + ShareIcon + ", skip this step.", ShowMe(PhonePictures.Menu(site)))
        + Step("Tap Share " + ShareIcon, "It's in the menu that opens.", ShowMe(PhonePictures.Share(site)))
        + Step("Tap Add to Home Screen", "If you don't see it, tap <b>View More</b> or scroll down. Leave <b>Open as Web App</b> on, then tap <b>Add</b>.", ShowMe(PhonePictures.AddToHome(site) + PhonePictures.Confirm(WebUtility.HtmlDecode(server))));

    // Chrome renamed this menu item in 2026, so the step names the older ones too.
    private static string ChromeTaps(string site, string server) =>
        Step("Tap the ⋮ menu", "It's at the right end of the address bar.", ShowMe(PhonePictures.ChromeMenu(site)))
        + Step("Tap Install and create shortcut", "On some phones it's called <b>Install app</b> or <b>Add to Home screen</b>. Then tap <b>Install</b>, or <b>Add</b> if that's what you see.",
            ShowMe(PhonePictures.ChromeInstall(site) + PhonePictures.ChromeConfirm(site, WebUtility.HtmlDecode(server))));

    private static string ShowMe(string pictures) =>
        "<details class=\"where\"><summary>Show me where</summary>" + pictures + "<p>Your phone may look a little different.</p></details>";

    // Hidden until the script finds it works here: the visitor's own phone, at the address the app should open.
    // Android can install from the button. iPhones don't let a website do that, so there it shows the taps left.
    private static string AddButton(Device d, string site, string server)
    {
        var iphone = d.Key == "iphone";
        var taps = iphone
            ? Steps(
                SafariTaps(site, server))
            : Steps(
                ChromeTaps(site, server));
        return "<div class=\"add\" id=\"add-" + d.Key + "\" hidden><button type=\"button\" class=\"btn\">Add to home screen</button><p>Or follow the steps yourself:</p></div>"
            + "<dialog id=\"sheet-" + d.Key + "\" aria-labelledby=\"sheet-" + d.Key + "-h\"><h2 id=\"sheet-" + d.Key + "-h\" tabindex=\"-1\" autofocus>Almost there</h2><p>"
            + (iphone ? "Your iPhone or iPad needs you to finish this part." : "Your browser needs you to finish this part.") + "</p>" + taps
            + (iphone ? string.Empty : "<button type=\"button\" class=\"btn\" data-now hidden>Install now</button>")
            + "<button type=\"button\" class=\"btn quiet\" data-close>Close</button></dialog>";
    }

    private static string AppSteps(Device d, GuideApp app, string site, string server, bool quickConnect, bool withNote)
    {
        var name = "<b>" + E(app.Name) + "</b>";
        var note = withNote && !string.IsNullOrWhiteSpace(app.Note) ? " " + E(app.Note) : string.Empty;
        var tv = d.Kind == DeviceKind.Tv;
        var manual = app.Url == Devices.MoonfinManual;
        var install = d.Kind switch
        {
            DeviceKind.Tv when manual => name + " isn't in the " + E(d.Store) + " yet, so you add it from a computer. Its install guide shows each step.",
            DeviceKind.Tv => "On your " + E(d.Noun) + ", open the " + E(d.Store) + ", search for " + name + " and install it.",
            DeviceKind.Phone => "Get " + name + " from the " + E(d.Store) + ".",
            _ => "Download " + name + " and install it."
        };
        var button = d.Kind == DeviceKind.Computer && app.Url == Devices.MoonfinComputer
            ? "<div class=\"btns\">" + string.Concat(Devices.MoonfinDownloads.Select(x => Button(x.Url, x.System))) + "</div>"
            : IsWebLink(app.Url) ? Button(app.Url, manual ? "Open the install guide" : tv ? "See it in the store" : "Get " + app.Name, tv) : string.Empty;
        return Steps(
            Step("Install " + E(app.Name), install + note, button),
            Step("Enter the server address", "Open the app. When it asks for a server, enter this address exactly:", Address(site)),
            tv && quickConnect
                ? Step("Sign in and start watching", "There are two ways to sign in.", TvSignIn(d, site, server))
                : Step("Sign in and start watching", "Use your " + server + " username and password.", quickConnect ? CodeInstead() : string.Empty));
    }

    // People read the guide on a phone or computer, so that's where the button for entering the TV's code belongs.
    private static string TvSignIn(Device d, string site, string server) =>
        "<div class=\"ways\"><div class=\"way\"><h4>With Quick Connect</h4><ol class=\"code\"><li>In the app, choose <b>Quick Connect</b>. Your " + E(d.Noun)
        + " shows a code.</li><li>On your phone or computer, press the button below and sign in if it asks.</li><li>Type in the code. Your " + E(d.Noun) + " then signs in by itself.</li></ol>"
        + Button(site + "/web/#/quickconnect", "Enter your code") + "</div><div class=\"way\"><h4>With your password</h4><p>Use your " + server
        + " username and password. Choose this if the app doesn't offer Quick Connect.</p></div></div>";

    // Here the device being set up shows the code, so it has to be entered somewhere the person is already signed in.
    private static string CodeInstead() =>
        "<details class=\"where\"><summary>Sign in with a code instead</summary><ol class=\"code\"><li>On the sign-in screen, choose <b>Quick Connect</b> to get a code.</li>"
        + "<li>On another device where you're already signed in, open the menu under your profile picture and choose <b>Quick Connect</b>.</li><li>Type in the code. This device then signs in by itself.</li></ol></details>";

    private static string Steps(params string[] steps) => "<ol class=\"steps\">" + string.Concat(steps) + "</ol>";

    // Title and text are HTML: callers encode anything that came from the settings.
    private static string Step(string title, string text, string after = "") =>
        "<li><h3>" + title + "</h3><p>" + text + "</p>" + after + "</li>";

    private static string Button(string url, string text, bool quiet = false) =>
        "<a class=\"btn" + (quiet ? " quiet" : string.Empty) + "\" target=\"_blank\" rel=\"noopener noreferrer\" href=\"" + E(url) + "\">" + E(text) + "</a>";

    private static string Address(string site) =>
        "<div class=\"addr\"><code>" + E(site) + "</code><button type=\"button\" class=\"btn\" data-copy=\"" + E(site) + "\" hidden>Copy</button></div>";
}
