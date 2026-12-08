using System.ComponentModel;

namespace NievoEasyFin.Application.Interfaces.Enum
{
    /// <summary>
    /// Enum representing the supported payment scheduler recurrence types.
    /// </summary>
    public enum EnumSchedulerType
    {
        /// <summary>
        /// Sentinel value used to clear or omit the scheduler association.
        /// </summary>
        [Description("Default")]
        DEFAULT = 0,

        /// <summary>
        /// Repete todos os dias.
        /// </summary>
        [Description("Diário")]
        DIARIO = 1,

        /// <summary>
        /// Repete uma vez por semana (todo domingo).
        /// </summary>
        [Description("Semanal")]
        SEMANAL = 2,

        /// <summary>
        /// Repete a cada 15 dias (dias 1 e 15).
        /// </summary>
        [Description("Quinzenal")]
        QUINZENAL = 3,

        /// <summary>
        /// Repete uma vez por mês.
        /// </summary>
        [Description("Mensal")]
        MENSAL = 4,

        /// <summary>
        /// Repete a cada dois meses.
        /// </summary>
        [Description("Bimestral")]
        BIMESTRAL = 5,

        /// <summary>
        /// Repete a cada três meses.
        /// </summary>
        [Description("Trimestral")]
        TRIMESTRAL = 6,

        /// <summary>
        /// Repete a cada seis meses.
        /// </summary>
        [Description("Semestral")]
        SEMESTRAL = 7,

        /// <summary>
        /// Repete uma vez por ano.
        /// </summary>
        [Description("Anual")]
        ANUAL = 8
    }
}