using Microsoft.AspNetCore.Mvc;
using CoffeeNChill.Gateway.Exceptions;
namespace CoffeeNChill.Gateway.Controllers;

/// <summary>Health check used to confirm the gateway is running.</summary>
[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    /// <summary>Returns the gateway's current status.</summary>
    /// <response code="200">The gateway is running.</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult Get() => Ok(new { status = "Healthy", service = "CoffeeNChill.Gateway" });

    [HttpGet("boom")]
    public IActionResult Boom() => throw new InvalidOperationException("Test exception");

    [HttpGet("missing")]
    public IActionResult Missing() => throw new NotFoundException("Order ORD-0000 was not found.");
}