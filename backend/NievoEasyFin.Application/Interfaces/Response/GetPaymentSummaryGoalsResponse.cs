using System.Globalization;
using System.Text.Json.Serialization;

namespace NievoEasyFin.Application.Interfaces.Response;

/// <summary>
/// Response contract representing the payment summary grouped by active goals across the requested
/// <c>YYYY-MM</c> monthly period window.
/// </summary>
public class GetPaymentSummaryGoalsResponse
{
    /// <summary>
    /// Initializes a new empty instance of <see cref="GetPaymentSummaryGoalsResponse"/>.
    /// </summary>
    public GetPaymentSummaryGoalsResponse()
    {
    }

    /// <summary>
    /// Initializes a new instance of <see cref="GetPaymentSummaryGoalsResponse"/> with period bounds
    /// and paginated active goal breakdown entries.
    /// </summary>
    /// <param name="fromMonth">First day of the requested start month.</param>
    /// <param name="toMonth">First day of the requested end month.</param>
    /// <param name="details">Paginated active goal summary details.</param>
    public GetPaymentSummaryGoalsResponse(
        DateTime fromMonth,
        DateTime toMonth,
        List<PaymentSummaryGoalsDetailItemResponse> details)
    {
        FromPeriod = fromMonth.ToString("yyyy-MM", CultureInfo.InvariantCulture);
        ToPeriod = toMonth.ToString("yyyy-MM", CultureInfo.InvariantCulture);
        Details = details ?? new List<PaymentSummaryGoalsDetailItemResponse>();
    }

    /// <summary>
    /// Start month of the requested filter range formatted as <c>YYYY-MM</c>.
    /// </summary>
    [JsonPropertyName("from_period")]
    public string FromPeriod { get; set; } = string.Empty;

    /// <summary>
    /// End month of the requested filter range formatted as <c>YYYY-MM</c>.
    /// </summary>
    [JsonPropertyName("to_period")]
    public string ToPeriod { get; set; } = string.Empty;

    /// <summary>
    /// Paginated list of active goal details containing monthly category transaction totals.
    /// </summary>
    [JsonPropertyName("details")]
    public List<PaymentSummaryGoalsDetailItemResponse> Details { get; set; } = new();
}
