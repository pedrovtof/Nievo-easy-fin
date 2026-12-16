using System.Text.Json.Serialization;

namespace NievoEasyFin.Application.Data.Views;

/// <summary>
/// Read-only projection view representing aggregated monthly income and outcome totals
/// returned from the Core read-replica database for payment summary balance queries.
/// </summary>
public class PaymentSummaryBalancePeriodView
{
    /// <summary>
    /// Initializes a new empty instance of <see cref="PaymentSummaryBalancePeriodView"/>
    /// for Dapper materialization and JSON deserialization.
    /// </summary>
    public PaymentSummaryBalancePeriodView()
    {
    }

    /// <summary>
    /// Initializes a new instance of <see cref="PaymentSummaryBalancePeriodView"/> with aggregated period values.
    /// </summary>
    /// <param name="period">Year-month period key formatted as <c>YYYY-MM</c>.</param>
    /// <param name="income">Aggregated positive inflow amount for the period.</param>
    /// <param name="outcome">Aggregated positive outflow amount for the period.</param>
    /// <param name="records">Total number of distinct monthly periods matching the query window.</param>
    public PaymentSummaryBalancePeriodView(string period, decimal income, decimal outcome, int records = 0)
    {
        Period = period;
        Income = income;
        Outcome = outcome;
        Records = records;
    }

    /// <summary>
    /// Year-month aggregation period formatted as <c>YYYY-MM</c>.
    /// </summary>
    [JsonPropertyName("period")]
    public string Period { get; set; } = string.Empty;

    /// <summary>
    /// Sum of absolute inflow transaction amounts (<c>ENTRADA</c>) within the period.
    /// </summary>
    [JsonPropertyName("income")]
    public decimal Income { get; set; }

    /// <summary>
    /// Sum of absolute outflow transaction amounts (<c>SAIDA</c>) within the period.
    /// </summary>
    [JsonPropertyName("outcome")]
    public decimal Outcome { get; set; }

    /// <summary>
    /// Total count of distinct monthly periods returned by <c>COUNT(*) OVER()</c> for pagination.
    /// </summary>
    [JsonIgnore]
    public int Records { get; set; }
}
