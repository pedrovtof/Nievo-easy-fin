using FluentValidation;
using NievoEasyFin.Application.Extensions.Enum;
using NievoEasyFin.Application.Interfaces.Enum;
using NievoEasyFin.Application.Interfaces.Request;

namespace NievoEasyFin.Application.Interfaces.Validator
{
    /// <summary>
    /// Validator for <see cref="DeleteUserBanksRequest"/> query rules.
    /// </summary>
    public class DeleteUserBanksValidatorAsync : AbstractValidator<DeleteUserBanksRequest>
    {
        /// <summary>
        /// Initializes validation rules for removing an active user bank account.
        /// </summary>
        public DeleteUserBanksValidatorAsync()
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.GetEmail())
                .NotEmpty()
                    .WithErrorCode(((int)EnumErrosApi.DELETEUSERBANKSASYNC_CORESERVICE_400_EMPTY_EMAIL).ToString())
                    .WithMessage(EnumErrosApi.DELETEUSERBANKSASYNC_CORESERVICE_400_EMPTY_EMAIL.GetDescription())
                .EmailAddress()
                    .WithErrorCode(((int)EnumErrosApi.DELETEUSERBANKSASYNC_CORESERVICE_400_INVALID_EMAIL).ToString())
                    .WithMessage(EnumErrosApi.DELETEUSERBANKSASYNC_CORESERVICE_400_INVALID_EMAIL.GetDescription());

            RuleFor(x => x.BankName)
                .Must(x => !string.IsNullOrWhiteSpace(x))
                    .WithErrorCode(((int)EnumErrosApi.DELETEUSERBANKSASYNC_CORESERVICE_400_EMPTY_BANK_NAME).ToString())
                    .WithMessage(EnumErrosApi.DELETEUSERBANKSASYNC_CORESERVICE_400_EMPTY_BANK_NAME.GetDescription())
                .Must(x => x.Trim().Length <= 150)
                    .WithErrorCode(((int)EnumErrosApi.DELETEUSERBANKSASYNC_CORESERVICE_400_INVALID_BANK_NAME).ToString())
                    .WithMessage(EnumErrosApi.DELETEUSERBANKSASYNC_CORESERVICE_400_INVALID_BANK_NAME.GetDescription());
        }
    }
}
