using Microsoft.AspNetCore.Mvc;
using NievoEasyFin.Application.Extensions.Enum;
using NievoEasyFin.Application.Infrastructure.Auth;
using NievoEasyFin.Application.Interfaces.Enum;
using NievoEasyFin.Application.Interfaces.Request;
using NievoEasyFin.Application.Interfaces.Response;
using NievoEasyFin.Application.Interfaces.Validator;
using NievoEasyFin.Application.Models;
using NievoEasyFin.Application.Services.Cache;
using NievoEasyFin.Application.Services.Security;

using NievoEasyFin.Application.Interfaces.Services;
using NievoEasyFin.Application.Data.Views;

namespace NievoEasyFin.Application.Services.Base.Authenticator;

/// <summary>
/// Implementation of the <see cref="IAuthenticatorService"/>, handling the core logic for user authentication, SSO, and password management.
/// </summary>
public class AuthenticatorService : Controller, IAuthenticatorService
{
    private readonly CryptoPasswordService _cryptoPasswordService;

    private readonly UserModel _userModel;

    private readonly AuthDbCacheService _authDbCacheService;

    private readonly UserProviderSsoModel _userProviderSsoModel;

    private readonly JsonWebTokenService _jsonWebTokenService;

    private readonly SSoProviderAuth _ssoProviderAuth;

    private readonly SmtpModel _smtpModel;

    private readonly AcceptTermsModel _acceptTermsmodel;

    public AuthenticatorService(
        CryptoPasswordService cryptoPasswordService,
        AuthDbCacheService authDbCacheService,
        UserModel userModel,
        UserProviderSsoModel userProviderSsoModel,
        JsonWebTokenService jsonWebTokenService,
        SSoProviderAuth ssoProviderAuth,
        SmtpProvider smtpProvider,
        SmtpModel smtpModel,
        AcceptTermsModel acceptTermsmodel
    )
    {
        _cryptoPasswordService = cryptoPasswordService;
        _authDbCacheService = authDbCacheService;
        _userModel = userModel;
        _userProviderSsoModel = userProviderSsoModel;
        _jsonWebTokenService = jsonWebTokenService;
        _ssoProviderAuth = ssoProviderAuth;
        _smtpModel = smtpModel;
        _acceptTermsmodel = acceptTermsmodel;
    }

    /// <summary>
    /// Processes a standard login request using email and password.
    /// </summary>
    /// <param name="request">The login request data.</param>
    /// <returns>An <see cref="IActionResult"/> with the JWT token on success, or error details on failure.</returns>
    public async Task<IActionResult> PostLoginUserAsync(PostLoginUserRequest request)
    {
        var validatorResult = await new PostLoginUserValidatorAsync().ValidateAsync(request);
        if (!validatorResult.IsValid)
            return BadRequest(new ResponseApiError(validatorResult.Errors));

        var user = await _userModel.GetUserByEmailAsync(request.Email);
        if (user == null)
            return NotFound(new ResponseApiError(new[]
            {
                EnumErrosApi.POSTLOGINUSERASYNC_AUTHSERVICE_404_USER_NOT_FOUND,
                EnumErrosApi.POSTLOGINUSERASYNC_AUTHSERVICE_404_USER_BLOCKED
            }));

        var passwordValid = await _cryptoPasswordService.HashValidateAsync(request.Password, user.Password);
        if (!passwordValid)
            return BadRequest(new ResponseApiError(EnumErrosApi.POSTLOGINUSERASYNC_AUTHSERVICE_400_WRONG_PASSWORD));

        var generateToken = await _jsonWebTokenService.GenerateTokenAsync(user.Email);

        return Ok(new ResponseApiSucess(
            new { Token = generateToken },
            EnumErrosApi.POSTLOGINUSERASYNC_AUTHSERVICE_200_SUCCESS
        ));
    }

