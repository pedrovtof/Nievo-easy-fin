using FluentValidation;
using NievoEasyFin.Application.Extensions.Enum;
using NievoEasyFin.Application.Interfaces.Enum;
using NievoEasyFin.Application.Interfaces.Request;

namespace NievoEasyFin.Application.Interfaces.Validator
{
    /// <summary>
    /// Validator for <see cref="PutUserCardRequest"/> payload rules.
    /// </summary>
    public class PutUserCardValidatorAsync : AbstractValidator<PutUserCardRequest>
    {
        /// <summary>
        /// Initializes validation rules for updating an active user bank card.
        /// </summary>
        public PutUserCardValidatorAsync()
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.GetEmail())
                .NotEmpty()
                    .WithErrorCode(((int)EnumErrosApi.PUTUSERCARDASYNC_CORESERVICE_400_EMPTY_EMAIL).ToString())
                    .WithMessage(EnumErrosApi.PUTUSERCARDASYNC_CORESERVICE_400_EMPTY_EMAIL.GetDescription())
                .EmailAddress()
                    .WithErrorCode(((int)EnumErrosApi.PUTUSERCARDASYNC_CORESERVICE_400_INVALID_EMAIL).ToString())
                    .WithMessage(EnumErrosApi.PUTUSERCARDASYNC_CORESERVICE_400_INVALID_EMAIL.GetDescription());

            RuleFor(x => x.Id)
                .GreaterThan(0)
                    .WithErrorCode(((int)EnumErrosApi.PUTUSERCARDASYNC_CORESERVICE_400_INVALID_ID).ToString())
                    .WithMessage(EnumErrosApi.PUTUSERCARDASYNC_CORESERVICE_400_INVALID_ID.GetDescription());

            RuleFor(x => x.CardUserName)
                .Must(x => !string.IsNullOrWhiteSpace(x))
                    .WithErrorCode(((int)EnumErrosApi.PUTUSERCARDASYNC_CORESERVICE_400_EMPTY_NICKNAME).ToString())
                    .WithMessage(EnumErrosApi.PUTUSERCARDASYNC_CORESERVICE_400_EMPTY_NICKNAME.GetDescription())
                .Must(x => x.Trim().Length <= 150)
                    .WithErrorCode(((int)EnumErrosApi.PUTUSERCARDASYNC_CORESERVICE_400_INVALID_NICKNAME).ToString())
                    .WithMessage(EnumErrosApi.PUTUSERCARDASYNC_CORESERVICE_400_INVALID_NICKNAME.GetDescription());

            RuleFor(x => x.ExpireAt)
                .Must(ValidateExpireAt)
                    .WithErrorCode(((int)EnumErrosApi.PUTUSERCARDASYNC_CORESERVICE_400_INVALID_EXPIRE_AT).ToString())
                    .WithMessage(EnumErrosApi.PUTUSERCARDASYNC_CORESERVICE_400_INVALID_EXPIRE_AT.GetDescription());
        }

        /// <summary>
        /// Validates that the card expiration date is a valid date strictly in the future.
        /// </summary>
        /// <param name="expireAt">Expiration date to validate.</param>
        /// <returns>True when the date is in the future; otherwise false.</returns>
        private static bool ValidateExpireAt(DateTime expireAt)
            => expireAt != default && expireAt.Date > DateTime.Today;
    }
}
