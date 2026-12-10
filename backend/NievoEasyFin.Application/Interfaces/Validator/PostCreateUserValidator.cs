using NievoEasyFin.Application.Interfaces.Enum;
using NievoEasyFin.Application.Interfaces.Request;
using NievoEasyFin.Application.Helper;
using FluentValidation;
using NievoEasyFin.Application.Extensions.Enum;

namespace NievoEasyFin.Application.Interfaces.Validator;

/// <summary>
/// Class template for abstractValidator in PostCreateUser
/// </summary>
public class PostCreateUserValidator : AbstractValidator<PostCreateUserRequest>
{
    private static PasswordValidatorHelper _passwordValidatorHelper = new PasswordValidatorHelper();
    /// <summary>
    /// Constructor for validate resquest in PostCreateUser
    /// </summary>
    public PostCreateUserValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
                .WithErrorCode(((int)EnumErrosApi.POSTCREATEUSERASYNC_AUTHSERVICE_400_NAME_EMPTY_NULL).ToString())
            .Length(2, 100)
                .WithErrorCode(((int)EnumErrosApi.POSTCREATEUSERASYNC_AUTHSERVICE_400_NAME_WITH_WRONG_LENGHT).ToString());

        RuleFor(x => x.Password)
            .NotEmpty()
                .WithErrorCode(((int)EnumErrosApi.POSTCREATEUSERASYNC_AUTHSERVICE_400_PASSWORD_EMPTY_NULL).ToString())
            .Length(6, 12)
                .WithErrorCode(((int)EnumErrosApi.POSTCREATEUSERASYNC_AUTHSERVICE_400_PASSWORD_WITH_WRONG_LENGHT).ToString())
            .Must(x => x != null && _passwordValidatorHelper.ValidatePasswordRegex(x))
                .WithErrorCode(((int)EnumErrosApi.POSTCREATEUSERASYNC_AUTHSERVICE_400_PASSWORD_WRONG_FORMAT).ToString());

        RuleFor(x => x.Email)
            .NotEmpty()
                .WithErrorCode(((int)EnumErrosApi.POSTCREATEUSERASYNC_AUTHSERVICE_400_EMAIL_EMPTY_NULL).ToString())
            .EmailAddress()
                .WithErrorCode(((int)EnumErrosApi.POSTCREATEUSERASYNC_AUTHSERVICE_400_EMAIL_INVALID).ToString());

        RuleFor(x => x.GetHost())
            .NotEmpty()
                .WithErrorCode(((int)EnumErrosApi.POSTCREATEUSERASYNC_AUTHSERVICE_400_HOST_NULL_OR_EMPTY).ToString());

        RuleFor(x => x.GetUserAgent())
            .NotEmpty()
                .WithErrorCode(((int)EnumErrosApi.POSTCREATEUSERASYNC_AUTHSERVICE_400_USER_AGENT_NULL_OR_EMPTY).ToString());

        RuleFor(x => x.AcceptTerms)
            .Must(x => x == true)
                .WithErrorCode(((int)EnumErrosApi.POSTCREATEUSERASYNC_AUTHSERVICE_400_TERMS_NOT_ACCEPTED).ToString());
    }
}
