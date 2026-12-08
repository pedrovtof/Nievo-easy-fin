using System.ComponentModel;

namespace NievoEasyFin.Application.Interfaces.Enum
{
    /// <summary>
    /// Enum representing the supported bank institution types.
    /// </summary>
    public enum EnumBankType
    {
        /// <summary>
        /// Bancos com agências físicas e varejo.
        /// </summary>
        [Description("Tradicional")]
        TRADICIONAL = 1,

        /// <summary>
        /// Bancos digitais e fintechs.
        /// </summary>
        [Description("Digital")]
        DIGITAL = 2,

        /// <summary>
        /// Instituições focadas em investimentos.
        /// </summary>
        [Description("Corretora")]
        CORRETORA = 3,

        /// <summary>
        /// Aplicativos de pagamento rápido e wallets.
        /// </summary>
        [Description("Carteira Digital")]
        CARTEIRA_DIGITAL = 4,

        /// <summary>
        /// Contas em moeda estrangeira e câmbio.
        /// </summary>
        [Description("Conta Global")]
        CONTA_GLOBAL = 5,

        /// <summary>
        /// Vales e benefícios corporativos.
        /// </summary>
        [Description("Benefícios")]
        BENEFICIOS = 6
    }
}
