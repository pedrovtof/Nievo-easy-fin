using FluentValidation;
using NievoEasyFin.Application.Extensions.Enum;
using NievoEasyFin.Application.Interfaces.Enum;
using NievoEasyFin.Application.Interfaces.Request;

namespace NievoEasyFin.Application.Interfaces.Validator
{
    /// <summary>
    /// Validator for <see cref="DeleteUserCategoryRequest"/> query rules.
    /// </summary>
    public class DeleteUserCategoryValidatorAsync : AbstractValidator<DeleteUserCategoryRequest>
    {
        /// <summary>
        /// Initializes validation rules for removing an active user category.
        /// </summary>
        public DeleteUserCategoryValidatorAsync()
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.GetEmail())
                .NotEmpty()
                    .WithErrorCode(((int)EnumErrosApi.DELETEUSERCATEGORYASYNC_CORESERVICE_400_EMPTY_EMAIL).ToString())
                    .WithMessage(EnumErrosApi.DELETEUSERCATEGORYASYNC_CORESERVICE_400_EMPTY_EMAIL.GetDescription())
                .EmailAddress()
                    .WithErrorCode(((int)EnumErrosApi.DELETEUSERCATEGORYASYNC_CORESERVICE_400_INVALID_EMAIL).ToString())
                    .WithMessage(EnumErrosApi.DELETEUSERCATEGORYASYNC_CORESERVICE_400_INVALID_EMAIL.GetDescription());

            RuleFor(x => x.Id)
                .GreaterThan(0)
                    .WithErrorCode(((int)EnumErrosApi.DELETEUSERCATEGORYASYNC_CORESERVICE_400_INVALID_ID).ToString())
                    .WithMessage(EnumErrosApi.DELETEUSERCATEGORYASYNC_CORESERVICE_400_INVALID_ID.GetDescription());
        }
    }
}
