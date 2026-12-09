using FluentValidation;
using NievoEasyFin.Application.Extensions.Enum;
using NievoEasyFin.Application.Interfaces.Enum;
using NievoEasyFin.Application.Interfaces.Request;

namespace NievoEasyFin.Application.Interfaces.Validator
{
    /// <summary>
    /// Validator for <see cref="DeleteUserCardRequest"/> query rules.
    /// </summary>
    public class DeleteUserCardValidatorAsync : AbstractValidator<DeleteUserCardRequest>
    {
        /// <summary>
        /// Initializes validation rules for removing an active user bank card.
        /// </summary>
        public DeleteUserCardValidatorAsync()
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.GetEmail())
                .NotEmpty()
                    .WithErrorCode(((int)EnumErrosApi.DELETEUSERCARDASYNC_CORESERVICE_400_EMPTY_EMAIL).ToString())
                    .WithMessage(EnumErrosApi.DELETEUSERCARDASYNC_CORESERVICE_400_EMPTY_EMAIL.GetDescription())
                .EmailAddress()
                    .WithErrorCode(((int)EnumErrosApi.DELETEUSERCARDASYNC_CORESERVICE_400_INVALID_EMAIL).ToString())
                    .WithMessage(EnumErrosApi.DELETEUSERCARDASYNC_CORESERVICE_400_INVALID_EMAIL.GetDescription());

            RuleFor(x => x.UserBankCardId)
                .GreaterThan(0)
                    .WithErrorCode(((int)EnumErrosApi.DELETEUSERCARDASYNC_CORESERVICE_400_INVALID_ID).ToString())
                    .WithMessage(EnumErrosApi.DELETEUSERCARDASYNC_CORESERVICE_400_INVALID_ID.GetDescription());
        }
    }
}
