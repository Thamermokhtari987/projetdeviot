using Microsoft.AspNetCore.Mvc;

namespace MonitoringApi.Controllers;

/// <summary>
/// Health check endpoint to verify API availability.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    /// <summary>
    /// Returns the current health status and UTC timestamp of the API.
    /// </summary>
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            status = "Healthy",
            service = "MonitoringIoT.Api",
            timestampUtc = DateTime.UtcNow
        });
    }
}
