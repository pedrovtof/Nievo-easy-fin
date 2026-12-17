using System.Text.Json.Serialization;

namespace NievoEasyFin.Application.Data.Views;

/// <summary>
/// Read-only projection view representing monthly transaction totals grouped by period and category
/// with optional direct active goal metadata returned from <c>CoreReplica</c>.
/// </summary>
public class PaymentSummaryGoalsTransactionView
{
    /// <summary>
    /// Initializes a new empty instance of <see cref="PaymentSummaryGoalsTransactionView"/>
    /// for Dapper materialization and JSON deserialization.
    /// </summary>
    public PaymentSummaryGoalsTransactionView()
    {
    }

    /// <summary>
    /// Initializes a new instance of <see cref="PaymentSummaryGoalsTransactionView"/> with aggregated values.
    /// </summary>
    /// <param name="period">Monthly aggregation period formatted as <c>YYYY-MM</c>.</param>
    /// <param name="transactionAmountSum">Signed sum of transaction amounts for the category within the month.</param>
    /// <param name="categoryId">Category identifier.</param>
    /// <param name="categoryName">Category display name.</param>
    /// <param name="parentCategory">Optional parent category identifier when the category is a subcategory.</param>
    /// <param name="goalId">Optional active goal identifier directly linked to the category.</param>
    /// <param name="goalName">Optional active goal display name.</param>
    /// <param name="goalAmount">Optional active goal target value.</param>
    /// <param name="isPercent">Optional flag indicating whether the active goal target is expressed as a percentage.</param>
    /// <param name="records">Optional total record count for pagination compatibility.</param>
    public PaymentSummaryGoalsTransactionView(
        string period,
        decimal transactionAmountSum,
        int categoryId,
        string categoryName,
        int? parentCategory,
        int? goalId,
        string? goalName,
        int? goalAmount,
        bool? isPercent,
        int records = 0)
    {
        Period = period;
        TransactionAmountSum = transactionAmountSum;
        CategoryId = categoryId;
        CategoryName = categoryName;
        ParentCategory = parentCategory;
        GoalId = goalId;
        GoalName = goalName;
        GoalAmount = goalAmount;
        IsPercent = isPercent;
        Records = records;
    }

    /// <summary>
    /// Monthly aggregation period formatted as <c>YYYY-MM</c>.
    /// </summary>
    [JsonPropertyName("period")]
    public string Period { get; set; } = string.Empty;

    /// <summary>
    /// Signed sum of payment transaction amounts within the period and category.
    /// </summary>
    [JsonPropertyName("transaction_amount_sum")]
    public decimal TransactionAmountSum { get; set; }

    /// <summary>
    /// Category identifier associated with the aggregated transactions.
    /// </summary>
    [JsonPropertyName("category_id")]
    public int CategoryId { get; set; }

    /// <summary>
    /// Display name of the category associated with the aggregated transactions.
    /// </summary>
    [JsonPropertyName("category_name")]
    public string CategoryName { get; set; } = string.Empty;

    /// <summary>
    /// Parent category identifier when the category belongs to a hierarchy.
    /// </summary>
    [JsonPropertyName("parent_category")]
    public int? ParentCategory { get; set; }

    /// <summary>
    /// Active goal identifier directly linked to the category, or <see langword="null"/> for subcategories or inactive goals.
    /// </summary>
    [JsonPropertyName("goal_id")]
    public int? GoalId { get; set; }

    /// <summary>
    /// Display name of the directly linked active goal.
    /// </summary>
    [JsonPropertyName("goal_name")]
    public string? GoalName { get; set; }

    /// <summary>
    /// Target amount or percentage of the directly linked active goal.
    /// </summary>
    [JsonPropertyName("goal_amount")]
    public int? GoalAmount { get; set; }

    /// <summary>
    /// Indicates whether <see cref="GoalAmount"/> represents a percentage value.
    /// </summary>
    [JsonPropertyName("is_percent")]
    public bool? IsPercent { get; set; }

    /// <summary>
    /// Total record count for pagination projections.
    /// </summary>
    [JsonIgnore]
    public int Records { get; set; }
}
