using Microsoft.AspNetCore.Mvc;
using NievoEasyFin.Application.Interfaces.Enum;

namespace NievoEasyFin.Application.Interfaces.Request;

/// <summary>
/// Query contract for retrieving the authenticated user's payment summary grouped by active goals and monthly periods.
/// Accepts strictly <c>page</c>, <c>page_size</c>, <c>transaction_status_id</c>, <c>transaction_situation_id</c>,
/// <c>start_period</c>, and <c>end_period</c> query parameters.
/// </summary>
public class GetPaymentSummaryGoalsRequest : PaginationClaimRequestBase
{
    private readonly HashSet<string> AllowedQueryParameters = new(StringComparer.OrdinalIgnoreCase)
    {
        "page",
        "page_size",
        "transaction_status_id",
        "transaction_situation_id",
        "start_period",
        "end_period"
    };

    private List<string> UnexpectedQueryParameters = new();

    /// <summary>
    /// Optional single transaction status filter (<c>transaction_status_id</c>).
    /// When omitted, cancelled and refunded transactions are excluded by default.
    /// </summary>
    [FromQuery(Name = "transaction_status_id")]
    public EnumTransactionStatus? TransactionStatusId { get; set; }

    /// <summary>
    /// Optional single transaction cash-flow situation filter (<c>transaction_situation_id</c>).
    /// </summary>
    [FromQuery(Name = "transaction_situation_id")]
    public EnumTransactionSituation? TransactionSituationId { get; set; }

    /// <summary>
    /// Inclusive start month formatted strictly as <c>YYYY-MM</c> (<c>start_period</c>).
    /// </summary>
    [FromQuery(Name = "start_period")]
    public string? StartPeriod { get; set; }

    /// <summary>
    /// Inclusive end month formatted strictly as <c>YYYY-MM</c> (<c>end_period</c>).
    /// </summary>
    [FromQuery(Name = "end_period")]
    public string? EndPeriod { get; set; }

    /// <summary>
    /// Returns the collection of unexpected query parameter keys received on the HTTP request.
    /// </summary>
    /// <returns>Read-only list of unsupported query parameter names.</returns>
    public IReadOnlyList<string> GetUnexpectedQueryParameters()
        => UnexpectedQueryParameters;

    /// <summary>
    /// Extracts and stores any query parameter keys outside the allowed set
    /// (<c>page</c>, <c>page_size</c>, <c>transaction_status_id</c>, <c>transaction_situation_id</c>,
    /// <c>start_period</c>, <c>end_period</c>).
    /// </summary>
    /// <param name="queryKeys">Query string keys received on the incoming HTTP request.</param>
    public void SetUnexpectedQueryParameters(IEnumerable<string>? queryKeys)
    {
        UnexpectedQueryParameters = queryKeys?
            .Where(key => !string.IsNullOrWhiteSpace(key) && !AllowedQueryParameters.Contains(key))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList() ?? new List<string>();
    }
}
