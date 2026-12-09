using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;

namespace NievoEasyFin.Application.Interfaces.Request
{
    /// <summary>
    /// Request DTO for removing an active user category by identifier.
    /// </summary>
    public class DeleteUserCategoryRequest : ClaimRequestBase
    {
        /// <summary>
        /// Identifier of the category to remove.
        /// </summary>
        [FromQuery(Name = "id")]
        [JsonPropertyName("id")]
        public int Id { get; set; }
    }
}
