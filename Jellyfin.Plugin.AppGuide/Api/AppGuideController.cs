using System.Text;
using System.Text.Json.Nodes;
using Jellyfin.Plugin.AppGuide.Configuration;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Jellyfin.Plugin.AppGuide.Api;

/// <summary>Serves the public guide page at /guide. No sign-in needed.</summary>
[Route("guide")]
[AllowAnonymous]
public class AppGuideController : ControllerBase
{
    [HttpGet]
    [HttpHead]
    public IActionResult Get([FromQuery] string? device = null, [FromQuery] string? joined = null)
    {
        var cfg = Plugin.Instance?.Configuration ?? new PluginConfiguration();
        var site = Uri.TryCreate(cfg.PublicUrl?.Trim(), UriKind.Absolute, out var u)
                   && (u.Scheme == Uri.UriSchemeHttp || u.Scheme == Uri.UriSchemeHttps)
            ? u.GetLeftPart(UriPartial.Path).TrimEnd('/')
            : Request.Scheme + "://" + Request.Host.Value + Request.PathBase.ToUriComponent().TrimEnd('/');

        string? cssHref = null;
        if (!string.IsNullOrWhiteSpace(cfg.CustomCss))
        {
            var hash = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(Encoding.UTF8.GetBytes(cfg.CustomCss)))[..12];
            cssHref = Request.PathBase.ToUriComponent().TrimEnd('/') + "/guide/custom.css?v=" + hash;
        }

        var nonce = Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(16));
        Response.Headers.CacheControl = "no-cache";
        Response.Headers.Vary = "User-Agent";
        Response.Headers["X-Content-Type-Options"] = "nosniff";
        Response.Headers["Referrer-Policy"] = "no-referrer";
        Response.Headers["Content-Security-Policy"] = "default-src 'none'; img-src 'self' https: data:; font-src https: data:; style-src 'self' 'unsafe-inline' https:; script-src 'nonce-" + nonce + "'; manifest-src 'self'; base-uri 'none'; form-action 'none'; frame-ancestors 'self'";
        var view = new GuidePage.View(
            site,
            string.IsNullOrEmpty(device) ? Devices.Guess(Request.Headers.UserAgent) : device.ToLowerInvariant(),
            Plugin.Instance?.QuickConnectOn ?? false,
            nonce,
            cssHref,
            Request.PathBase.ToUriComponent().TrimEnd('/') + "/web/",
            Plugin.Instance?.ServerName ?? "Jellyfin",
            joined == "1");
        return Content(GuidePage.Render(cfg, view), "text/html; charset=utf-8", Encoding.UTF8);
    }

    /// <summary>The built-in texts and app list, so the settings page can start filled in. Holds no settings.</summary>
    [HttpGet("defaults")]
    [Produces("application/json")]
    public IActionResult Defaults() => Ok(new
    {
        Title = GuidePage.DefaultTitle,
        Intro = GuidePage.DefaultIntro,
        LoginLinkText = GuidePage.DefaultLinkText,
        Devices = Devices.All.Select(d => new { d.Key, d.Name, Hidden = false, d.Apps })
    });

    /// <summary>
    /// Jellyfin's own web app details with this server's name, so an app installed from the guide is called that.
    /// It has its own id: with Jellyfin's, the browser would later rename the app back to "Jellyfin".
    /// </summary>
    [HttpGet("app.webmanifest")]
    [HttpHead("app.webmanifest")]
    public IActionResult Manifest()
    {
        var root = Request.PathBase.ToUriComponent().TrimEnd('/');
        var web = root + "/web/";
        try
        {
            var file = Path.Combine(Plugin.Instance!.WebClientPath!, "manifest.json");
            var manifest = JsonNode.Parse(System.IO.File.ReadAllText(file))!.AsObject();
            var name = Plugin.Instance.ServerName;
            manifest["name"] = name;
            manifest["short_name"] = name;
            manifest["id"] = root + "/guide/app";
            manifest["scope"] = web;
            manifest["start_url"] = web + (manifest["start_url"]?.GetValue<string>() ?? string.Empty);
            foreach (var icon in manifest["icons"]!.AsArray())
            {
                icon!["src"] = web + icon["src"]!.GetValue<string>();
            }

            Response.Headers.CacheControl = "no-cache";
            Response.Headers["X-Content-Type-Options"] = "nosniff";
            return Content(manifest.ToJsonString(), "application/manifest+json; charset=utf-8", Encoding.UTF8);
        }
        catch (Exception)
        {
            // Not the file this expects (a changed web client, say): Jellyfin's own still installs, under its own name.
            return Redirect(web + "manifest.json");
        }
    }

    [HttpGet("custom.css")]
    [HttpHead("custom.css")]
    public IActionResult CustomCss()
    {
        var cfg = Plugin.Instance?.Configuration ?? new PluginConfiguration();
        Response.Headers.CacheControl = "no-cache";
        Response.Headers["X-Content-Type-Options"] = "nosniff";
        return Content(cfg.CustomCss ?? string.Empty, "text/css; charset=utf-8", Encoding.UTF8);
    }
}
