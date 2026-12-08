using FluentValidation;
using NievoEasyFin.Application.Extensions.Enum;
using NievoEasyFin.Application.Interfaces.Enum;
using NievoEasyFin.Application.Interfaces.Request;

namespace NievoEasyFin.Application.Interfaces.Validator
{
    /// <summary>
    /// Validator for <see cref="PatchPaymentTransactionRequest"/> partial update payload rules.
    /// </summary>
    public class PatchPaymentTransactionValidatorAsync : AbstractValidator<PatchPaymentTransactionRequest>
    {
        /// <summary>
        /// Initializes validation rules for partially updating a user payment transaction.
        /// </summary>
        public PatchPaymentTransactionValidatorAsync()
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.GetEmail())
                .NotEmpty()
                    .WithErrorCode(((int)EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_EMPTY_EMAIL).ToString())
                    .WithMessage(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_EMPTY_EMAIL.GetDescription())
                .EmailAddress()
                    .WithErrorCode(((int)EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_EMAIL).ToString())
                    .WithMessage(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_EMAIL.GetDescription());

            RuleFor(x => x.Id)
                .NotEqual(Guid.Empty)
                    .WithErrorCode(((int)EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_ID).ToString())
                    .WithMessage(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_ID.GetDescription());

            RuleFor(x => x.Scheduler)
                .Must(x => x == null || (int)x.Value >= (int)EnumSchedulerType.DEFAULT)
                    .WithErrorCode(((int)EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_SCHEDULER).ToString())
                    .WithMessage(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_SCHEDULER.GetDescription());

            RuleFor(x => x.TransactionStatus)
                .Must(x => x == null || (int)x.Value > 0)
                    .WithErrorCode(((int)EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_TRANSACTION_STATUS).ToString())
                    .WithMessage(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_TRANSACTION_STATUS.GetDescription());

            RuleFor(x => x.TransactionSituation)
                .Must(x => x == null || (int)x.Value > 0)
                    .WithErrorCode(((int)EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_SITUATION).ToString())
                    .WithMessage(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_SITUATION.GetDescription());

            RuleFor(x => x.TransactionType)
                .Must(x => x == null || (int)x.Value > 0)
                    .WithErrorCode(((int)EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_TRANSACTION_TYPE).ToString())
                    .WithMessage(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_TRANSACTION_TYPE.GetDescription());

            RuleFor(x => x.Bank)
                .GreaterThan(0)
                    .WithErrorCode(((int)EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_BANK).ToString())
                    .WithMessage(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_BANK.GetDescription());

            RuleFor(x => x.Card)
                .GreaterThanOrEqualTo(0)
                    .WithErrorCode(((int)EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_CARD).ToString())
                    .WithMessage(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_CARD.GetDescription());

            RuleFor(x => x.Amount)
                .GreaterThanOrEqualTo(0.01m)
                    .WithErrorCode(((int)EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_AMOUNT).ToString())
                    .WithMessage(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_AMOUNT.GetDescription());

            When(x => x.Name != null, () =>
            {
                RuleFor(x => x.Name)
                    .Must(x => !string.IsNullOrWhiteSpace(x))
                        .WithErrorCode(((int)EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_EMPTY_NAME).ToString())
                        .WithMessage(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_EMPTY_NAME.GetDescription())
                    .Must(x => x!.Trim().Length <= 150)
                        .WithErrorCode(((int)EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_NAME).ToString())
                        .WithMessage(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_NAME.GetDescription());
            });

            When(x => x.Description != null, () =>
            {
                RuleFor(x => x.Description)
                    .Must(x => x!.Length <= 255)
                        .WithErrorCode(((int)EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_DESCRIPTION).ToString())
                        .WithMessage(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_DESCRIPTION.GetDescription());
            });

            When(x => x.CategoryName != null, () =>
            {
                RuleFor(x => x.CategoryName)
                    .Must(x => !string.IsNullOrWhiteSpace(x))
                        .WithErrorCode(((int)EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_EMPTY_CATEGORY).ToString())
                        .WithMessage(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_EMPTY_CATEGORY.GetDescription())
                    .Must(x => x!.Trim().Length <= 150)
                        .WithErrorCode(((int)EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_CATEGORY).ToString())
                        .WithMessage(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_CATEGORY.GetDescription());
            });

            RuleFor(x => x.PayDate)
                .Must(ValidatePayDate)
                    .WithErrorCode(((int)EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_PAYDATE).ToString())
                    .WithMessage(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_PAYDATE.GetDescription());
        }

        /// <summary>
        /// Validates that the payment date is null or a valid date after 1900-01-01.
        /// </summary>
        private static bool ValidatePayDate(DateTime? payDate)
            => payDate == null || (payDate.Value != default && payDate.Value > new DateTime(1900, 1, 1));
    }
}
