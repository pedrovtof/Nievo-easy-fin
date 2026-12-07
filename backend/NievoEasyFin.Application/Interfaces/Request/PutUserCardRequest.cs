using System.Text.Json.Serialization;

namespace NievoEasyFin.Application.Interfaces.Request
{
    /// <summary>
    /// Request DTO for updating the nickname and expiration date of an active user bank card.
    /// </summary>
    public class PutUserCardRequest : ClaimRequestBase
    {
        /// <summary>
        /// Primary identifier of the user bank card record.
        /// </summary>
        [JsonPropertyName("id")]
        public int Id { get; set; }

        /// <summary>
        /// New nickname for the user bank card.
        /// </summary>
        [JsonPropertyName("nickname")]
        public string CardUserName { get; set; }

        /// <summary>
        /// New expiration date for the user bank card.
        /// </summary>
        [JsonPropertyName("expire_at")]
        public DateTime ExpireAt { get; set; }
    }
}
