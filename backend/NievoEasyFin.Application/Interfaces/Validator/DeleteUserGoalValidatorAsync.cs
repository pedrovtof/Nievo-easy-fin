using FluentValidation;
using NievoEasyFin.Application.Extensions.Enum;
using NievoEasyFin.Application.Interfaces.Enum;
using NievoEasyFin.Application.Interfaces.Request;

namespace NievoEasyFin.Application.Interfaces.Validator
{
    /// <summary>
    /// Validator for <see cref="DeleteUserGoalRequest"/> query rules.
    /// </summary>
    public class DeleteUserGoalValidatorAsync : AbstractValidator<DeleteUserGoalRequest>
    {
        /// <summary>
        /// Initializes validation rules for removing an active user financial goal.
        /// </summary>
        public DeleteUserGoalValidatorAsync()
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.GetEmail())
                .NotEmpty()
                    .WithErrorCode(((int)EnumErrosApi.DELETEUSERGOALASYNC_CORESERVICE_400_EMPTY_EMAIL).ToString())
                    .WithMessage(EnumErrosApi.DELETEUSERGOALASYNC_CORESERVICE_400_EMPTY_EMAIL.GetDescription())
                .EmailAddress()
                    .WithErrorCode(((int)EnumErrosApi.DELETEUSERGOALASYNC_CORESERVICE_400_INVALID_EMAIL).ToString())
                    .WithMessage(EnumErrosApi.DELETEUSERGOALASYNC_CORESERVICE_400_INVALID_EMAIL.GetDescription());

            RuleFor(x => x.Id)
                .GreaterThan(0)
                    .WithErrorCode(((int)EnumErrosApi.DELETEUSERGOALASYNC_CORESERVICE_400_INVALID_ID).ToString())
                    .WithMessage(EnumErrosApi.DELETEUSERGOALASYNC_CORESERVICE_400_INVALID_ID.GetDescription());
        }
    }
}
