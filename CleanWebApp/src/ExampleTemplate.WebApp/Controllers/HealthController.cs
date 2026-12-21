using Microsoft.AspNetCore.Mvc;

namespace ExampleTemplate.WebApp.Controllers;

/// <summary>
/// Provides a base endpoint for polling app status.
/// </summary>
[ApiController]
[Route("api")]
[Produces("application/json")]
public sealed class PingController
    : ControllerBase
{
    /// <summary>
    /// Returns a base endpoint response to show the app is running.
    /// </summary>
    /// <returns>An HTTP 200 OK response if the application is running.</returns>
    [HttpGet]
    public IActionResult GetAsync()
    {
        return Ok();
    }
}
