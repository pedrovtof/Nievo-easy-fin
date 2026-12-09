using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;

namespace NievoEasyFin.Application.Interfaces.Request
{
    /// <summary>
    /// Request DTO for removing an active user bank account by nickname.
    /// </summary>
    public class DeleteUserBanksRequest : ClaimRequestBase
    {
        /// <summary>
        /// Nickname of the user bank account to remove.
        /// </summary>
        [FromQuery(Name = "bank_name")]
        [JsonPropertyName("bank_name")]
        public string BankName { get; set; }
    }
}
