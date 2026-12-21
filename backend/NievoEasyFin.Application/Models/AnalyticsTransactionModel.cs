using System.Text;
using Dapper;
using Microsoft.EntityFrameworkCore;
using NievoEasyFin.Application.Data.Context.Database;
using NievoEasyFin.Application.Data.Entities;
using NievoEasyFin.Application.Data.Views;
using NievoEasyFin.Application.Interfaces.Enum;

namespace NievoEasyFin.Application.Models;

/// <summary>
/// Read-only Analytics model for executing payment aggregation queries exclusively against <see cref="CoreReplica"/>.
/// </summary>
public class AnalyticsTransactionModel : TransactionEntity
{
    private readonly CoreReplica _coreReplicaNodeDatabase;

    /// <summary>
    /// Initializes a new instance of <see cref="AnalyticsTransactionModel"/> bound strictly to the Core read-replica context.
    /// </summary>
    /// <param name="coreReplicaNodeDatabase">Core PostgreSQL read-replica database context.</param>
    public AnalyticsTransactionModel(CoreReplica coreReplicaNodeDatabase)
    {
        _coreReplicaNodeDatabase = coreReplicaNodeDatabase;
    }

    /// <summary>
    /// Aggregates a user's payment transactions by <c>YYYY-MM-DD</c> daily period within the specified payment date range,
    /// excluding cancelled and refunded transactions, ordered descending by period and paginated via window count.
    /// </summary>
    /// <param name="page">One-based page number.</param>
    /// <param name="pageSize">Maximum number of daily periods to return per page.</param>
    /// <param name="userId">Validated active user identifier.</param>
    /// <param name="fromDate">Inclusive start date (midnight boundary).</param>
    /// <param name="toDateExclusive">Exclusive upper date bound (day following the inclusive end date).</param>
    /// <returns>A tuple containing the paginated list of <see cref="PaymentSummaryBalancePeriodView"/> entries and total distinct daily period count.</returns>
    public async Task<(List<PaymentSummaryBalancePeriodView>, int)> GetPaymentSummaryBalanceByPeriodAsync(
        int page,
        int pageSize,
        int userId,
        DateTime fromDate,
        DateTime toDateExclusive)
    {
        DateTime normalizedFromDate = DateTime.SpecifyKind(fromDate.Date, DateTimeKind.Unspecified);
        DateTime normalizedToDateExclusive = DateTime.SpecifyKind(toDateExclusive.Date, DateTimeKind.Unspecified);

        DynamicParameters parameters = new();
        parameters.Add("userId", userId);
        parameters.Add("fromDate", normalizedFromDate);
        parameters.Add("toDateExclusive", normalizedToDateExclusive);
        parameters.Add("entradaSituationId", (int)EnumTransactionSituation.ENTRADA);
        parameters.Add("saidaSituationId", (int)EnumTransactionSituation.SAIDA);
        parameters.Add("cancelledStatusId", (int)EnumTransactionStatus.CANCELADO);
        parameters.Add("refundedStatusId", (int)EnumTransactionStatus.ESTORNADO);
        parameters.Add("limit", pageSize);
        parameters.Add("offset", (page - 1) * pageSize);

        const string sql = @"
            SELECT
                TO_CHAR(t.pay_date, 'YYYY-MM-DD') AS Period,
                COALESCE(SUM(CASE WHEN t.transaction_situation_id = @entradaSituationId THEN ABS(t.amount) ELSE 0 END), 0) AS Income,
                COALESCE(SUM(CASE WHEN t.transaction_situation_id = @saidaSituationId THEN ABS(t.amount) ELSE 0 END), 0) AS Outcome,
                COUNT(*) OVER() AS Records
            FROM payment.""transaction"" t
            WHERE t.user_id = @userId
              AND t.pay_date >= @fromDate
              AND t.pay_date < @toDateExclusive
              AND t.transaction_status_id NOT IN (@cancelledStatusId, @refundedStatusId)
            GROUP BY TO_CHAR(t.pay_date, 'YYYY-MM-DD')
            ORDER BY Period DESC
            LIMIT @limit
            OFFSET @offset";

        var connection = _coreReplicaNodeDatabase.Database.GetDbConnection();

        var periods = (await connection.QueryAsync<PaymentSummaryBalancePeriodView>(sql, parameters)).ToList();
        int records = periods.FirstOrDefault()?.Records ?? 0;

        return (periods, records);
    }

