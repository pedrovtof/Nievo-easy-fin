using System.Text.Json.Serialization;

namespace NievoEasyFin.Application.Interfaces.Request
{
    /// <summary>
    /// Request DTO for partially updating an active user goal.
    /// </summary>
    public class PatchUserGoalRequest : ClaimRequestBase
    {
        /// <summary>
        /// Primary identifier of the goal to update.
        /// </summary>
        [JsonPropertyName("id")]
        public int Id { get; set; }

        /// <summary>
        /// Optional updated goal name.
        /// </summary>
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Optional updated goal description.
        /// </summary>
        [JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Optional updated target amount or percentage value.
        /// </summary>
        [JsonPropertyName("amount")]
        public int? Amount { get; set; }

        /// <summary>
        /// Optional updated goal expiration date.
        /// </summary>
        [JsonPropertyName("expire_at")]
        public DateTime? ExpireAt { get; set; }

        /// <summary>
        /// Optional flag indicating whether the goal amount represents a percentage.
        /// </summary>
        [JsonPropertyName("is_percent")]
        public bool? IsPercent { get; set; }
    }
}
