using FluentValidation;
using NievoEasyFin.Application.Extensions.Enum;
using NievoEasyFin.Application.Interfaces.Enum;
using NievoEasyFin.Application.Interfaces.Request;

namespace NievoEasyFin.Application.Interfaces.Validator
{
    /// <summary>
    /// Validator for PostPaymentTransactionRequest payload rules.
    /// </summary>
    public class PostPaymentTransactionValidatorAsync : AbstractValidator<PostPaymentTransactionRequest>
    {
        /// <summary>
        /// Initializes validation rules for creating a payment transaction.
        /// </summary>
        public PostPaymentTransactionValidatorAsync()
        {
            RuleFor(x => x.GetEmail())
                .NotEmpty()
                    .WithErrorCode(((int)EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_400_EMPTY_EMAIL).ToString())
                .EmailAddress()
                    .WithErrorCode(((int)EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_EMAIL).ToString());

            RuleFor(x => x.Card)
                .GreaterThanOrEqualTo(0)
                    .WithErrorCode(((int)EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_CARD).ToString());

            RuleFor(x => x.Bank)
                .GreaterThanOrEqualTo(0)
                    .WithErrorCode(((int)EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_BANK).ToString());

            RuleFor(x => (int)x.TransactionStatus)
                .GreaterThan(0)
                    .WithErrorCode(((int)EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_TRANSACTION_STATUS).ToString());

            RuleFor(x => x.Amount)
                .GreaterThan(0.00m)
                    .WithErrorCode(((int)EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_AMOUNT).ToString());

            RuleFor(x => (int)x.TransactionType)
                .GreaterThan(0)
                    .WithErrorCode(((int)EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_TRANSACTION_TYPE).ToString());

            RuleFor(x => x.Scheduler)
                .Must(x => x == null || (int)x.Value >= (int)EnumSchedulerType.DEFAULT)
                    .WithErrorCode(((int)EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_SCHEDULER).ToString())
                    .WithMessage(EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_SCHEDULER.GetDescription());

            RuleFor(x => (int)x.TransactionSituation)
                .GreaterThanOrEqualTo(1)
                    .WithErrorCode(((int)EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_SITUATION).ToString());

            RuleFor(x => x.Description)
                .NotNull()
                    .WithErrorCode(((int)EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_DESCRIPTION).ToString())
                .NotEmpty()
                    .WithErrorCode(((int)EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_400_EMPTY_DESCRIPTION).ToString());

            RuleFor(x => x.Name)
                .NotNull()
                    .WithErrorCode(((int)EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_NAME).ToString())
                .NotEmpty()
                    .WithErrorCode(((int)EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_400_EMPTY_NAME).ToString());

            RuleFor(x => x.CategoryName)
                .NotNull()
                    .WithErrorCode(((int)EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_CATEGORY).ToString())
                .NotEmpty()
                    .WithErrorCode(((int)EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_400_EMPTY_CATEGORY).ToString());

            RuleFor(x => x.PayDate)
                .NotNull()
                    .WithErrorCode(((int)EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_400_NULL_PAYDATE).ToString())
                .GreaterThan(new DateTime(1900, 1, 1))
                    .WithErrorCode(((int)EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_PAYDATE).ToString());
        }
    }
}