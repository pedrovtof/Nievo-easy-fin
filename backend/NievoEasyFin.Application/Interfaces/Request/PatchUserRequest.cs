using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace NievoEasyFin.Application.Interfaces.Request
{
    /// <summary>
    /// Request DTO for updating the authenticated user's profile and budget alert preference.
    /// </summary>
    public class PatchUserRequest : ClaimRequestBase
    {
        /// <summary>
        /// FullName
        /// </summary>
        [JsonPropertyName("full_name")]
        public string FullName { get; set; }

        /// <summary>
        /// Phone
        /// </summary>
        [JsonPropertyName("phone")]
        public long? Phone { get; set; }

        /// <summary>
        /// BudgetAlert
        /// </summary>
        [JsonPropertyName("budget_alert")]
        public bool BudgetAlert { get; set; }
    }
}