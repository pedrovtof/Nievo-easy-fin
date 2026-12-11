using Microsoft.AspNetCore.Mvc;
using NievoEasyFin.Application.Interfaces.Enum;
using NievoEasyFin.Application.Interfaces.Response;
using NievoEasyFin.Application.Interfaces.Services;

namespace NievoEasyFin.Application.Services.Base;

/// <summary>
/// Service responsible for validating the operational status of the Analytics API.
/// </summary>
public class AnalyticsHealthCheckService : Controller, IAnalyticsHealthCheckService
{
    /// <summary>
    /// Validates whether the Analytics API server is alive and returns a standardized success response.
    /// </summary>
    /// <returns>An <see cref="IActionResult"/> wrapping <see cref="GetAnalyticsHealthCheckResponse"/> inside <see cref="ResponseApiSucess"/>.</returns>
    public async Task<IActionResult> HealthCheckAsync()
    {
        var response = new GetAnalyticsHealthCheckResponse("Alive");
        IActionResult result = Ok(new ResponseApiSucess(
            response,
            EnumErrosApi.HEALTHCHECK_ANALYTICSSERVICE_200_ALIVE
        ));
        return await Task.FromResult(result);
    }
}
