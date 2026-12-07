using System.Text.Json.Serialization;

namespace NievoEasyFin.Application.Interfaces.Request
{
    /// <summary>
    /// Request DTO for partially updating an active user category.
    /// </summary>
    public class PatchUserCategoryRequest : ClaimRequestBase
    {
        /// <summary>
        /// Primary identifier of the category to update.
        /// </summary>
        [JsonPropertyName("id")]
        public int Id { get; set; }

        /// <summary>
        /// Optional updated category name.
        /// </summary>
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Optional updated category description.
        /// </summary>
        [JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Optional updated linked goal identifier (mutually exclusive with parent_category; 0 requests clearing when switching to a parent category).
        /// </summary>
        [JsonPropertyName("goal")]
        public int? Goal { get; set; }

        /// <summary>
        /// Optional updated parent category identifier (mutually exclusive with goal; 0 requests clearing when switching to a goal).
        /// </summary>
        [JsonPropertyName("parent_category")]
        public int? ParentCategory { get; set; }
    }
}
