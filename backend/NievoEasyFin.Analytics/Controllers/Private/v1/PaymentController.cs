using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NievoEasyFin.Application.Interfaces.Request;
using NievoEasyFin.Application.Interfaces.Response;
using NievoEasyFin.Application.Interfaces.Services;
using NievoEasyFin.Application.Services.Security;

namespace NievoEasyFin.Analytics.Controllers.Private;

/// <summary>
/// Private Analytics controller responsible for read-only payment summary endpoints.
/// </summary>
[ApiController]
[Route("api/private/v1/payment")]
public class PaymentController : Controller
{
    private readonly IAnalyticsPaymentService _analyticsPaymentService;
    private readonly JsonWebTokenService _jsonWebTokenService;

    /// <summary>
    /// Initializes a new instance of the <see cref="PaymentController"/> class.
    /// </summary>
    /// <param name="analyticsPaymentService">Service responsible for Analytics payment balance aggregations.</param>
    /// <param name="jsonWebTokenService">Service responsible for extracting claims from the Bearer JWT token.</param>
    public PaymentController(
        IAnalyticsPaymentService analyticsPaymentService,
        JsonWebTokenService jsonWebTokenService)
    {
        _analyticsPaymentService = analyticsPaymentService;
        _jsonWebTokenService = jsonWebTokenService;
    }

    /// <summary>
    /// Retrieves the authenticated user's monthly payment summary balance within the requested date range.
    /// </summary>
    /// <param name="authorization">Bearer JWT token header containing the user email claim.</param>
    /// <param name="request">Pagination and date window query parameters (<c>page</c>, <c>page_size</c>, <c>from_date</c>, <c>to_date</c>).</param>
    /// <response code="200">Returns the paginated payment summary balance inside <see cref="ResponseApiSucess"/>.</response>
    /// <response code="400">Returns standardized validation or filter errors inside <see cref="ResponseApiError"/>.</response>
    /// <response code="404">Returns standardized error inside <see cref="ResponseApiError"/> when no active user matches the token email.</response>
    [HttpGet("summary-balance")]
    [Authorize]
    [ProducesResponseType(typeof(ResponseApiSucess), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPaymentSummaryBalanceAsync(
        [FromHeader] string authorization,
        [FromQuery] GetPaymentSummaryBalanceRequest request)
    {
        request.SetEmail(
            await _jsonWebTokenService.GetClaimValue(authorization, "email")
        );

        if (Request is not null)
        {
            request.SetUnexpectedQueryParameters(Request.Query.Keys);
        }

        return await _analyticsPaymentService.GetPaymentSummaryBalanceAsync(request);
    }
}
