using FluentValidation;
using NievoEasyFin.Application.Extensions.Enum;
using NievoEasyFin.Application.Interfaces.Enum;
using NievoEasyFin.Application.Interfaces.Request;

namespace NievoEasyFin.Application.Interfaces.Validator
{
    /// <summary>
    /// Validator for <see cref="PutUserBanksRequest"/> payload rules.
    /// </summary>
    public class PutUserBanksValidatorAsync : AbstractValidator<PutUserBanksRequest>
    {
        /// <summary>
        /// Initializes validation rules for updating an active user bank account nickname.
        /// </summary>
        public PutUserBanksValidatorAsync()
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.GetEmail())
                .NotEmpty()
                    .WithErrorCode(((int)EnumErrosApi.PUTUSERBANKSASYNC_CORESERVICE_400_EMPTY_EMAIL).ToString())
                    .WithMessage(EnumErrosApi.PUTUSERBANKSASYNC_CORESERVICE_400_EMPTY_EMAIL.GetDescription())
                .EmailAddress()
                    .WithErrorCode(((int)EnumErrosApi.PUTUSERBANKSASYNC_CORESERVICE_400_INVALID_EMAIL).ToString())
                    .WithMessage(EnumErrosApi.PUTUSERBANKSASYNC_CORESERVICE_400_INVALID_EMAIL.GetDescription());

            RuleFor(x => x.BankId)
                .GreaterThan(0)
                    .WithErrorCode(((int)EnumErrosApi.PUTUSERBANKSASYNC_CORESERVICE_400_INVALID_BANK_ID).ToString())
                    .WithMessage(EnumErrosApi.PUTUSERBANKSASYNC_CORESERVICE_400_INVALID_BANK_ID.GetDescription());

            RuleFor(x => x.NickName)
                .Must(x => !string.IsNullOrWhiteSpace(x))
                    .WithErrorCode(((int)EnumErrosApi.PUTUSERBANKSASYNC_CORESERVICE_400_EMPTY_NICKNAME).ToString())
                    .WithMessage(EnumErrosApi.PUTUSERBANKSASYNC_CORESERVICE_400_EMPTY_NICKNAME.GetDescription())
                .Must(x => x.Trim().Length <= 150)
                    .WithErrorCode(((int)EnumErrosApi.PUTUSERBANKSASYNC_CORESERVICE_400_INVALID_NICKNAME).ToString())
                    .WithMessage(EnumErrosApi.PUTUSERBANKSASYNC_CORESERVICE_400_INVALID_NICKNAME.GetDescription());
        }
    }
}
