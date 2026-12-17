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
}
