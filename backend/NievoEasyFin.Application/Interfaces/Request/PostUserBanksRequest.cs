using System.Text.Json.Serialization;
using NievoEasyFin.Application.Interfaces.Enum;

namespace NievoEasyFin.Application.Interfaces.Request
{
    /// <summary>
    /// This class is a template for PostUserBank
    /// </summary>
    public class PostUserBanksRequest : ClaimRequestBase
    {
        /// <summary>
        /// Nickname of the bank
        /// </summary>
        [JsonPropertyName("nickname")]
        public string? NickName { get; set; }

        /// <summary>
        /// Bank identity
        /// </summary>
        [JsonPropertyName("bank_type")]
        public EnumBankType BankType { get; set; }

        /// <summary>
        /// Bank name
        /// </summary>
        [JsonPropertyName("bank_name")]
        public string BankName { get; set; }
    }
}
