using System.Text.Json.Serialization;
using NievoEasyFin.Application.Extensions.Enum;

namespace NievoEasyFin.Application.Interfaces.Response
{
    /// <summary>
    /// Response contract for cancelling a user payment transaction.
    /// </summary>
    public class DeletePaymentTransactionResponse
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
        /// Initializes an empty instance of <see cref="DeletePaymentTransactionResponse"/>.
        /// </summary>
        public DeletePaymentTransactionResponse() { }

        /// <summary>
        /// Initializes a new instance of <see cref="DeletePaymentTransactionResponse"/> from an enum status entry.
        /// </summary>
        /// <param name="enumValue">Enum value describing the operation status.</param>
        public DeletePaymentTransactionResponse(System.Enum enumValue)
        {
            Code = Convert.ToInt32(enumValue);
            Message = enumValue.GetDescription();
        }
    }
}
