using System.Text.Json.Serialization;
using NievoEasyFin.Application.Interfaces.Enum;

namespace NievoEasyFin.Application.Interfaces.Request
{
    /// <summary>
    /// Request DTO for partially updating an existing user payment transaction.
    /// </summary>
    public class PatchPaymentTransactionRequest : ClaimRequestBase
    {
        /// <summary>
        /// Primary UUID identifier of the payment transaction to update.
        /// </summary>
        [JsonPropertyName("id")]
        public Guid Id { get; set; }

        /// <summary>
        /// Optional updated transaction status identifier.
        /// </summary>
        [JsonPropertyName("transaction_status")]
        public EnumTransactionStatus? TransactionStatus { get; set; }

        /// <summary>
        /// Optional updated transaction situation identifier (Entrada or Saida).
        /// </summary>
        [JsonPropertyName("transaction_situation")]
        public EnumTransactionSituation? TransactionSituation { get; set; }

        /// <summary>
        /// Optional updated category name owned by the authenticated user.
        /// </summary>
        [JsonPropertyName("category_name")]
        public string? CategoryName { get; set; }

        /// <summary>
        /// Optional updated payment date.
        /// </summary>
        [JsonPropertyName("pay_date")]
        public DateTime? PayDate { get; set; }

        /// <summary>
        /// Optional updated positive transaction amount (sign is applied based on transaction situation).
        /// </summary>
        [JsonPropertyName("amount")]
        public decimal? Amount { get; set; }

        /// <summary>
        /// Optional updated bank identifier linked to the authenticated user.
        /// </summary>
        [JsonPropertyName("bank")]
        public int? Bank { get; set; }

        /// <summary>
        /// Optional updated user bank card identifier (0 clears the card association).
        /// </summary>
        [JsonPropertyName("card")]
        public int? Card { get; set; }

        /// <summary>
        /// Optional updated transaction type identifier.
        /// </summary>
        [JsonPropertyName("transaction_type")]
        public EnumTransactionType? TransactionType { get; set; }

        /// <summary>
        /// Optional updated scheduler type identifier (0 clears the scheduler association).
        /// </summary>
        [JsonPropertyName("scheduler")]
        public EnumSchedulerType? Scheduler { get; set; }

        /// <summary>
        /// Optional updated transaction name.
        /// </summary>
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Optional updated transaction description.
        /// </summary>
        [JsonPropertyName("description")]
        public string? Description { get; set; }
    }
}
