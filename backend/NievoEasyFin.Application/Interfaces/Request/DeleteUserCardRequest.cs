using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;

namespace NievoEasyFin.Application.Interfaces.Request
{
    /// <summary>
    /// Request DTO for removing an active user bank card by identifier.
    /// </summary>
    public class DeleteUserCardRequest : ClaimRequestBase
    {
        /// <summary>
        /// Identifier of the user bank card to remove.
        /// </summary>
        [FromQuery(Name = "user_bank_card_id")]
        [JsonPropertyName("user_bank_card_id")]
        public int UserBankCardId { get; set; }
    }
}
