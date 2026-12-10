using NievoEasyFin.Application.Interfaces.Enum;
using NievoEasyFin.Application.Interfaces.Request;
using FluentValidation;
using NievoEasyFin.Application.Helper;

namespace NievoEasyFin.Application.Interfaces.Validator
{
    /// <summary>
    /// Validator for <see cref="PatchUserRequest"/> ensuring non-empty full name, valid 11-digit or null phone, and budget alert flag.
    /// </summary>
    public class PatchUserValidatorAsync : AbstractValidator<PatchUserRequest>
    {
        /// <summary>
        /// Initializes validation rules for <see cref="PatchUserRequest"/>.
        /// </summary>
        public PatchUserValidatorAsync()
        {
            RuleFor(x => x.BudgetAlert)
                .NotNull()
                    .WithErrorCode(((int)EnumErrosApi.PATCHUSERASYNC_CORESERVICE_400_BUDGET_NULL).ToString());

            RuleFor(x => x.FullName)
                .NotEmpty()
                    .WithErrorCode(((int)EnumErrosApi.PATCHUSERASYNC_CORESERVICE_400_FULLNAME_NULL_OR_EMPTY).ToString())
                .NotNull()
                    .WithErrorCode(((int)EnumErrosApi.PATCHUSERASYNC_CORESERVICE_400_FULLNAME_NULL_OR_EMPTY).ToString());

            RuleFor(x => x.Phone)
                .Must(x => x == null || x.ToString().Length == 11)
                    .WithErrorCode(((int)EnumErrosApi.PATCHUSERASYNC_CORESERVICE_400_PHONE_INVALID).ToString());
        }
    }
}