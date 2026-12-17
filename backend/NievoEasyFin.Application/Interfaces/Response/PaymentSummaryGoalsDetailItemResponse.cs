using System.Text.Json.Serialization;

namespace NievoEasyFin.Application.Interfaces.Response;

/// <summary>
/// Response contract representing an active goal summary with dynamic <c>YYYY-MM</c> period keys
/// serialized alongside goal metadata via <see cref="JsonExtensionDataAttribute"/>.
/// </summary>
public class PaymentSummaryGoalsDetailItemResponse
{
    /// <summary>
    /// Initializes a new empty instance of <see cref="PaymentSummaryGoalsDetailItemResponse"/>.
    /// </summary>
    public PaymentSummaryGoalsDetailItemResponse()
    {
    }

    /// <summary>
    /// Initializes a new instance of <see cref="PaymentSummaryGoalsDetailItemResponse"/> with goal metadata
    /// and ordered <c>YYYY-MM</c> category breakdowns.
    /// </summary>
    /// <param name="goalName">Active goal display name.</param>
    /// <param name="isPercent">Indicates whether <paramref name="goalAmount"/> represents a percentage.</param>
    /// <param name="goalAmount">Active goal target amount or percentage.</param>
    /// <param name="periods">Dictionary mapping descending <c>YYYY-MM</c> keys to lists of <see cref="PaymentSummaryGoalsCategoryItemResponse"/>.</param>
    public PaymentSummaryGoalsDetailItemResponse(
        string goalName,
        bool isPercent,
        int goalAmount,
        Dictionary<string, object> periods)
    {
        GoalName = goalName;
        IsPercent = isPercent;
        GoalAmount = goalAmount;
        Periods = periods ?? new Dictionary<string, object>();
    }

    /// <summary>
    /// Display name of the active financial goal.
    /// </summary>
    [JsonPropertyName("goal_name")]
    public string GoalName { get; set; } = string.Empty;

    /// <summary>
    /// Indicates whether <see cref="GoalAmount"/> represents a percentage value.
    /// </summary>
    [JsonPropertyName("is_percent")]
    public bool IsPercent { get; set; }

    /// <summary>
    /// Target amount or percentage configured on the active goal.
    /// </summary>
    [JsonPropertyName("goal_amount")]
    public int GoalAmount { get; set; }

    /// <summary>
    /// Dynamic monthly period keys (<c>YYYY-MM</c>, ordered descending) mapped to lists of
    /// <see cref="PaymentSummaryGoalsCategoryItemResponse"/> serialized at the same JSON object level as goal metadata.
    /// </summary>
    [JsonExtensionData]
    public Dictionary<string, object> Periods { get; set; } = new();
}
