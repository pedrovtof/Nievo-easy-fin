using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NievoEasyFin.Application.Interfaces.Request;
using NievoEasyFin.Application.Interfaces.Response;
using NievoEasyFin.Application.Interfaces.Services;
using NievoEasyFin.Application.Services.Security;

namespace NievoEasyFin.Core.Controllers.Public;

/// <summary>
/// Controller responsible for payment.
/// </summary>
[ApiController]
[Route("api/public/v1/[controller]")]
public class PaymentController : Controller
{
    private readonly IPaymentService _paymentService;

    private readonly JsonWebTokenService _jsonWebTokenService;

    public PaymentController(IPaymentService paymentService, JsonWebTokenService jsonWebTokenService)
    {
        _paymentService = paymentService;
        _jsonWebTokenService = jsonWebTokenService;
    }

    /// <summary>
    /// Search for transactions status
    /// </summary>
    /// <param name="authorization">Token JWT</param>
    /// <param name="request">GetPaymentTransactionStatusRequest</param>
    /// <returns></returns>
    [HttpGet("status")]
    [Authorize]
    [ProducesResponseType(typeof(ResponseApiSucess), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetPaymentTransactionStatus([FromHeader] string authorization, [FromQuery] GetPaymentTransactionStatusRequest request)
        => await _paymentService.GetPaymentTransactionStatus(request);

    /// <summary>
    /// Search for transactions type
    /// </summary>
    /// <param name="authorization">Token JWT</param>
    /// <param name="request">GetPaymentTransactionTypeRequest</param>
    /// <returns></returns>
    [HttpGet("type")]
    [Authorize]
    [ProducesResponseType(typeof(ResponseApiSucess), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetPaymentTransactionType([FromHeader] string authorization, [FromQuery] GetPaymentTransactionTypeRequest request)
        => await _paymentService.GetPaymentTransactionType(request);

    /// <summary>
    /// Search for scheduler types
    /// </summary>
    /// <param name="authorization">Token JWT</param>
    /// <param name="request">GetPaymentSchedulerRequest</param>
    /// <returns></returns>
    [HttpGet("scheduler")]
    [Authorize]
    [ProducesResponseType(typeof(ResponseApiSucess), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetPaymentScheduler([FromHeader] string authorization, [FromQuery] GetPaymentSchedulerRequest request)
        => await _paymentService.GetPaymentScheduler(request);

    /// <summary>
    /// Creates a new user payment transaction.
    /// </summary>
    /// <param name="authorization">Token JWT</param>
    /// <param name="request">PostPaymentTransactionRequest</param>
    /// <returns>IActionResult</returns>
    [HttpPost("")]
    [Authorize]
    [ProducesResponseType(typeof(ResponseApiSucess), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> PostPaymentTransaction([FromHeader] string authorization, [FromBody] PostPaymentTransactionRequest request)
    {
        request.SetEmail(
            await _jsonWebTokenService.GetClaimValue(authorization, "email")
        );
        return await _paymentService.PostPaymentTransaction(request);
    }

    /// <summary>
    /// Search for an user payment transaction.
    /// </summary>
    /// <param name="authorization">Token JWT</param>
    /// <param name="request">GetPaymentTransactionRequest</param>
    /// <returns>IActionResult</returns>
    [HttpGet("")]
    [Authorize]
    [ProducesResponseType(typeof(ResponseApiSucess), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetPaymentTransaction([FromHeader] string authorization, [FromQuery] GetPaymentTransactionRequest request)
    {
        request.SetEmail(
            await _jsonWebTokenService.GetClaimValue(authorization, "email")
        );
        return await _paymentService.GetPaymentTransaction(request);
    }

    /// <summary>
    /// Search for transactions situation
    /// </summary>
    /// <param name="authorization">Token JWT</param>
    /// <param name="request">GetPaymentTransactionSituationRequest</param>
    /// <returns></returns>
    [HttpGet("situation")]
    [Authorize]
    [ProducesResponseType(typeof(ResponseApiSucess), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetPaymentTransactionSituation([FromHeader] string authorization, [FromQuery] GetPaymentTransactionSituationRequest request)
        => await _paymentService.GetPaymentTransactionSituation(request);

    /// <summary>
    /// Partially updates an existing user payment transaction.
    /// </summary>
    /// <param name="authorization">Token JWT</param>
    /// <param name="request">PatchPaymentTransactionRequest</param>
    /// <returns>IActionResult</returns>
    [HttpPatch("")]
    [Authorize]
    [ProducesResponseType(typeof(ResponseApiSucess), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> PatchPaymentTransaction([FromHeader] string authorization, [FromBody] PatchPaymentTransactionRequest request)
    {
        request.SetEmail(
            await _jsonWebTokenService.GetClaimValue(authorization, "email")
        );
        return await _paymentService.PatchPaymentTransaction(request);
    }

    /// <summary>
    /// Cancels an existing user payment transaction by UUID identifier.
    /// </summary>
    /// <param name="authorization">Token JWT</param>
    /// <param name="request">DeletePaymentTransactionRequest</param>
    /// <returns>IActionResult</returns>
    [HttpDelete("")]
    [Authorize]
    [ProducesResponseType(typeof(ResponseApiSucess), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeletePaymentTransaction([FromHeader] string authorization, [FromQuery] DeletePaymentTransactionRequest request)
    {
        request.SetEmail(
            await _jsonWebTokenService.GetClaimValue(authorization, "email")
        );
        return await _paymentService.DeletePaymentTransaction(request);
    }
}
