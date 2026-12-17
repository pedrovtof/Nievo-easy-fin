using System.Text.Json.Serialization;
using NievoEasyFin.Application.Data.Views;

namespace NievoEasyFin.Application.Interfaces.Response;

/// <summary>
/// Response contract representing the financial breakdown for a single <c>YYYY-MM-DD</c> daily period.
/// </summary>
public class PaymentSummaryBalanceDetailItemResponse
{
    /// <summary>
    /// Initializes a new empty instance of <see cref="PaymentSummaryBalanceDetailItemResponse"/>.
    /// </summary>
    public PaymentSummaryBalanceDetailItemResponse()
    {
    }

    /// <summary>
    /// Initializes a new instance of <see cref="PaymentSummaryBalanceDetailItemResponse"/>
    /// from an aggregated <see cref="PaymentSummaryBalancePeriodView"/> projection.
    /// </summary>
    /// <param name="view">Aggregated daily period view returned from the read replica.</param>
    public PaymentSummaryBalanceDetailItemResponse(PaymentSummaryBalancePeriodView view)
    {
        Income = view.Income;
        Outcome = view.Outcome;
        Total = view.Income - view.Outcome;
    }

    /// <summary>
    /// Total positive inflow amount for the daily period.
    /// </summary>
    [JsonPropertyName("income")]
    public decimal Income { get; set; }

    /// <summary>
    /// Total positive outflow amount for the daily period.
    /// </summary>
    [JsonPropertyName("outcome")]
    public decimal Outcome { get; set; }

    /// <summary>
    /// Net balance for the daily period (<see cref="Income"/> minus <see cref="Outcome"/>).
    /// </summary>
    [JsonPropertyName("total")]
    public decimal Total { get; set; }
}
