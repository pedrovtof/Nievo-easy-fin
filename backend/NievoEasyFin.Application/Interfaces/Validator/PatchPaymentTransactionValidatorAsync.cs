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

            RuleFor(x => x)
                .Must(HasAtLeastOneUpdatableField)
                    .WithErrorCode(((int)EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_NO_FIELDS_TO_UPDATE).ToString())
                    .WithMessage(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_NO_FIELDS_TO_UPDATE.GetDescription());

            When(x => x.TransactionStatus.HasValue, () =>
            {
                RuleFor(x => (int)x.TransactionStatus!.Value)
                    .GreaterThan(0)
                        .WithErrorCode(((int)EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_TRANSACTION_STATUS).ToString())
                        .WithMessage(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_TRANSACTION_STATUS.GetDescription());
            });

            When(x => x.TransactionSituation.HasValue, () =>
            {
                RuleFor(x => (int)x.TransactionSituation!.Value)
                    .GreaterThan(0)
                        .WithErrorCode(((int)EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_SITUATION).ToString())
                        .WithMessage(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_SITUATION.GetDescription());
            });

            When(x => x.TransactionType.HasValue, () =>
            {
                RuleFor(x => (int)x.TransactionType!.Value)
                    .GreaterThan(0)
                        .WithErrorCode(((int)EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_TRANSACTION_TYPE).ToString())
                        .WithMessage(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_TRANSACTION_TYPE.GetDescription());
            });

            When(x => x.Bank.HasValue, () =>
            {
                RuleFor(x => x.Bank!.Value)
                    .GreaterThan(0)
                        .WithErrorCode(((int)EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_BANK).ToString())
                        .WithMessage(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_BANK.GetDescription());
            });

            When(x => x.Card.HasValue, () =>
            {
                RuleFor(x => x.Card!.Value)
                    .GreaterThanOrEqualTo(0)
                        .WithErrorCode(((int)EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_CARD).ToString())
                        .WithMessage(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_CARD.GetDescription());
            });

            When(x => x.Scheduler.HasValue, () =>
            {
                RuleFor(x => (int)x.Scheduler!.Value)
                    .GreaterThanOrEqualTo(0)
                        .WithErrorCode(((int)EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_SCHEDULER).ToString())
                        .WithMessage(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_SCHEDULER.GetDescription());
            });

            When(x => x.Amount.HasValue, () =>
            {
                RuleFor(x => x.Amount!.Value)
                    .GreaterThanOrEqualTo(0.01m)
                        .WithErrorCode(((int)EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_AMOUNT).ToString())
                        .WithMessage(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_AMOUNT.GetDescription());
            });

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

            When(x => x.PayDate.HasValue, () =>
            {
                RuleFor(x => x.PayDate!.Value)
                    .Must(ValidatePayDate)
                        .WithErrorCode(((int)EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_PAYDATE).ToString())
                        .WithMessage(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_PAYDATE.GetDescription());
            });
        }

        /// <summary>
        /// Checks whether at least one updatable payment transaction field was supplied.
        /// </summary>
        private static bool HasAtLeastOneUpdatableField(PatchPaymentTransactionRequest request)
            => request.TransactionStatus.HasValue
               || request.TransactionSituation.HasValue
               || request.CategoryName != null
               || request.PayDate.HasValue
               || request.Amount.HasValue
               || request.Bank.HasValue
               || request.Card.HasValue
               || request.TransactionType.HasValue
               || request.Scheduler.HasValue
               || request.Name != null
               || request.Description != null;

        /// <summary>
        /// Validates that the payment date is a valid date after 1900-01-01.
        /// </summary>
        private static bool ValidatePayDate(DateTime payDate)
            => payDate != default && payDate > new DateTime(1900, 1, 1);
    }
}
