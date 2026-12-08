using System.ComponentModel;

namespace NievoEasyFin.Application.Interfaces.Enum
{
    /// <summary>
    /// Enum representing the supported payment transaction statuses.
    /// </summary>
    public enum EnumTransactionStatus
    {
        /// <summary>
        /// Transação concluída e debitada/creditada com sucesso.
        /// </summary>
        [Description("Efetivado")]
        EFETIVADO = 1,

        /// <summary>
        /// Transação aguardando processamento ou confirmação.
        /// </summary>
        [Description("Pendente")]
        PENDENTE = 2,

        /// <summary>
        /// Transação programada para acontecer em uma data futura.
        /// </summary>
        [Description("Agendado")]
        AGENDADO = 3,

        /// <summary>
        /// Transação que passou da data de vencimento e não foi liquidada.
        /// </summary>
        [Description("Atrasado")]
        ATRASADO = 4,

        /// <summary>
        /// Transação cancelada pelo usuário ou sistema antes da conclusão.
        /// </summary>
        [Description("Cancelado")]
        CANCELADO = 5,

        /// <summary>
        /// Transação revertida ou dinheiro devolvido após ter sido efetivada.
        /// </summary>
        [Description("Estornado")]
        ESTORNADO = 6
    }
}