    /// <summary>
    /// Processes an SSO login request using a third-party provider.
    /// </summary>
    /// <param name="request">The SSO login request data.</param>
    /// <returns>An <see cref="IActionResult"/> with the JWT token on success, or error details on failure.</returns>
    /// Method service to Login Sso 
    public async Task<IActionResult> PostLoginUserSsoAsync(PostLogiPostLoginUserSsoRequest request)
    {
        var validatorResult = await new PostLoginUserSsoValidatorAsync().ValidateAsync(request);
        if (!validatorResult.IsValid)
            return BadRequest(new ResponseApiError(validatorResult.Errors));

        var provider = await _ssoProviderAuth.GetProviderByNameAsync(request.Provider);
        if (provider == null)
            return BadRequest(new ResponseApiError(new[]
            {
                EnumErrosApi.POSTLOGINUSERSSOASYNC_AUTHSERVICE_400_PROVIDER_NOT_CONFIGURED,
                EnumErrosApi.POSTLOGINUSERSSOASYNC_AUTHSERVICE_400_PROVIDER_INACTIVE
            }));

        var validateProvider = await _ssoProviderAuth.ValidateProviderAsync(provider.Name, request.ProviderAccessToken);
        if (validateProvider.Error != null)
            return BadRequest(new ResponseApiError(EnumErrosApi.POSTLOGINUSERSSOASYNC_AUTHSERVICE_400_PROVIDER_NOT_200_RESPONSE));

        var userSub = await _userProviderSsoModel.GetUserProviderSsoBySubAndProviderAsync(validateProvider.Sub, provider.Id);
        if (userSub == null)
            return BadRequest(new ResponseApiError(EnumErrosApi.POSTLOGINUSERSSOASYNC_AUTHSERVICE_400_PROVIDERSSO_NOT_CONFIGURED));

        else
        {
            var user = await _userModel.GetUserByProviderSubAndIdAsync(validateProvider.Sub, provider.Id);
            if (user == null)
                return BadRequest(new ResponseApiError(new[]
                {
                    EnumErrosApi.POSTLOGINUSERSSOASYNC_AUTHSERVICE_400_USER_BLOCKED,
                    EnumErrosApi.POSTLOGINUSERSSOASYNC_AUTHSERVICE_404_USER_NOT_FOUND
                }));

            var generateToken = await _jsonWebTokenService.GenerateTokenAsync(user.Email);
            return Ok(new ResponseApiSucess(
                new { Token = generateToken },
                EnumErrosApi.POSTLOGINUSERSSOASYNC_AUTHSERVICE_200_SUCCESS
            ));
        }
    }

    /// <summary>
    /// Completes the validate email process by validating the token and updating the user status in the database.
    /// </summary>
    /// <param name="request">The request containing the email and token.</param>
    /// <returns>An <see cref="IActionResult"/> indicating the result of the process.</returns>
    public async Task<IActionResult> PostValidateEmailAsync(PostValidateEmailRequest request)
    {
        var validationResult = await new PostValidateEmailValidator().ValidateAsync(request);
        if (!validationResult.IsValid)
            return BadRequest(new ResponseApiError(validationResult.Errors));

        var user = await _userModel.GetUserByEmailWithAnyStatusAsync(request.Email);
        if (user == null)
            return NotFound(new ResponseApiError(EnumErrosApi.POSTVALIDATEEMAILASYNC_AUTHSERVICE_404_USER_NOT_FOUND));

        if (user.StatusId == (int)EnumUserStatus.ACTIVE || user.StatusId == (int)EnumUserStatus.INACTIVE)
            return BadRequest(new ResponseApiError(EnumErrosApi.POSTVALIDATEEMAILASYNC_AUTHSERVICE_404_USER_BLOCKED_OR_VALIDATED));

        var tokenEmail = await _authDbCacheService.GetTokenEmailValidateAsync(user.Email);
        if (tokenEmail == null)
            return NotFound(new ResponseApiError(EnumErrosApi.POSTVALIDATEEMAILASYNC_AUTHSERVICE_404_TOKEN_NOTFOUND_IN_CACHE));

        var validateToken = await _authDbCacheService.ValidateTokenAsync(request.PinToken, tokenEmail.PinToken);
        if (!validateToken)
            return BadRequest(new ResponseApiError(EnumErrosApi.POSTVALIDATEEMAILASYNC_AUTHSERVICE_404_WRONG_TOKEN));

        var updateStatus = await _userModel.UpdateUserStatusAsync(user.Id, (int)EnumUserStatus.ACTIVE);
        if (updateStatus)
            return Ok(new ResponseApiSucess(
                EnumErrosApi.POSTVALIDATEEMAILASYNC_AUTHSERVICE_200_USER_VALIDATED.GetDescription(),
                EnumErrosApi.POSTVALIDATEEMAILASYNC_AUTHSERVICE_200_USER_VALIDATED
            ));
        else
            return BadRequest(new ResponseApiError(EnumErrosApi.POSTVALIDATEEMAILASYNC_AUTHSERVICE_200_ERROR_VALIDATE_EMAIL));
    }

