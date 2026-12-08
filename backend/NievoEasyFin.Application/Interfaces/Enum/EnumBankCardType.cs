using System.ComponentModel;

namespace NievoEasyFin.Application.Interfaces.Enum
{
    /// <summary>
    /// Enum representing the supported bank card types.
    /// </summary>
    public enum EnumBankCardType
    {
        /// <summary>
        /// Compras a prazo com fechamento de fatura mensal.
        /// </summary>
        [Description("Crédito")]
        CREDITO = 1,

        /// <summary>
        /// Compras com desconto imediato no saldo da conta.
        /// </summary>
        [Description("Débito")]
        DEBITO = 2,

        /// <summary>
        /// Cartão único com as funções de crédito e débito.
        /// </summary>
        [Description("Múltiplo")]
        MULTIPLO = 3,

        /// <summary>
        /// Necessita de recarga prévia de saldo para uso.
        /// </summary>
        [Description("Pré-pago")]
        PRE_PAGO = 4,

        /// <summary>
        /// Cartões de vale-alimentação, refeição ou flexíveis.
        /// </summary>
        [Description("Benefícios")]
        BENEFICIOS = 5
    }
}
