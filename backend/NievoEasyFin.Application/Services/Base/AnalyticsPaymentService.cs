using Microsoft.AspNetCore.Mvc;
using NievoEasyFin.Application.Interfaces.Enum;
using NievoEasyFin.Application.Interfaces.Request;
using NievoEasyFin.Application.Interfaces.Response;
using NievoEasyFin.Application.Interfaces.Services;
using NievoEasyFin.Application.Interfaces.Validator;
using NievoEasyFin.Application.Models;

namespace NievoEasyFin.Application.Services.Base;

/// <summary>
/// Service responsible for read-only payment analytics queries using replica database models.
/// </summary>
public class AnalyticsPaymentService : Controller, IAnalyticsPaymentService
{
    private readonly AnalyticsUserModel _analyticsUserModel;
    private readonly AnalyticsTransactionModel _analyticsTransactionModel;

    /// <summary>
    /// Initializes a new instance of <see cref="AnalyticsPaymentService"/> with read-replica models.
    /// </summary>
    /// <param name="analyticsUserModel">Read-only Auth replica model used to verify user existence and active status.</param>
    /// <param name="analyticsTransactionModel">Read-only Core replica model used to aggregate monthly payment balances.</param>
    public AnalyticsPaymentService(
        AnalyticsUserModel analyticsUserModel,
        AnalyticsTransactionModel analyticsTransactionModel)
    {
        _analyticsUserModel = analyticsUserModel;
        _analyticsTransactionModel = analyticsTransactionModel;
    }

    /// <summary>
    /// Retrieves the authenticated user's monthly payment summary balance for the requested date window.
    /// Validates request parameters and date boundaries prior to database access, verifies active user existence
    /// in the Auth read replica, aggregates monthly inflows/outflows in the Core read replica, and computes overall totals
    /// in the application layer.
    /// </summary>
    /// <param name="request">Query parameters including pagination, date window, unexpected filter keys, and JWT email claim.</param>
    /// <returns>An <see cref="IActionResult"/> wrapping <see cref="ResponseApiSucess"/> or <see cref="ResponseApiError"/>.</returns>
    public async Task<IActionResult> GetPaymentSummaryBalanceAsync(GetPaymentSummaryBalanceRequest request)
    {
        var validatorResult = await new GetPaymentSummaryBalanceValidatorAsync().ValidateAsync(request);
        if (!validatorResult.IsValid)
            return BadRequest(new ResponseApiError(validatorResult.Errors));

        if (request.GetUnexpectedQueryParameters().Count > 0)
            return BadRequest(new ResponseApiError(
                EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_UNEXPECTED_QUERY_FILTER
            ));

        DateTime fromDate = request.FromDate!.Value.Date;
        DateTime toDate = request.ToDate!.Value.Date;

        if (fromDate > toDate)
            return BadRequest(new ResponseApiError(
                EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_INVALID_DATE_RANGE
            ));

        if (toDate > fromDate.AddYears(1))
            return BadRequest(new ResponseApiError(
                EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_PERIOD_EXCEEDS_MAX_RANGE
            ));

        var user = await _analyticsUserModel.GetActiveUserByEmailAsync(request.GetEmail());
        if (user == null)
            return NotFound(new ResponseApiError(
                EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_404_USER_NOT_FOUND
            ));

        DateTime toDateExclusive = toDate.AddDays(1);
        var (periods, records) = await _analyticsTransactionModel.GetPaymentSummaryBalanceByPeriodAsync(
            request.Page,
            request.PageSize,
            user.Id,
            fromDate,
            toDateExclusive
        );

        if (!periods.Any())
        {
            return Ok(new ResponseApiSucess(
                new ResponsePaginationBase<GetPaymentSummaryBalanceResponse>(
                    request.Page,
                    request.PageSize,
                    0,
                    new List<GetPaymentSummaryBalanceResponse>()
                ),
                EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_200_SUCCESS
            ));
        }

        var summaryItem = new GetPaymentSummaryBalanceResponse(fromDate, toDate, periods);

        var paginatedResponse = new ResponsePaginationBase<GetPaymentSummaryBalanceResponse>(
            request.Page,
            request.PageSize,
            records,
            new List<GetPaymentSummaryBalanceResponse> { summaryItem }
        );

        return Ok(new ResponseApiSucess(
            paginatedResponse,
            EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_200_SUCCESS
        ));
    }
}
