using System.Text.Json.Serialization;
using NievoEasyFin.Application.Data.Entities;

namespace NievoEasyFin.Application.Data.Views;

/// <summary>
/// Read-only projection view representing a user's category hierarchy node and its optional directly linked active goal
/// for in-memory parent-to-goal resolution.
/// </summary>
public class AnalyticsCategoryGoalHierarchyView
{
    /// <summary>
    /// Initializes a new empty instance of <see cref="AnalyticsCategoryGoalHierarchyView"/>
    /// for Dapper materialization and JSON deserialization.
    /// </summary>
    public AnalyticsCategoryGoalHierarchyView()
    {
    }

    /// <summary>
    /// Initializes a new instance of <see cref="AnalyticsCategoryGoalHierarchyView"/> from a <see cref="CategoryEntity"/>
    /// and an optional active <see cref="GoalEntity"/>.
    /// </summary>
    /// <param name="category">Source category entity.</param>
    /// <param name="activeGoal">Optional active goal entity linked to the category.</param>
    public AnalyticsCategoryGoalHierarchyView(CategoryEntity category, GoalEntity? activeGoal = null)
    {
        CategoryId = category.Id;
        CategoryName = category.Name;
        ParentCategory = category.ParentCategory;
        GoalId = category.GoalId;

        if (activeGoal is not null && activeGoal.Active)
        {
            ActiveGoalId = activeGoal.Id;
            GoalName = activeGoal.Name;
            GoalAmount = activeGoal.Amount;
            IsPercent = activeGoal.IsPercent;
        }
    }

    /// <summary>
    /// Initializes a new instance of <see cref="AnalyticsCategoryGoalHierarchyView"/> with explicit projection fields.
    /// </summary>
    /// <param name="categoryId">Category identifier.</param>
    /// <param name="categoryName">Category display name.</param>
    /// <param name="parentCategory">Optional parent category identifier.</param>
    /// <param name="goalId">Raw goal identifier stored on the category.</param>
    /// <param name="activeGoalId">Joined active goal identifier when the goal is active.</param>
    /// <param name="goalName">Active goal display name.</param>
    /// <param name="goalAmount">Active goal target amount or percentage.</param>
    /// <param name="isPercent">Indicates whether <paramref name="goalAmount"/> is a percentage.</param>
    /// <param name="records">Optional total record count for pagination compatibility.</param>
    public AnalyticsCategoryGoalHierarchyView(
        int categoryId,
        string categoryName,
        int? parentCategory,
        int? goalId,
        int? activeGoalId,
        string? goalName,
        int? goalAmount,
        bool? isPercent,
        int records = 0)
    {
        CategoryId = categoryId;
        CategoryName = categoryName;
        ParentCategory = parentCategory;
        GoalId = goalId;
        ActiveGoalId = activeGoalId;
        GoalName = goalName;
        GoalAmount = goalAmount;
        IsPercent = isPercent;
        Records = records;
    }

    /// <summary>
    /// Category identifier.
    /// </summary>
    [JsonPropertyName("category_id")]
    public int CategoryId { get; set; }

    /// <summary>
    /// Category display name.
    /// </summary>
    [JsonPropertyName("category_name")]
    public string CategoryName { get; set; } = string.Empty;

    /// <summary>
    /// Parent category identifier, or <see langword="null"/> for root categories.
    /// </summary>
    [JsonPropertyName("parent_category")]
    public int? ParentCategory { get; set; }

    /// <summary>
    /// Raw goal identifier referenced by the category record.
    /// </summary>
    [JsonPropertyName("goal_id")]
    public int? GoalId { get; set; }

    /// <summary>
    /// Active goal identifier populated when the referenced goal exists and has <c>active = true</c>.
    /// </summary>
    [JsonPropertyName("active_goal_id")]
    public int? ActiveGoalId { get; set; }

    /// <summary>
    /// Display name of the linked active goal.
    /// </summary>
    [JsonPropertyName("goal_name")]
    public string? GoalName { get; set; }

    /// <summary>
    /// Target amount or percentage of the linked active goal.
    /// </summary>
    [JsonPropertyName("goal_amount")]
    public int? GoalAmount { get; set; }

    /// <summary>
    /// Indicates whether <see cref="GoalAmount"/> is a percentage value.
    /// </summary>
    [JsonPropertyName("is_percent")]
    public bool? IsPercent { get; set; }

    /// <summary>
    /// Total record count for pagination projections.
    /// </summary>
    [JsonIgnore]
    public int Records { get; set; }
}
