using Microsoft.AspNetCore.Mvc;
using NievoEasyFin.Application.Interfaces.Request;

namespace NievoEasyFin.Application.Interfaces.Services;

/// <summary>
/// Service contract for Analytics payment read-only aggregation endpoints.
/// </summary>
public interface IAnalyticsPaymentService
{
    /// <summary>
    /// Retrieves the authenticated user's daily payment summary balance for the requested date window.
    /// </summary>
    /// <param name="request">Query parameters including pagination, date window, and JWT email claim.</param>
    /// <returns>An <see cref="IActionResult"/> wrapping the standardized API success or error envelope.</returns>
    Task<IActionResult> GetPaymentSummaryBalanceAsync(GetPaymentSummaryBalanceRequest request);

    /// <summary>
    /// Retrieves the authenticated user's monthly payment summary grouped by active goals and categories.
    /// </summary>
    /// <param name="request">Query parameters including pagination, optional status/situation filters, monthly period window, and JWT email claim.</param>
    /// <returns>An <see cref="IActionResult"/> wrapping the standardized API success or error envelope.</returns>
    Task<IActionResult> GetPaymentSummaryGoalsAsync(GetPaymentSummaryGoalsRequest request);
}
