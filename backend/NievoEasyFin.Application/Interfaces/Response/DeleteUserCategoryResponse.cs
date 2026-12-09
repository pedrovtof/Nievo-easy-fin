using System.Text.Json.Serialization;
using NievoEasyFin.Application.Extensions.Enum;

namespace NievoEasyFin.Application.Interfaces.Response
{
    /// <summary>
    /// Response contract for removing a user category.
    /// </summary>
    public class DeleteUserCategoryResponse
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
        /// Initializes an empty instance of <see cref="DeleteUserCategoryResponse"/>.
        /// </summary>
        public DeleteUserCategoryResponse() { }

        /// <summary>
        /// Initializes a new instance of <see cref="DeleteUserCategoryResponse"/> from an enum status entry.
        /// </summary>
        /// <param name="enumValue">Enum value describing the operation status.</param>
        public DeleteUserCategoryResponse(System.Enum enumValue)
        {
            Code = Convert.ToInt32(enumValue);
            Message = enumValue.GetDescription();
        }
    }
}
