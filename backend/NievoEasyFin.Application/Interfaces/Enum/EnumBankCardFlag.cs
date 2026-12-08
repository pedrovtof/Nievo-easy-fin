using System.ComponentModel;

namespace NievoEasyFin.Application.Interfaces.Enum
{
    /// <summary>
    /// Enum representing the supported bank card flags (bandeiras).
    /// </summary>
    public enum EnumBankCardFlag
    {
        /// <summary>
        /// Bandeira internacional Visa.
        /// </summary>
        [Description("Visa")]
        VISA = 1,

        /// <summary>
        /// Bandeira internacional Mastercard.
        /// </summary>
        [Description("Mastercard")]
        MASTERCARD = 2,

        /// <summary>
        /// Bandeira internacional American Express (Amex).
        /// </summary>
        [Description("American Express")]
        AMERICAN_EXPRESS = 3,

        /// <summary>
        /// Bandeira nacional Elo.
        /// </summary>
        [Description("Elo")]
        ELO = 4,

        /// <summary>
        /// Bandeira nacional Hipercard.
        /// </summary>
        [Description("Hipercard")]
        HIPERCARD = 5,

        /// <summary>
        /// Bandeira internacional Diners Club.
        /// </summary>
        [Description("Diners Club")]
        DINERS_CLUB = 6,

        /// <summary>
        /// Bandeira internacional Discover.
        /// </summary>
        [Description("Discover")]
        DISCOVER = 7,

        /// <summary>
        /// Bandeira internacional JCB (Japan Credit Bureau).
        /// </summary>
        [Description("JCB")]
        JCB = 8,

        /// <summary>
        /// Bandeira nacional Aura.
        /// </summary>
        [Description("Aura")]
        AURA = 9,

        /// <summary>
        /// Bandeira regional Cabal.
        /// </summary>
        [Description("Cabal")]
        CABAL = 10,

        /// <summary>
        /// Bandeira internacional UnionPay.
        /// </summary>
        [Description("UnionPay")]
        UNIONPAY = 11,

        /// <summary>
        /// Bandeira nacional Sorocred.
        /// </summary>
        [Description("Sorocred")]
        SOROCRED = 12,

        /// <summary>
        /// Bandeira regional Banricompras.
        /// </summary>
        [Description("Banricompras")]
        BANRICOMPRAS = 13
    }
}
