using FluentValidation;
using NievoEasyFin.Application.Interfaces.Enum;
using NievoEasyFin.Application.Interfaces.Request;


namespace NievoEasyFin.Application.Interfaces.Validator
{
    public class PostUserCardValidatorAsync : AbstractValidator<PostUserCardRequest>
    {
        public PostUserCardValidatorAsync()
        {
            RuleFor(x => x.GetEmail())
                .NotEmpty()
                    .WithErrorCode(((int)EnumErrosApi.POSTUSERCARDASYNC_CORESERVICE_400_INVALID_EMPTY_EMAIL).ToString())
                .EmailAddress()
                    .WithErrorCode(((int)EnumErrosApi.POSTUSERCARDASYNC_CORESERVICE_400_INVALID_EMAIL).ToString());

            RuleFor(x => x.BankId)
                .NotEmpty()
                    .WithErrorCode(((int)EnumErrosApi.POSTUSERCARDASYNC_CORESERVICE_400_INVALID_BANK).ToString())
                .NotNull()
                    .WithErrorCode(((int)EnumErrosApi.POSTUSERCARDASYNC_CORESERVICE_400_INVALID_BANK).ToString())
                .GreaterThan(0)
                    .WithErrorCode(((int)EnumErrosApi.POSTUSERCARDASYNC_CORESERVICE_400_INVALID_BANK).ToString());

            RuleFor(x => x.CardId)
                .NotEmpty()
                    .WithErrorCode(((int)EnumErrosApi.POSTUSERCARDASYNC_CORESERVICE_400_INVALID_CARD).ToString())
                .NotNull()
                    .WithErrorCode(((int)EnumErrosApi.POSTUSERCARDASYNC_CORESERVICE_400_INVALID_CARD).ToString())
                .GreaterThan(0)
                    .WithErrorCode(((int)EnumErrosApi.POSTUSERCARDASYNC_CORESERVICE_400_INVALID_CARD).ToString());

            RuleFor(x => x.CardUserName)
                .NotEmpty()
                    .WithErrorCode(((int)EnumErrosApi.POSTUSERCARDASYNC_CORESERVICE_400_INVALID_CARDNAME).ToString())
                .NotNull()
                    .WithErrorCode(((int)EnumErrosApi.POSTUSERCARDASYNC_CORESERVICE_400_INVALID_CARDNAME).ToString());

            RuleFor(x => x.ExpireAt)
                .NotEmpty()
                    .WithErrorCode(((int)EnumErrosApi.POSTUSERCARDASYNC_CORESERVICE_400_INVALID_EXPIREDAT).ToString())
                .NotNull()
                    .WithErrorCode(((int)EnumErrosApi.POSTUSERCARDASYNC_CORESERVICE_400_INVALID_EXPIREDAT).ToString())
                .Must(x => ValidateExpiredAt(x))
                    .WithErrorCode(((int)EnumErrosApi.POSTUSERCARDASYNC_CORESERVICE_400_INVALID_EXPIREDAT).ToString());
        }

        /// <summary>
        /// Validate the expired date
        /// </summary>
        /// <param name="x">Datetime</param>
        /// <returns>bool</returns>
        private bool ValidateExpiredAt(DateTime x)
            => x.Date > DateTime.Today;
    }
}
