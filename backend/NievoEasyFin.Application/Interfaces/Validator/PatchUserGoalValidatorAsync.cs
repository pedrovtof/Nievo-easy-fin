using FluentValidation;
using NievoEasyFin.Application.Extensions.Enum;
using NievoEasyFin.Application.Interfaces.Enum;
using NievoEasyFin.Application.Interfaces.Request;

namespace NievoEasyFin.Application.Interfaces.Validator
{
    /// <summary>
    /// Validator for <see cref="PatchUserGoalRequest"/> partial update payload rules.
    /// </summary>
    public class PatchUserGoalValidatorAsync : AbstractValidator<PatchUserGoalRequest>
    {
        /// <summary>
        /// Initializes validation rules for partially updating an active user goal.
        /// </summary>
        public PatchUserGoalValidatorAsync()
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.GetEmail())
                .NotEmpty()
                    .WithErrorCode(((int)EnumErrosApi.PATCHUSERGOALASYNC_CORESERVICE_400_EMPTY_EMAIL).ToString())
                    .WithMessage(EnumErrosApi.PATCHUSERGOALASYNC_CORESERVICE_400_EMPTY_EMAIL.GetDescription())
                .EmailAddress()
                    .WithErrorCode(((int)EnumErrosApi.PATCHUSERGOALASYNC_CORESERVICE_400_INVALID_EMAIL).ToString())
                    .WithMessage(EnumErrosApi.PATCHUSERGOALASYNC_CORESERVICE_400_INVALID_EMAIL.GetDescription());

            RuleFor(x => x.Id)
                .GreaterThan(0)
                    .WithErrorCode(((int)EnumErrosApi.PATCHUSERGOALASYNC_CORESERVICE_400_INVALID_ID).ToString())
                    .WithMessage(EnumErrosApi.PATCHUSERGOALASYNC_CORESERVICE_400_INVALID_ID.GetDescription());

            RuleFor(x => x)
                .Must(HasAtLeastOneUpdatableField)
                    .WithErrorCode(((int)EnumErrosApi.PATCHUSERGOALASYNC_CORESERVICE_400_NO_FIELDS_TO_UPDATE).ToString())
                    .WithMessage(EnumErrosApi.PATCHUSERGOALASYNC_CORESERVICE_400_NO_FIELDS_TO_UPDATE.GetDescription());

            When(x => x.Name != null, () =>
            {
                RuleFor(x => x.Name)
                    .Must(x => !string.IsNullOrWhiteSpace(x))
                        .WithErrorCode(((int)EnumErrosApi.PATCHUSERGOALASYNC_CORESERVICE_400_EMPTY_NAME).ToString())
                        .WithMessage(EnumErrosApi.PATCHUSERGOALASYNC_CORESERVICE_400_EMPTY_NAME.GetDescription())
                    .Must(x => x!.Trim().Length > 1 && x.Trim().Length < 100)
                        .WithErrorCode(((int)EnumErrosApi.PATCHUSERGOALASYNC_CORESERVICE_400_INVALID_NAME).ToString())
                        .WithMessage(EnumErrosApi.PATCHUSERGOALASYNC_CORESERVICE_400_INVALID_NAME.GetDescription());
            });

            When(x => x.Description != null, () =>
            {
                RuleFor(x => x.Description)
                    .Must(x => x!.Length <= 255)
                        .WithErrorCode(((int)EnumErrosApi.PATCHUSERGOALASYNC_CORESERVICE_400_INVALID_DESCRIPTION).ToString())
                        .WithMessage(EnumErrosApi.PATCHUSERGOALASYNC_CORESERVICE_400_INVALID_DESCRIPTION.GetDescription());
            });

            When(x => x.Amount.HasValue, () =>
            {
                RuleFor(x => x.Amount!.Value)
                    .GreaterThan(0)
                        .WithErrorCode(((int)EnumErrosApi.PATCHUSERGOALASYNC_CORESERVICE_400_INVALID_AMOUNT).ToString())
                        .WithMessage(EnumErrosApi.PATCHUSERGOALASYNC_CORESERVICE_400_INVALID_AMOUNT.GetDescription());
            });

            When(x => x.ExpireAt.HasValue, () =>
            {
                RuleFor(x => x.ExpireAt!.Value)
                    .Must(ValidateExpireAt)
                        .WithErrorCode(((int)EnumErrosApi.PATCHUSERGOALASYNC_CORESERVICE_400_INVALID_EXPIRE_AT).ToString())
                        .WithMessage(EnumErrosApi.PATCHUSERGOALASYNC_CORESERVICE_400_INVALID_EXPIRE_AT.GetDescription());
            });
        }

        /// <summary>
        /// Checks whether at least one updatable goal field was supplied.
        /// </summary>
        private static bool HasAtLeastOneUpdatableField(PatchUserGoalRequest request)
            => request.Name != null
               || request.Description != null
               || request.Amount.HasValue
               || request.ExpireAt.HasValue
               || request.IsPercent.HasValue;

        /// <summary>
        /// Validates that the goal expiration date is strictly in the future.
        /// </summary>
        private static bool ValidateExpireAt(DateTime expireAt)
            => expireAt != default && expireAt.Date > DateTime.Today;
    }
}
