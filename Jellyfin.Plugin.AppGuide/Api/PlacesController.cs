using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Jellyfin.Plugin.AppGuide.Api;

/// <summary>For the settings page. Apart from the guide's own controller, which lets everyone in.</summary>
[ApiController]
[Authorize(Policy = "RequiresElevation")]
[Route("guide/places")]
[ApiExplorerSettings(IgnoreApi = true)]
public class PlacesController : ControllerBase
{
    /// <summary>Which of the plugins the guide can add its link to are installed.</summary>
    [HttpGet]
    [Produces("application/json")]
    public IActionResult Get() => Ok(OtherPlugins.States());
}
