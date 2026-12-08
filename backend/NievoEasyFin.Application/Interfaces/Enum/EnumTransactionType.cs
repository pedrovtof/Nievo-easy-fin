using System.ComponentModel;

namespace NievoEasyFin.Application.Interfaces.Enum
{
    /// <summary>
    /// Enum representing the supported payment transaction types.
    /// </summary>
    public enum EnumTransactionType
    {
        /// <summary>
        /// Transferência instantânea via Pix.
        /// </summary>
        [Description("Pix")]
        PIX = 1,

        /// <summary>
        /// Pagamento realizado via cartão de crédito.
        /// </summary>
        [Description("Cartão de Crédito")]
        CARTAO_DE_CREDITO = 2,

        /// <summary>
        /// Pagamento realizado via cartão de débito.
        /// </summary>
        [Description("Cartão de Débito")]
        CARTAO_DE_DEBITO = 3,

        /// <summary>
        /// Pagamento via boleto bancário.
        /// </summary>
        [Description("Boleto")]
        BOLETO = 4,

        /// <summary>
        /// Transferência tradicional entre contas (TED/DOC).
        /// </summary>
        [Description("Transferência Bancária")]
        TRANSFERENCIA_BANCARIA = 5,

        /// <summary>
        /// Pagamento realizado em espécie.
        /// </summary>
        [Description("Dinheiro")]
        DINHEIRO = 6,

        /// <summary>
        /// Pagamento utilizando serviços como Apple Pay ou Google Pay.
        /// </summary>
        [Description("Carteira Digital")]
        CARTEIRA_DIGITAL = 7,

        /// <summary>
        /// Pagamento com vales como alimentação, refeição ou cultura.
        /// </summary>
        [Description("Vale Benefício")]
        VALE_BENEFICIO = 8,

        /// <summary>
        /// Devolução de um valor pago em uma transação anterior.
        /// </summary>
        [Description("Reembolso")]
        REEMBOLSO = 9,

        /// <summary>
        /// Estorno forçado por contestação do titular (Chargeback).
        /// </summary>
        [Description("Contestação")]
        CONTESTACAO = 10,

        /// <summary>
        /// Cobrança recorrente de um serviço.
        /// </summary>
        [Description("Assinatura")]
        ASSINATURA = 11
    }
}
