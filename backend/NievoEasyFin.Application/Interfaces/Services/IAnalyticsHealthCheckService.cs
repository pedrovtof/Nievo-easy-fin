using Microsoft.AspNetCore.Mvc;

namespace NievoEasyFin.Application.Interfaces.Services;

/// <summary>
/// Interface for Analytics health check operations.
/// </summary>
public interface IAnalyticsHealthCheckService
{
    /// <summary>
    /// Validates whether the Analytics API server is alive and returns a standardized success response.
    /// </summary>
    /// <returns>An <see cref="IActionResult"/> containing <see cref="Response.ResponseApiSucess"/> with the health status payload.</returns>
    Task<IActionResult> HealthCheckAsync();
}
