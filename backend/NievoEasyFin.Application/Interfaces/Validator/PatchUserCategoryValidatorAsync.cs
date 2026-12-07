using FluentValidation;
using NievoEasyFin.Application.Extensions.Enum;
using NievoEasyFin.Application.Interfaces.Enum;
using NievoEasyFin.Application.Interfaces.Request;

namespace NievoEasyFin.Application.Interfaces.Validator
{
    /// <summary>
    /// Validator for <see cref="PatchUserCategoryRequest"/> partial update payload rules.
    /// </summary>
    public class PatchUserCategoryValidatorAsync : AbstractValidator<PatchUserCategoryRequest>
    {
        /// <summary>
        /// Initializes validation rules for partially updating an active user category.
        /// </summary>
        public PatchUserCategoryValidatorAsync()
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.GetEmail())
                .NotEmpty()
                    .WithErrorCode(((int)EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_400_EMPTY_EMAIL).ToString())
                    .WithMessage(EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_400_EMPTY_EMAIL.GetDescription())
                .EmailAddress()
                    .WithErrorCode(((int)EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_400_INVALID_EMAIL).ToString())
                    .WithMessage(EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_400_INVALID_EMAIL.GetDescription());

            RuleFor(x => x.Id)
                .GreaterThan(0)
                    .WithErrorCode(((int)EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_400_INVALID_ID).ToString())
                    .WithMessage(EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_400_INVALID_ID.GetDescription());

            RuleFor(x => x)
                .Must(HasAtLeastOneUpdatableField)
                    .WithErrorCode(((int)EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_400_NO_FIELDS_TO_UPDATE).ToString())
                    .WithMessage(EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_400_NO_FIELDS_TO_UPDATE.GetDescription());

            When(x => x.Name != null, () =>
            {
                RuleFor(x => x.Name)
                    .Must(x => !string.IsNullOrWhiteSpace(x))
                        .WithErrorCode(((int)EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_400_EMPTY_NAME).ToString())
                        .WithMessage(EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_400_EMPTY_NAME.GetDescription())
                    .Must(x => x!.Trim().Length > 1 && x.Trim().Length < 100)
                        .WithErrorCode(((int)EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_400_INVALID_NAME).ToString())
                        .WithMessage(EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_400_INVALID_NAME.GetDescription());
            });

            When(x => x.Description != null, () =>
            {
                RuleFor(x => x.Description)
                    .Must(x => x!.Length <= 255)
                        .WithErrorCode(((int)EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_400_INVALID_DESCRIPTION).ToString())
                        .WithMessage(EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_400_INVALID_DESCRIPTION.GetDescription());
            });

            When(x => x.Goal.HasValue, () =>
            {
                RuleFor(x => x.Goal!.Value)
                    .GreaterThanOrEqualTo(0)
                        .WithErrorCode(((int)EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_400_INVALID_GOAL).ToString())
                        .WithMessage(EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_400_INVALID_GOAL.GetDescription());
            });

            When(x => x.ParentCategory.HasValue, () =>
            {
                RuleFor(x => x.ParentCategory!.Value)
                    .GreaterThanOrEqualTo(0)
                        .WithErrorCode(((int)EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_400_INVALID_PARENT_CATEGORY).ToString())
                        .WithMessage(EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_400_INVALID_PARENT_CATEGORY.GetDescription());
            });

            RuleFor(x => x)
                .Must(x => !(x.Goal > 0 && x.ParentCategory > 0))
                    .WithErrorCode(((int)EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_400_CATEGORY_ONLY_CAN_HAVE_ONE_GOAL_OR_PARENT).ToString())
                    .WithMessage(EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_400_CATEGORY_ONLY_CAN_HAVE_ONE_GOAL_OR_PARENT.GetDescription());
        }

        /// <summary>
        /// Checks whether at least one updatable category field was supplied.
        /// </summary>
        private static bool HasAtLeastOneUpdatableField(PatchUserCategoryRequest request)
            => request.Name != null
               || request.Description != null
               || request.Goal.HasValue
               || request.ParentCategory.HasValue;
    }
}
