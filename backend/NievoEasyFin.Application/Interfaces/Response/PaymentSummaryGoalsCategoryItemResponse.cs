using System.Text.Json.Serialization;
using NievoEasyFin.Application.Data.Views;

namespace NievoEasyFin.Application.Interfaces.Response;

/// <summary>
/// Response contract representing the signed monthly transaction sum for a single category
/// under an active goal within a <c>YYYY-MM</c> period bucket.
/// </summary>
public class PaymentSummaryGoalsCategoryItemResponse
{
    /// <summary>
    /// Initializes a new empty instance of <see cref="PaymentSummaryGoalsCategoryItemResponse"/>.
    /// </summary>
    public PaymentSummaryGoalsCategoryItemResponse()
    {
    }

    /// <summary>
    /// Initializes a new instance of <see cref="PaymentSummaryGoalsCategoryItemResponse"/>
    /// from an aggregated <see cref="PaymentSummaryGoalsTransactionView"/> row.
    /// </summary>
    /// <param name="view">Aggregated monthly transaction row returned from <c>CoreReplica</c>.</param>
    public PaymentSummaryGoalsCategoryItemResponse(PaymentSummaryGoalsTransactionView view)
    {
        TransactionAmountSum = view.TransactionAmountSum;
        CategoryName = view.CategoryName;
    }

    /// <summary>
    /// Initializes a new instance of <see cref="PaymentSummaryGoalsCategoryItemResponse"/> with explicit values.
    /// </summary>
    /// <param name="transactionAmountSum">Signed sum of transaction amounts for the category in the period.</param>
    /// <param name="categoryName">Display name of the category.</param>
    public PaymentSummaryGoalsCategoryItemResponse(decimal transactionAmountSum, string categoryName)
    {
        TransactionAmountSum = transactionAmountSum;
        CategoryName = categoryName;
    }

    /// <summary>
    /// Signed sum of payment transaction amounts aggregated for this category within the month.
    /// </summary>
    [JsonPropertyName("transaction_amount_sum")]
    public decimal TransactionAmountSum { get; set; }

    /// <summary>
    /// Display name of the category associated with the aggregated transactions.
    /// </summary>
    [JsonPropertyName("category_name")]
    public string CategoryName { get; set; } = string.Empty;
}
