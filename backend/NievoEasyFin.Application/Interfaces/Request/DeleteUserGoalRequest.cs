using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;

namespace NievoEasyFin.Application.Interfaces.Request
{
    /// <summary>
    /// Request DTO for removing an active user financial goal by identifier.
    /// </summary>
    public class DeleteUserGoalRequest : ClaimRequestBase
    {
        /// <summary>
        /// Identifier of the financial goal to remove.
        /// </summary>
        [FromQuery(Name = "id")]
        [JsonPropertyName("id")]
        public int Id { get; set; }
    }
}
