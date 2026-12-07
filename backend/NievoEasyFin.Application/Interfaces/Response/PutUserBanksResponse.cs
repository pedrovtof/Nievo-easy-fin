using System.Text.Json.Serialization;
using NievoEasyFin.Application.Extensions.Enum;

namespace NievoEasyFin.Application.Interfaces.Response
{
    /// <summary>
    /// Response contract for updating a user bank account nickname.
    /// </summary>
    public class PutUserBanksResponse
    {
        /// <summary>
        /// Numeric identifier of the operation status enum entry.
        /// </summary>
        [JsonPropertyName("code")]
        public int Code { get; set; }

        /// <summary>
        /// Human-readable confirmation message.
        /// </summary>
        [JsonPropertyName("message")]
        public string Message { get; set; }

        /// <summary>
        /// Initializes an empty instance of <see cref="PutUserBanksResponse"/>.
        /// </summary>
        public PutUserBanksResponse() { }

        /// <summary>
        /// Initializes a new instance of <see cref="PutUserBanksResponse"/> from an enum status entry.
        /// </summary>
        /// <param name="enumValue">Enum value describing the operation status.</param>
        public PutUserBanksResponse(System.Enum enumValue)
        {
            Code = Convert.ToInt32(enumValue);
            Message = enumValue.GetDescription();
        }
    }
}
