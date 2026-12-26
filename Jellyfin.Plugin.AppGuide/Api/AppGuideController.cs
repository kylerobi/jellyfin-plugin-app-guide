using System.Text;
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
    public IActionResult Get()
    {
        var cfg = Plugin.Instance?.Configuration ?? new PluginConfiguration();
        var site = Uri.TryCreate(cfg.PublicUrl?.Trim(), UriKind.Absolute, out var u)
                   && (u.Scheme == Uri.UriSchemeHttp || u.Scheme == Uri.UriSchemeHttps)
            ? u.GetLeftPart(UriPartial.Path).TrimEnd('/')
            : Request.Scheme + "://" + Request.Host.Value + Request.PathBase.ToUriComponent().TrimEnd('/');

        Response.Headers.CacheControl = "no-cache";
        Response.Headers["X-Content-Type-Options"] = "nosniff";
        Response.Headers["Referrer-Policy"] = "no-referrer";
        Response.Headers["Content-Security-Policy"] = "default-src 'none'; img-src 'self'; style-src 'unsafe-inline'; base-uri 'none'; form-action 'none'; frame-ancestors 'self'";
        return Content(GuidePage.Render(cfg, site), "text/html; charset=utf-8", Encoding.UTF8);
    }
}
