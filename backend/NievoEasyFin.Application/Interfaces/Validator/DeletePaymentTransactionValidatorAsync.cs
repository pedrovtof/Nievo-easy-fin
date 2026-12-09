using FluentValidation;
using NievoEasyFin.Application.Extensions.Enum;
using NievoEasyFin.Application.Interfaces.Enum;
using NievoEasyFin.Application.Interfaces.Request;

namespace NievoEasyFin.Application.Interfaces.Validator
{
    /// <summary>
    /// Validator for <see cref="DeletePaymentTransactionRequest"/> query rules.
    /// </summary>
    public class DeletePaymentTransactionValidatorAsync : AbstractValidator<DeletePaymentTransactionRequest>
    {
        /// <summary>
        /// Initializes validation rules for cancelling an existing user payment transaction.
        /// </summary>
        public DeletePaymentTransactionValidatorAsync()
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.GetEmail())
                .NotEmpty()
                    .WithErrorCode(((int)EnumErrosApi.DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_400_EMPTY_EMAIL).ToString())
                    .WithMessage(EnumErrosApi.DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_400_EMPTY_EMAIL.GetDescription())
                .EmailAddress()
                    .WithErrorCode(((int)EnumErrosApi.DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_EMAIL).ToString())
                    .WithMessage(EnumErrosApi.DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_EMAIL.GetDescription());

            RuleFor(x => x.Id)
                .NotEqual(Guid.Empty)
                    .WithErrorCode(((int)EnumErrosApi.DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_ID).ToString())
                    .WithMessage(EnumErrosApi.DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_ID.GetDescription());
        }
    }
}
