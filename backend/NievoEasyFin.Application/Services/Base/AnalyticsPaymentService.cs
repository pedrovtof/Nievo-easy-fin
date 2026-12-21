using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using NievoEasyFin.Application.Data.Views;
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
    private const int MaxGroupedMonths = 12;
    private const int MaxLookbackYears = 2;

    private readonly AnalyticsUserModel _analyticsUserModel;
    private readonly AnalyticsTransactionModel _analyticsTransactionModel;
    private readonly Func<DateTime> _utcNowProvider;

    /// <summary>
    /// Initializes a new instance of <see cref="AnalyticsPaymentService"/> with read-replica models.
    /// </summary>
    /// <param name="analyticsUserModel">Read-only Auth replica model used to verify user existence and active status.</param>
    /// <param name="analyticsTransactionModel">Read-only Core replica model used to aggregate payment analytics.</param>
    public AnalyticsPaymentService(
        AnalyticsUserModel analyticsUserModel,
        AnalyticsTransactionModel analyticsTransactionModel)
        : this(analyticsUserModel, analyticsTransactionModel, static () => DateTime.UtcNow)
    {
    }

    /// <summary>
    /// Initializes a new instance of <see cref="AnalyticsPaymentService"/> with an injectable UTC clock provider
    /// for deterministic time-boundary testing.
    /// </summary>
    /// <param name="analyticsUserModel">Read-only Auth replica model used to verify user existence and active status.</param>
    /// <param name="analyticsTransactionModel">Read-only Core replica model used to aggregate payment analytics.</param>
    /// <param name="utcNowProvider">Delegate returning the current UTC timestamp.</param>
    internal AnalyticsPaymentService(
        AnalyticsUserModel analyticsUserModel,
        AnalyticsTransactionModel analyticsTransactionModel,
        Func<DateTime> utcNowProvider)
    {
        _analyticsUserModel = analyticsUserModel;
        _analyticsTransactionModel = analyticsTransactionModel;
        _utcNowProvider = utcNowProvider ?? throw new ArgumentNullException(nameof(utcNowProvider));
    }

    /// <summary>
    /// Retrieves the authenticated user's daily payment summary balance for the requested date window.
    /// Validates request parameters and date boundaries prior to database access, verifies active user existence
    /// in the Auth read replica, aggregates daily inflows/outflows in the Core read replica, and computes overall totals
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

    /// <summary>
    /// Retrieves the authenticated user's monthly payment summary grouped by active goals and categories.
    /// Validates query parameters, strict <c>YYYY-MM</c> boundaries, 12-month grouping cap, and 2-year lookback limit
    /// before querying read replicas, resolves subcategory hierarchies to active root goals in memory when needed,
    /// and paginates the resulting distinct active goals.
    /// </summary>
    /// <param name="request">Query parameters including pagination, optional status/situation filters, monthly period window, unexpected filter keys, and JWT email claim.</param>
    /// <returns>An <see cref="IActionResult"/> wrapping <see cref="ResponseApiSucess"/> or <see cref="ResponseApiError"/>.</returns>
    public async Task<IActionResult> GetPaymentSummaryGoalsAsync(GetPaymentSummaryGoalsRequest request)
    {
        var validatorResult = await new GetPaymentSummaryGoalsValidatorAsync().ValidateAsync(request);
        if (!validatorResult.IsValid)
            return BadRequest(new ResponseApiError(validatorResult.Errors));

        if (request.GetUnexpectedQueryParameters().Count > 0)
            return BadRequest(new ResponseApiError(
                EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_UNEXPECTED_QUERY_FILTER
            ));

        if (!DateTime.TryParseExact(
            request.StartPeriod,
            "yyyy-MM",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime startMonth))
        {
            return BadRequest(new ResponseApiError(
                EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_START_PERIOD_FORMAT
            ));
        }

        if (!DateTime.TryParseExact(
            request.EndPeriod,
            "yyyy-MM",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime endMonth))
        {
            return BadRequest(new ResponseApiError(
                EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_END_PERIOD_FORMAT
            ));
        }

        if (startMonth > endMonth)
            return BadRequest(new ResponseApiError(
                EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_PERIOD_RANGE
            ));

        int groupedMonths = ((endMonth.Year - startMonth.Year) * 12) + (endMonth.Month - startMonth.Month) + 1;
        if (groupedMonths > MaxGroupedMonths)
            return BadRequest(new ResponseApiError(
                EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_PERIOD_EXCEEDS_MAX_MONTHS
            ));

        DateTime utcNow = _utcNowProvider();
        DateTime earliestAllowedMonth = new DateTime(utcNow.Year, utcNow.Month, 1).AddYears(-MaxLookbackYears);
        if (startMonth < earliestAllowedMonth)
            return BadRequest(new ResponseApiError(
                EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_PERIOD_EXCEEDS_MAX_LOOKBACK
            ));

        var user = await _analyticsUserModel.GetActiveUserByEmailAsync(request.GetEmail());
        if (user == null)
            return NotFound(new ResponseApiError(
                EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_404_USER_NOT_FOUND
            ));

        DateTime endDateExclusive = endMonth.Year == 9999 && endMonth.Month == 12
            ? DateTime.MaxValue
            : endMonth.AddMonths(1);

        var transactionRows = await _analyticsTransactionModel.GetPaymentSummaryGoalsTransactionsAsync(
            user.Id,
            startMonth,
            endDateExclusive,
            request.TransactionStatusId,
            request.TransactionSituationId
        );

        if (transactionRows.Count == 0)
        {
            return Ok(new ResponseApiSucess(
                new ResponsePaginationBase<GetPaymentSummaryGoalsResponse>(
                    request.Page,
                    request.PageSize,
                    0,
                    new List<GetPaymentSummaryGoalsResponse>()
                ),
                EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_200_SUCCESS
            ));
        }

        Dictionary<int, AnalyticsCategoryGoalHierarchyView>? categoryHierarchyById = null;
        if (transactionRows.Any(row => !row.GoalId.HasValue && row.ParentCategory.HasValue))
        {
            var hierarchyNodes = await _analyticsTransactionModel.GetUserCategoryGoalHierarchyAsync(user.Id);
            categoryHierarchyById = hierarchyNodes.ToDictionary(node => node.CategoryId);
        }

        var resolvedEntries = new List<(ResolvedGoalInfo Goal, PaymentSummaryGoalsTransactionView Row)>(transactionRows.Count);
        foreach (var row in transactionRows)
        {
            var resolvedGoal = ResolveActiveGoal(row, categoryHierarchyById);
            if (resolvedGoal.HasValue)
            {
                resolvedEntries.Add((resolvedGoal.Value, row));
            }
        }

        if (resolvedEntries.Count == 0)
        {
            return Ok(new ResponseApiSucess(
                new ResponsePaginationBase<GetPaymentSummaryGoalsResponse>(
                    request.Page,
                    request.PageSize,
                    0,
                    new List<GetPaymentSummaryGoalsResponse>()
                ),
                EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_200_SUCCESS
            ));
        }

        var groupedGoals = resolvedEntries
            .GroupBy(entry => entry.Goal.GoalId)
            .Select(group => new
            {
                Goal = group.First().Goal,
                Rows = group.Select(entry => entry.Row).ToList()
            })
            .OrderBy(group => group.Goal.GoalName, StringComparer.OrdinalIgnoreCase)
            .ThenBy(group => group.Goal.GoalId)
            .ToList();

        int totalGoals = groupedGoals.Count;
        var pagedGoals = groupedGoals
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

        if (pagedGoals.Count == 0)
        {
            return Ok(new ResponseApiSucess(
                new ResponsePaginationBase<GetPaymentSummaryGoalsResponse>(
                    request.Page,
                    request.PageSize,
                    totalGoals,
                    new List<GetPaymentSummaryGoalsResponse>()
                ),
                EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_200_SUCCESS
            ));
        }

        var goalDetails = new List<PaymentSummaryGoalsDetailItemResponse>(pagedGoals.Count);
        foreach (var goalGroup in pagedGoals)
        {
            var orderedPeriods = new Dictionary<string, object>();

            var rowsByPeriod = goalGroup.Rows
                .GroupBy(row => row.Period, StringComparer.Ordinal)
                .OrderByDescending(periodGroup => periodGroup.Key, StringComparer.Ordinal);

            foreach (var periodGroup in rowsByPeriod)
            {
                var categories = periodGroup
                    .OrderBy(row => row.CategoryName, StringComparer.OrdinalIgnoreCase)
                    .ThenBy(row => row.CategoryId)
                    .Select(row => new PaymentSummaryGoalsCategoryItemResponse(row))
                    .ToList();

                orderedPeriods[periodGroup.Key] = categories;
            }

            goalDetails.Add(new PaymentSummaryGoalsDetailItemResponse(
                goalGroup.Goal.GoalName,
                goalGroup.Goal.IsPercent,
                goalGroup.Goal.GoalAmount,
                orderedPeriods
            ));
        }

        var summaryItem = new GetPaymentSummaryGoalsResponse(startMonth, endMonth, goalDetails);

        var paginatedResponse = new ResponsePaginationBase<GetPaymentSummaryGoalsResponse>(
            request.Page,
            request.PageSize,
            totalGoals,
            new List<GetPaymentSummaryGoalsResponse> { summaryItem }
        );

        return Ok(new ResponseApiSucess(
            paginatedResponse,
            EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_200_SUCCESS
        ));
    }

    /// <summary>
    /// Resolves the active goal associated with an aggregated transaction row directly or by traversing
    /// the user's in-memory category hierarchy with cycle detection.
    /// </summary>
    /// <param name="row">Monthly category aggregation row returned from <c>CoreReplica</c>.</param>
    /// <param name="categoryHierarchyById">Optional lookup of all user categories to their parent and active goal metadata.</param>
    /// <returns>The resolved <see cref="ResolvedGoalInfo"/> when an active goal is reached; otherwise <see langword="null"/>.</returns>
    private static ResolvedGoalInfo? ResolveActiveGoal(
        PaymentSummaryGoalsTransactionView row,
        Dictionary<int, AnalyticsCategoryGoalHierarchyView>? categoryHierarchyById)
    {
        if (row.GoalId.HasValue && row.GoalAmount.HasValue && row.IsPercent.HasValue)
        {
            return new ResolvedGoalInfo(
                row.GoalId.Value,
                row.GoalName ?? string.Empty,
                row.GoalAmount.Value,
                row.IsPercent.Value
            );
        }

        if (!row.ParentCategory.HasValue || categoryHierarchyById is null)
        {
            return null;
        }

        var visitedCategoryIds = new HashSet<int> { row.CategoryId };
        int? currentCategoryId = row.ParentCategory;

        while (currentCategoryId.HasValue && visitedCategoryIds.Add(currentCategoryId.Value))
        {
            if (!categoryHierarchyById.TryGetValue(currentCategoryId.Value, out var node))
            {
                return null;
            }

            if (node.ActiveGoalId.HasValue && node.GoalAmount.HasValue && node.IsPercent.HasValue)
            {
                return new ResolvedGoalInfo(
                    node.ActiveGoalId.Value,
                    node.GoalName ?? string.Empty,
                    node.GoalAmount.Value,
                    node.IsPercent.Value
                );
            }

            currentCategoryId = node.ParentCategory;
        }

        return null;
    }

    /// <summary>
    /// Immutable active goal descriptor used during in-memory grouping and pagination.
    /// </summary>
    private readonly record struct ResolvedGoalInfo(
        int GoalId,
        string GoalName,
        int GoalAmount,
        bool IsPercent);
}
