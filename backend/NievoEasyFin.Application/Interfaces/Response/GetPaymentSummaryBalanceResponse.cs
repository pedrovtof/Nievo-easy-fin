using System.Globalization;
using System.Text.Json.Serialization;
using NievoEasyFin.Application.Data.Views;

namespace NievoEasyFin.Application.Interfaces.Response;

/// <summary>
/// Response contract representing the payment summary balance across the requested period window
/// along with per-month breakdowns ordered descending by <c>YYYY-MM</c>.
/// </summary>
public class GetPaymentSummaryBalanceResponse
{
    /// <summary>
    /// Initializes a new empty instance of <see cref="GetPaymentSummaryBalanceResponse"/>.
    /// </summary>
    public GetPaymentSummaryBalanceResponse()
    {
    }

    /// <summary>
    /// Initializes a new instance of <see cref="GetPaymentSummaryBalanceResponse"/> by aggregating
    /// the returned monthly <see cref="PaymentSummaryBalancePeriodView"/> entries on the application layer.
    /// </summary>
    /// <param name="fromDate">Requested start date.</param>
    /// <param name="toDate">Requested end date.</param>
    /// <param name="periods">Paginated monthly period aggregations ordered descending.</param>
    public GetPaymentSummaryBalanceResponse(
        DateTime fromDate,
        DateTime toDate,
        IEnumerable<PaymentSummaryBalancePeriodView> periods)
    {
        FromPeriod = fromDate.ToString("yyyy-MM", CultureInfo.InvariantCulture);
        ToPeriod = toDate.ToString("yyyy-MM", CultureInfo.InvariantCulture);

        var periodList = periods?.ToList() ?? new List<PaymentSummaryBalancePeriodView>();

        Details = periodList
            .Select(period => new Dictionary<string, PaymentSummaryBalanceDetailItemResponse>
            {
                [period.Period] = new PaymentSummaryBalanceDetailItemResponse(period)
            })
            .ToList();

        TotalIncome = periodList.Sum(period => period.Income);
        TotalOutcome = periodList.Sum(period => period.Outcome);
        Total = TotalIncome - TotalOutcome;
    }

    /// <summary>
    /// Start month-year of the requested filter range formatted as <c>YYYY-MM</c>.
    /// </summary>
    [JsonPropertyName("from_period")]
    public string FromPeriod { get; set; } = string.Empty;

    /// <summary>
    /// End month-year of the requested filter range formatted as <c>YYYY-MM</c>.
    /// </summary>
    [JsonPropertyName("to_period")]
    public string ToPeriod { get; set; } = string.Empty;

    /// <summary>
    /// Sum of monthly inflows across the returned period details.
    /// </summary>
    [JsonPropertyName("total_income")]
    public decimal TotalIncome { get; set; }

    /// <summary>
    /// Sum of monthly outflows (represented as positive amounts) across the returned period details.
    /// </summary>
    [JsonPropertyName("total_outcome")]
    public decimal TotalOutcome { get; set; }

    /// <summary>
    /// Overall net balance (<see cref="TotalIncome"/> minus <see cref="TotalOutcome"/>).
    /// </summary>
    [JsonPropertyName("total")]
    public decimal Total { get; set; }

    /// <summary>
    /// Ordered list of single-entry period dictionaries mapping <c>YYYY-MM</c> to its income, outcome, and net total.
    /// </summary>
    [JsonPropertyName("details")]
    public List<Dictionary<string, PaymentSummaryBalanceDetailItemResponse>> Details { get; set; } = new();
}
