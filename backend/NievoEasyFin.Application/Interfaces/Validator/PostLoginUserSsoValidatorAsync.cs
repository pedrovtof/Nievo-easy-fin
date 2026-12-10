using NievoEasyFin.Application.Interfaces.Enum;
using NievoEasyFin.Application.Interfaces.Request;
using FluentValidation;

namespace NievoEasyFin.Application.Interfaces.Validator;

/// <summary>
/// Class template for abstractorValidator in PostLoginUserSsoRequest
/// </summary>
public class PostLoginUserSsoValidatorAsync : AbstractValidator<PostLogiPostLoginUserSsoRequest>
{
    /// <summary>
    /// Constructor to validate resquest in PostLoginUserSso
    /// </summary>
    public PostLoginUserSsoValidatorAsync()
    {
        RuleFor(x => x.Provider)
            .NotEmpty()
                .WithErrorCode(((int)EnumErrosApi.POSTLOGINUSERSSOASYNC_AUTHSERVICE_400_PROVIDER_NULL_OR_EMPTY).ToString());

        RuleFor(x => x.ProviderAccessToken)
            .NotEmpty()
                .WithErrorCode(((int)EnumErrosApi.POSTLOGINUSERSSOASYNC_AUTHSERVICE_400_PROVIDER_ACCESS_TOKEN_ID_NULL_OR_EMPTY).ToString());
    }
}