    /// <summary>
    /// Aggregates a user's payment transactions by <c>YYYY-MM</c> monthly period and category within the requested
    /// payment date range, preserving original signed amounts and joining active goals directly linked to categories.
    /// Subcategories without a direct <c>goal_id</c> are preserved with <see cref="PaymentSummaryGoalsTransactionView.GoalId"/>
    /// set to <see langword="null"/> so the application layer can resolve their root goal on demand.
    /// </summary>
    /// <param name="userId">Validated active user identifier.</param>
    /// <param name="startDate">Inclusive first day of the starting month.</param>
    /// <param name="endDateExclusive">Exclusive first day of the month immediately following the ending month.</param>
    /// <param name="transactionStatusId">Optional exact transaction status filter; when omitted, excludes cancelled and refunded transactions.</param>
    /// <param name="transactionSituationId">Optional exact transaction situation filter.</param>
    /// <returns>List of <see cref="PaymentSummaryGoalsTransactionView"/> aggregated rows.</returns>
    public virtual async Task<List<PaymentSummaryGoalsTransactionView>> GetPaymentSummaryGoalsTransactionsAsync(
        int userId,
        DateTime startDate,
        DateTime endDateExclusive,
        EnumTransactionStatus? transactionStatusId,
        EnumTransactionSituation? transactionSituationId)
    {
        DateTime normalizedStartDate = DateTime.SpecifyKind(startDate.Date, DateTimeKind.Unspecified);
        DateTime normalizedEndDateExclusive = DateTime.SpecifyKind(endDateExclusive.Date, DateTimeKind.Unspecified);

        DynamicParameters parameters = new();
        parameters.Add("userId", userId);
        parameters.Add("startDate", normalizedStartDate);
        parameters.Add("endDateExclusive", normalizedEndDateExclusive);

        StringBuilder sql = new(@"
            SELECT
                TO_CHAR(pt.pay_date, 'YYYY-MM') AS Period,
                SUM(pt.amount) AS TransactionAmountSum,
                gc.id AS CategoryId,
                gc.name AS CategoryName,
                gc.parent_category AS ParentCategory,
                gg.id AS GoalId,
                gg.name AS GoalName,
                gg.amount AS GoalAmount,
                gg.is_percent AS IsPercent
            FROM payment.""transaction"" pt
            INNER JOIN goals.category gc
                ON pt.categorie_id = gc.id
            LEFT JOIN goals.goals gg
                ON gc.goal_id = gg.id
               AND gg.active = true
               AND gg.user_id = @userId
            WHERE pt.user_id = @userId
              AND gc.user_id = @userId
              AND pt.pay_date >= @startDate
              AND pt.pay_date < @endDateExclusive");

        if (transactionStatusId.HasValue)
        {
            sql.Append(@"
              AND pt.transaction_status_id = @transactionStatusId");
            parameters.Add("transactionStatusId", (int)transactionStatusId.Value);
        }
        else
        {
            sql.Append(@"
              AND pt.transaction_status_id NOT IN (@cancelledStatusId, @refundedStatusId)");
            parameters.Add("cancelledStatusId", (int)EnumTransactionStatus.CANCELADO);
            parameters.Add("refundedStatusId", (int)EnumTransactionStatus.ESTORNADO);
        }

        if (transactionSituationId.HasValue)
        {
            sql.Append(@"
              AND pt.transaction_situation_id = @transactionSituationId");
            parameters.Add("transactionSituationId", (int)transactionSituationId.Value);
        }

        sql.Append(@"
            GROUP BY
                TO_CHAR(pt.pay_date, 'YYYY-MM'),
                gc.id,
                gc.name,
                gc.parent_category,
                gg.id,
                gg.name,
                gg.amount,
                gg.is_percent");

        var connection = _coreReplicaNodeDatabase.Database.GetDbConnection();
        return (await connection.QueryAsync<PaymentSummaryGoalsTransactionView>(sql.ToString(), parameters)).ToList();
    }

    /// <summary>
    /// Retrieves all categories owned by the user along with their directly linked active goals (when any)
    /// so the service layer can resolve subcategory-to-goal hierarchies in memory without recursive SQL CTEs.
    /// </summary>
    /// <param name="userId">Validated active user identifier.</param>
    /// <returns>List of <see cref="AnalyticsCategoryGoalHierarchyView"/> nodes for the user.</returns>
    public virtual async Task<List<AnalyticsCategoryGoalHierarchyView>> GetUserCategoryGoalHierarchyAsync(int userId)
    {
        DynamicParameters parameters = new();
        parameters.Add("userId", userId);

        const string sql = @"
            SELECT
                gc.id AS CategoryId,
                gc.name AS CategoryName,
                gc.parent_category AS ParentCategory,
                gc.goal_id AS GoalId,
                gg.id AS ActiveGoalId,
                gg.name AS GoalName,
                gg.amount AS GoalAmount,
                gg.is_percent AS IsPercent
            FROM goals.category gc
            LEFT JOIN goals.goals gg
                ON gc.goal_id = gg.id
               AND gg.active = true
               AND gg.user_id = @userId
            WHERE gc.user_id = @userId";

        var connection = _coreReplicaNodeDatabase.Database.GetDbConnection();
        return (await connection.QueryAsync<AnalyticsCategoryGoalHierarchyView>(sql, parameters)).ToList();
    }
}
