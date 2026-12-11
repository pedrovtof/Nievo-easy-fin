using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NievoEasyFin.Application.Interfaces.Response;
using NievoEasyFin.Application.Interfaces.Services;

namespace NievoEasyFin.Analytics.Controllers.Admin;

/// <summary>
/// Controller responsible for validating server health in the Analytics service.
/// </summary>
[ApiController]
[Route("api/admin/v1/[controller]")]
public class HealthCheckController : ControllerBase
{
    private readonly IAnalyticsHealthCheckService _analyticsHealthCheckService;

    /// <summary>
    /// Initializes a new instance of the <see cref="HealthCheckController"/> class.
    /// </summary>
    /// <param name="analyticsHealthCheckService">Service responsible for executing Analytics health check operations.</param>
    public HealthCheckController(IAnalyticsHealthCheckService analyticsHealthCheckService)
    {
        _analyticsHealthCheckService = analyticsHealthCheckService;
    }

    /// <summary>
    /// Validates whether the Analytics API server is alive.
    /// </summary>
    /// <response code="200">Returns ALIVE message inside ResponseApiSucess with enum code.</response>
    [HttpGet("")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ResponseApiSucess), StatusCodes.Status200OK)]
    public async Task<IActionResult> HealthCheckAsync()
    {
        return await _analyticsHealthCheckService.HealthCheckAsync();
    }
}
