using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;

namespace NievoEasyFin.Application.Interfaces.Request
{
    /// <summary>
    /// Request DTO for cancelling an existing user payment transaction by UUID identifier.
    /// </summary>
    public class DeletePaymentTransactionRequest : ClaimRequestBase
    {
        /// <summary>
        /// UUID identifier of the payment transaction to cancel.
        /// </summary>
        [FromQuery(Name = "id")]
        [JsonPropertyName("id")]
        public Guid Id { get; set; }
    }
}