    /// <summary>
    /// Send the validate email token to the user.
    /// </summary>
    /// <param name="request">The request containing the email.</param>
    /// <returns>An <see cref="IActionResult"/> indicating the result of the process.</returns>
    public async Task<IActionResult> PostValidateEmailSendAsync(PostValidateEmailSendRequest request)
    {
        var validationResult = await new PostValidateEmailSendValidator().ValidateAsync(request);
        if (!validationResult.IsValid)
            return BadRequest(new ResponseApiError(validationResult.Errors));

        var user = await _userModel.GetUserByEmailWithAnyStatusAsync(request.Email);
        if (user == null)
            return NotFound(new ResponseApiError(EnumErrosApi.POSTVALIDATEEMAILSENDASYNC_AUTHSERVICE_404_USER_NOT_FOUND));

        if (user.StatusId == (int)EnumUserStatus.ACTIVE || user.StatusId == (int)EnumUserStatus.INACTIVE)
            return BadRequest(new ResponseApiError(EnumErrosApi.POSTVALIDATEEMAILSENDASYNC_AUTHSERVICE_404_USER_BLOCKED_OR_VALIDATED));

        var tokenEmail = await _authDbCacheService.GetTokenEmailValidateAsync(user.Email);
        if (tokenEmail != null)
            return BadRequest(new ResponseApiError(EnumErrosApi.POSTVALIDATEEMAILSENDASYNC_AUTHSERVICE_400_TOKEN_FOUND_IN_CACHE));

        var tk = await _authDbCacheService.CreateTokenSingupUser(request.Email, user.Name);

        var smtp = await _smtpModel.SingUpUserTokenMailAsync(request.Email, tk.PinToken);

        return Ok(new ResponseApiSucess(
            EnumErrosApi.POSTVALIDATEEMAILSENDASYNC_AUTHSERVICE_200_TOKEN_CREATED.GetDescription(),
            EnumErrosApi.POSTVALIDATEEMAILSENDASYNC_AUTHSERVICE_200_TOKEN_CREATED
        ));
    }

    /// <summary>
    /// Return current avaliable accept terms for singup
    /// </summary>
    /// <returns>An <see cref="IActionResult"/> indicating the result of the process.</returns>
    public async Task<IActionResult> GetAcceptTermsSingupAsync()
    {
        var acceptTermsEntity = await _acceptTermsmodel.GetAcceptTermsWithCodeAsync(_acceptTermsmodel.GetCodeSingupTerms());
        if (acceptTermsEntity == null)
            return BadRequest(new ResponseApiError(EnumErrosApi.GETACCEPTTERMSASYNC_AUTHSERVICE_400_TERMS_NOT_FOUND));

        acceptTermsEntity.Content = await _acceptTermsmodel.ReplaceAcceptTermsSingupVariables(acceptTermsEntity.Content, acceptTermsEntity.Version, acceptTermsEntity.CreatedAt);

        AcceptTermsViews viewAcceptTerms = new(acceptTermsEntity);

        return Ok(new ResponseApiSucess(viewAcceptTerms, EnumErrosApi.GETACCEPTTERMSASYNC_AUTHSERVICE_200_SUCCESS));
    }
}
