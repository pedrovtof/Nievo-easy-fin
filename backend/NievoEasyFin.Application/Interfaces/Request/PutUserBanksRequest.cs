using System.Text.Json.Serialization;

namespace NievoEasyFin.Application.Interfaces.Request
{
    /// <summary>
    /// Request DTO for updating the nickname of an active user bank account.
    /// </summary>
    public class PutUserBanksRequest : ClaimRequestBase
    {
        /// <summary>
        /// Bank identifier linked to the authenticated user.
        /// </summary>
        [JsonPropertyName("bank_id")]
        public int BankId { get; set; }

        /// <summary>
        /// New nickname for the user bank account.
        /// </summary>
        [JsonPropertyName("nickname")]
        public string NickName { get; set; }
    }
}
