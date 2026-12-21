using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using NievoEasyFin.Application.Configuration;
using NievoEasyFin.Application.Data.Entities;
using NievoEasyFin.Application.Extensions.Enum;
using NievoEasyFin.Application.Infrastructure.Auth;
using NievoEasyFin.Application.Interfaces.Enum;
using NievoEasyFin.Application.Interfaces.Request;
using NievoEasyFin.Application.Interfaces.Response;
using NievoEasyFin.Application.Models;
using NievoEasyFin.Application.Services.Base;
using NievoEasyFin.Application.Services.Base.Authenticator;
using NievoEasyFin.Application.Services.Security;
using NievoEasyFin.Tests.API.Core.Public;
using NievoEasyFin.Tests.Build.Request;
using NievoEasyFin.Tests.Mocks.Database;
using NievoEasyFin.Tests.Mocks.Fakers;
using NievoEasyFin.Tests.Mocks.Helpers;
using NievoEasyFin.Tests.Mocks.Infrastructure;
using StackExchange.Redis;
using Xunit.Abstractions;

namespace NievoEasyFin.Tests.API;

/// <summary>
/// Comprehensive contract test suite verifying that every Auth and Core service endpoint
/// returns exact <see cref="EnumErrosApi"/> numeric IDs inside <c>code</c> for single-error,
/// multi-error validation, multi-error business rule, and success responses.
/// </summary>
public class AllEndpointsEnumCodeContractTest : AccountsServiceTestBase
{
    public AllEndpointsEnumCodeContractTest(ITestOutputHelper output) : base(output) { }

    private static AuthenticatorService CreateAuthService(
        Application.Data.Context.Database.AuthOrigin origin,
        Application.Data.Context.Database.AuthReplica replica)
    {
        var dbMock = new Mock<IDatabase>();
        dbMock.Setup(d => d.StringGetAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()))
              .ReturnsAsync(RedisValue.Null);
        dbMock.Setup(d => d.StringSetAsync(It.IsAny<RedisKey>(), It.IsAny<RedisValue>(), It.IsAny<TimeSpan?>(), It.IsAny<When>(), It.IsAny<CommandFlags>()))
              .ReturnsAsync(true);

        return new AuthenticatorService(
            new CryptoPasswordService(),
            MockHelper.CreateMockedCacheService(dbMock),
            new UserModel(origin, replica),
            new UserProviderSsoModel(origin, replica),
            new JsonWebTokenService(new JsonWebTokenConfiguration()),
            new SSoProviderAuth(replica),
            new SmtpProvider(),
            new SmtpModelMock(),
            new AcceptTermsModel(origin, replica)
        );
    }

    private static AuthUserService CreateAuthUserService(
        Application.Data.Context.Database.AuthOrigin origin,
        Application.Data.Context.Database.AuthReplica replica)
    {
        var dbMock = new Mock<IDatabase>();
        dbMock.Setup(d => d.StringGetAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()))
              .ReturnsAsync(RedisValue.Null);
        dbMock.Setup(d => d.StringSetAsync(It.IsAny<RedisKey>(), It.IsAny<RedisValue>(), It.IsAny<TimeSpan?>(), It.IsAny<When>(), It.IsAny<CommandFlags>()))
              .ReturnsAsync(true);

        return new AuthUserService(
            new CryptoPasswordService(),
            new UserProviderSsoModel(origin, replica),
            new SSoProviderAuth(replica),
            new SmtpModelMock(),
            new AcceptTermsModel(origin, replica),
            new UsersAcceptedTermsModel(origin, replica),
            new UserModel(origin, replica),
            MockHelper.CreateMockedCacheService(dbMock)
        );
    }

    private static ResponseApiError AssertErrorEnvelope(IActionResult result, int expectedStatusCode, params EnumErrosApi[] expectedCodes)
    {
        var objectResult = result.Should().BeAssignableTo<ObjectResult>().Subject;
        objectResult.StatusCode.Should().Be(expectedStatusCode);
        var error = objectResult.Value.Should().BeOfType<ResponseApiError>().Subject;
        error.Error.Should().BeTrue();
        error.Errors.Should().Be(error.Messages.Count);
        error.Code.Should().HaveCount(error.Messages.Count);
        error.Code.Should().Contain(expectedCodes.Select(c => (int)c));
        error.Code.Should().NotContain((int)EnumErrosApi.API_400_VALIDATION_ERROR);
        return error;
    }

    private static ResponseApiSucess AssertSuccessEnvelope(IActionResult result, int expectedStatusCode, EnumErrosApi expectedCode)
    {
        var objectResult = result.Should().BeAssignableTo<ObjectResult>().Subject;
        objectResult.StatusCode.Should().Be(expectedStatusCode);
        var success = objectResult.Value.Should().BeOfType<ResponseApiSucess>().Subject;
        success.Success.Should().BeTrue();
        success.Code.Should().Equal((int)expectedCode);
        return success;
    }

    #region Auth Multi-Error Validation & Business Errors

    [Fact(DisplayName = "Auth PostLoginUserAsync returns multiple validation codes and multi-code 404 business error")]
    public async Task Auth_PostLoginUserAsync_ReturnsExactValidationAndBusinessCodes()
    {
        var (origin, replica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateAuthService(origin, replica);

        var invalidResult = await service.PostLoginUserAsync(new PostLoginUserRequest { Email = "", Password = "" });
        var invalidError = AssertErrorEnvelope(
            invalidResult,
            400,
            EnumErrosApi.POSTLOGINUSERASYNC_AUTHSERVICE_400_EMAIL_EMPTY_NULL,
            EnumErrosApi.POSTLOGINUSERASYNC_AUTHSERVICE_400_PASSWORD_EMPTY_NULL
        );
        invalidError.Errors.Should().Be(2);
        invalidError.Code.Should().Equal(
            (int)EnumErrosApi.POSTLOGINUSERASYNC_AUTHSERVICE_400_EMAIL_EMPTY_NULL,
            (int)EnumErrosApi.POSTLOGINUSERASYNC_AUTHSERVICE_400_PASSWORD_EMPTY_NULL
        );
        LogTestResult("Auth_PostLoginUserAsync_MultiValidation", invalidResult, passed: true);

        var notFoundResult = await service.PostLoginUserAsync(new PostLoginUserRequest
        {
            Email = "nobody@nievo.com",
            Password = "Strong@123"
        });
        var notFoundError = AssertErrorEnvelope(
            notFoundResult,
            404,
            EnumErrosApi.POSTLOGINUSERASYNC_AUTHSERVICE_404_USER_NOT_FOUND,
            EnumErrosApi.POSTLOGINUSERASYNC_AUTHSERVICE_404_USER_BLOCKED
        );
        notFoundError.Errors.Should().Be(2);
        notFoundError.Code.Should().Equal(
            (int)EnumErrosApi.POSTLOGINUSERASYNC_AUTHSERVICE_404_USER_NOT_FOUND,
            (int)EnumErrosApi.POSTLOGINUSERASYNC_AUTHSERVICE_404_USER_BLOCKED
        );
        LogTestResult("Auth_PostLoginUserAsync_NotFoundMultiCode", notFoundResult, passed: true);
    }

    [Fact(DisplayName = "Auth PostLoginUserSsoAsync returns multiple validation codes and multi-code provider error")]
    public async Task Auth_PostLoginUserSsoAsync_ReturnsExactValidationAndProviderCodes()
    {
        var (origin, replica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateAuthService(origin, replica);

        var invalidResult = await service.PostLoginUserSsoAsync(new PostLogiPostLoginUserSsoRequest
        {
            Provider = "",
            ProviderAccessToken = ""
        });
        var invalidError = AssertErrorEnvelope(
            invalidResult,
            400,
            EnumErrosApi.POSTLOGINUSERSSOASYNC_AUTHSERVICE_400_PROVIDER_NULL_OR_EMPTY,
            EnumErrosApi.POSTLOGINUSERSSOASYNC_AUTHSERVICE_400_PROVIDER_ACCESS_TOKEN_ID_NULL_OR_EMPTY
        );
        invalidError.Errors.Should().Be(2);
        LogTestResult("Auth_PostLoginUserSsoAsync_MultiValidation", invalidResult, passed: true);

        var unknownProviderResult = await service.PostLoginUserSsoAsync(new PostLogiPostLoginUserSsoRequest
        {
            Provider = "unknown-provider",
            ProviderAccessToken = "token-123"
        });
        var providerError = AssertErrorEnvelope(
            unknownProviderResult,
            400,
            EnumErrosApi.POSTLOGINUSERSSOASYNC_AUTHSERVICE_400_PROVIDER_NOT_CONFIGURED,
            EnumErrosApi.POSTLOGINUSERSSOASYNC_AUTHSERVICE_400_PROVIDER_INACTIVE
        );
        providerError.Errors.Should().Be(2);
        LogTestResult("Auth_PostLoginUserSsoAsync_UnknownProviderMultiCode", unknownProviderResult, passed: true);
    }

    [Fact(DisplayName = "Auth PostCreateUserAsync and PostCreateUserSsoAsync map AcceptTerms and all multi-error validation codes")]
    public async Task Auth_SignupValidators_ReturnExactMultiCodesIncludingAcceptTerms()
    {
        var (origin, replica) = DbContextMockFactory.CreateSharedAuthContexts();
        var userService = CreateAuthUserService(origin, replica);

        var signupRequest = new PostCreateUserRequest
        {
            Name = "A",
            Email = "bad-email",
            Password = "123",
            AcceptTerms = false
        };
        var signupResult = await userService.PostCreateUserAsync(signupRequest);
        AssertErrorEnvelope(
            signupResult,
            400,
            EnumErrosApi.POSTCREATEUSERASYNC_AUTHSERVICE_400_NAME_WITH_WRONG_LENGHT,
            EnumErrosApi.POSTCREATEUSERASYNC_AUTHSERVICE_400_PASSWORD_WITH_WRONG_LENGHT,
            EnumErrosApi.POSTCREATEUSERASYNC_AUTHSERVICE_400_PASSWORD_WRONG_FORMAT,
            EnumErrosApi.POSTCREATEUSERASYNC_AUTHSERVICE_400_EMAIL_INVALID,
            EnumErrosApi.POSTCREATEUSERASYNC_AUTHSERVICE_400_HOST_NULL_OR_EMPTY,
            EnumErrosApi.POSTCREATEUSERASYNC_AUTHSERVICE_400_USER_AGENT_NULL_OR_EMPTY,
            EnumErrosApi.POSTCREATEUSERASYNC_AUTHSERVICE_400_TERMS_NOT_ACCEPTED
        );
        LogTestResult("Auth_PostCreateUserAsync_MultiValidation", signupResult, passed: true);

        var ssoRequest = new PostCreateUserSsoRequest
        {
            Provider = "",
            ProviderAccessToken = "",
            AcceptTerms = false
        };
        var ssoResult = await userService.PostCreateUserSsoAsync(ssoRequest);
        AssertErrorEnvelope(
            ssoResult,
            400,
            EnumErrosApi.POSTCREATEUSERSSOASYNC_AUTHSERVICE_400_PROVIDER_NULL_OR_EMPTY,
            EnumErrosApi.POSTCREATEUSERSSOASYNC_AUTHSERVICE_400_PROVIDER_ACCESS_TOKEN_ID_NULL_OR_EMPTY,
            EnumErrosApi.POSTCREATEUSERSSOASYNC_AUTHSERVICE_400_HOST_NULL_OR_EMPTY,
            EnumErrosApi.POSTCREATEUSERSSOASYNC_AUTHSERVICE_400_USER_AGENT_NULL_OR_EMPTY,
            EnumErrosApi.POSTCREATEUSERSSOASYNC_AUTHSERVICE_400_TERMS_NOT_ACCEPTED
        );
        LogTestResult("Auth_PostCreateUserSsoAsync_MultiValidation", ssoResult, passed: true);
    }

    [Fact(DisplayName = "Auth PostResetPasswordAsync and PatchResetPasswordAsync distinguish empty vs invalid email codes")]
    public async Task Auth_ResetPasswordValidators_MapEmptyAndInvalidEmailCorrectly()
    {
        var (origin, replica) = DbContextMockFactory.CreateSharedAuthContexts();
        var userService = CreateAuthUserService(origin, replica);

        var postEmpty = await userService.PostResetPasswordAsync(new PostResetPasswordRequest { Email = "" });
        AssertErrorEnvelope(postEmpty, 400, EnumErrosApi.POSTRESETPASSWORDASYNC_AUTHSERVICE_400_EMAIL_NULL_OR_EMPTY);

        var postInvalid = await userService.PostResetPasswordAsync(new PostResetPasswordRequest { Email = "not-an-email" });
        AssertErrorEnvelope(postInvalid, 400, EnumErrosApi.POSTRESETPASSWORDASYNC_AUTHSERVICE_400_INVALID_EMAIL);

        var patchMulti = await userService.PatchResetPasswordAsync(new PatchResetPasswordRequest
        {
            Email = "not-an-email",
            PinToken = 0,
            Password = "123"
        });
        AssertErrorEnvelope(
            patchMulti,
            400,
            EnumErrosApi.PATCHRESETPASSWORDASYNC_AUTHSERVICE_400_INVALID_EMAIL,
            EnumErrosApi.PATCHRESETPASSWORDASYNC_AUTHSERVICE_400_INVALID_TOKEN_FORMAT,
            EnumErrosApi.PATCHRESETPASSWORDASYNC_AUTHSERVICE_400_PASSWORD_WITH_WRONG_LENGHT,
            EnumErrosApi.PATCHRESETPASSWORDASYNC_AUTHSERVICE_400_PASSWORD_WRONG_FORMAT
        );
        LogTestResult("Auth_PatchResetPasswordAsync_MultiValidation", patchMulti, passed: true);
    }

    [Fact(DisplayName = "Auth PostValidateEmailAsync and PostValidateEmailSendAsync return exact validation codes")]
    public async Task Auth_ValidateEmailEndpoints_ReturnExactValidationCodes()
    {
        var (origin, replica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateAuthService(origin, replica);

        var validateMulti = await service.PostValidateEmailAsync(new PostValidateEmailRequest
        {
            Email = "bad-email",
            PinToken = 0
        });
        AssertErrorEnvelope(
            validateMulti,
            400,
            EnumErrosApi.POSTVALIDATEEMAILASYNC_AUTHSERVICE_400_INVALID_EMAIL,
            EnumErrosApi.POSTVALIDATEEMAILASYNC_AUTHSERVICE_400_INVALID_TOKEN
        );
        LogTestResult("Auth_PostValidateEmailAsync_MultiValidation", validateMulti, passed: true);

        var sendInvalid = await service.PostValidateEmailSendAsync(new PostValidateEmailSendRequest { Email = "bad-email" });
        AssertErrorEnvelope(sendInvalid, 400, EnumErrosApi.POSTVALIDATEEMAILSENDASYNC_AUTHSERVICE_400_INVALID_EMAIL);
        LogTestResult("Auth_PostValidateEmailSendAsync_InvalidEmail", sendInvalid, passed: true);
    }

    #endregion

    #region Core Fixed Validators & Multi-Error Validation

    [Fact(DisplayName = "Core Bank and Card GET validators return exact multi-error codes including GetBankCard PageSize")]
    public async Task Core_BankAndCardValidators_ReturnExactMultiCodes()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var bankService = CreateBankService(origin, replica, authOrigin, authReplica);
        var cardService = CreateCardService(origin, replica, authOrigin, authReplica);

        var getBanksResult = await bankService.GetBanks(new GetBanksRequest { Page = 0, PageSize = 0 });
        AssertErrorEnvelope(
            getBanksResult,
            400,
            EnumErrosApi.GETBANKSASYNC_AUTHSERVICE_400_INVALID_PAGE,
            EnumErrosApi.GETBANKSASYNC_AUTHSERVICE_400_INVALID_PAGE_SIZE
        );

        var getBankCardReq = new GetBankCardRequest { Page = 0, PageSize = 0, BankId = 0, CardType = (EnumBankCardType)0, Flag = "" };
        getBankCardReq.SetEmail("bad-email");
        var getBankCardResult = await bankService.GetBankCard(getBankCardReq);
        AssertErrorEnvelope(
            getBankCardResult,
            400,
            EnumErrosApi.GETBANKCARDASYNC_CORESERVICE_400_INVALID_PAGE,
            EnumErrosApi.GETBANKCARDASYNC_CORESERVICE_400_INVALID_PAGE_SIZE,
            EnumErrosApi.GETBANKCARDASYNC_CORESERVICE_400_INVALID_EMAIL,
            EnumErrosApi.GETBANKCARDASYNC_CORESERVICE_400_INVALID_BANK_ID,
            EnumErrosApi.GETBANKCARDASYNC_CORESERVICE_400_INVALID_CARD_TYPE,
            EnumErrosApi.GETBANKCARDASYNC_CORESERVICE_400_INVALID_CARD_FLAG
        );
        LogTestResult("Core_GetBankCard_MultiValidation", getBankCardResult, passed: true);

        var postBankCardResult = await bankService.PostBankCard(new PostBankCardRequest
        {
            Name = "A",
            Flag = "",
            BankId = 0,
            CardType = (EnumBankCardType)0
        });
        AssertErrorEnvelope(
            postBankCardResult,
            400,
            EnumErrosApi.POSTBANKCARDASYNC_CORESERVICE_400_INVALID_NAME,
            EnumErrosApi.POSTBANKCARDASYNC_CORESERVICE_400_INVALID_FLAG,
            EnumErrosApi.POSTBANKCARDASYNC_CORESERVICE_400_EMPTY_BANK_ID,
            EnumErrosApi.POSTBANKCARDASYNC_CORESERVICE_400_INVALID_BANK_ID,
            EnumErrosApi.POSTBANKCARDASYNC_CORESERVICE_400_EMPTY_CARD_TYPE,
            EnumErrosApi.POSTBANKCARDASYNC_CORESERVICE_400_INVALID_CARD_TYPE
        );
        LogTestResult("Core_PostBankCard_MultiValidation", postBankCardResult, passed: true);

        var getCardTypeResult = await cardService.GetCardType(new GetCardTypeRequest { Page = 0, PageSize = 0 });
        AssertErrorEnvelope(
            getCardTypeResult,
            400,
            EnumErrosApi.GETCARDTYPEASYNC_CORESERVICE_400_INVALID_PAGE,
            EnumErrosApi.GETCARDTYPEASYNC_CORESERVICE_400_INVALID_PAGE_SIZE
        );

        var getCardFlagResult = await cardService.GetCardFlag(new GetCardFlagRequest { Page = 0, PageSize = 0 });
        AssertErrorEnvelope(
            getCardFlagResult,
            400,
            EnumErrosApi.GETCARDFLAGPEASYNC_CORESERVICE_400_INVALID_PAGE,
            EnumErrosApi.GETCARDFLAGPEASYNC_CORESERVICE_400_INVALID_PAGE_SIZE
        );
    }

    [Fact(DisplayName = "Core User validators return exact multi-error codes including chained NotEmpty/NotNull/Must fixes")]
    public async Task Core_UserValidators_ReturnExactMultiCodes()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var userService = CreateUserService(origin, replica, authOrigin, authReplica);

        var getUserCardReq = new GetUserCardRequest { Page = 0, PageSize = 0, BankId = 0, Flag = "" };
        var getUserCardResult = await userService.GetUserCard(getUserCardReq);
        AssertErrorEnvelope(
            getUserCardResult,
            400,
            EnumErrosApi.GETUSERCARDASYNC_CORESERVICE_400_INVALID_PAGE,
            EnumErrosApi.GETUSERCARDASYNC_CORESERVICE_400_INVALID_PAGE_SIZE,
            EnumErrosApi.GETUSERCARDASYNC_CORESERVICE_400_INVALID_BANK_ID,
            EnumErrosApi.GETUSERCARDASYNC_CORESERVICE_400_INVALID_FLAG
        );
        LogTestResult("Core_GetUserCard_MultiValidation", getUserCardResult, passed: true);

        var postUserCardReq = new PostUserCardRequest
        {
            BankId = 0,
            CardId = 0,
            CardUserName = "",
            ExpireAt = default
        };
        postUserCardReq.SetEmail("bad-email");
        var postUserCardResult = await userService.PostUserCard(postUserCardReq);
        AssertErrorEnvelope(
            postUserCardResult,
            400,
            EnumErrosApi.POSTUSERCARDASYNC_CORESERVICE_400_INVALID_EMAIL,
            EnumErrosApi.POSTUSERCARDASYNC_CORESERVICE_400_INVALID_BANK,
            EnumErrosApi.POSTUSERCARDASYNC_CORESERVICE_400_INVALID_CARD,
            EnumErrosApi.POSTUSERCARDASYNC_CORESERVICE_400_INVALID_CARDNAME,
            EnumErrosApi.POSTUSERCARDASYNC_CORESERVICE_400_INVALID_EXPIREDAT
        );
        LogTestResult("Core_PostUserCard_MultiValidation", postUserCardResult, passed: true);

        var postUserCategoryReq = new PostUserCategoryRequest { Name = "A", Goal = 0, ParentCategory = 0 };
        postUserCategoryReq.SetEmail("bad-email");
        var postUserCategoryResult = await userService.PostUserCategory(postUserCategoryReq);
        AssertErrorEnvelope(
            postUserCategoryResult,
            400,
            EnumErrosApi.POSTUSERCATEGORYASYNC_CORESERVICE_400_INVALID_EMAIL,
            EnumErrosApi.POSTUSERCATEGORYASYNC_CORESERVICE_400_INVALID_NAME,
            EnumErrosApi.POSTUSERCATEGORYASYNC_CORESERVICE_400_INVALID_GOAL,
            EnumErrosApi.POSTUSERCATEGORYASYNC_CORESERVICE_400_INVALID_PARENTCATEGORY
        );
        LogTestResult("Core_PostUserCategory_MultiValidation", postUserCategoryResult, passed: true);

        var postUserGoalReq = new PostUserGoalRequest { Name = "", Amount = 0, ExpireAt = default };
        postUserGoalReq.SetEmail("");
        var postUserGoalResult = await userService.PostUserGoal(postUserGoalReq);
        AssertErrorEnvelope(
            postUserGoalResult,
            400,
            EnumErrosApi.POSTUSERGOALASYNC_CORESERVICE_400_EMPTY_EMAIL,
            EnumErrosApi.POSTUSERGOALASYNC_CORESERVICE_400_EMPTY_NAME,
            EnumErrosApi.POSTUSERGOALASYNC_CORESERVICE_400_INVALID_AMOUNT,
            EnumErrosApi.POSTUSERGOALASYNC_CORESERVICE_400_INVALID_EXPIRED_AT
        );
        LogTestResult("Core_PostUserGoal_MultiValidation", postUserGoalResult, passed: true);

        var patchUserReq = new PatchUserRequest { FullName = "", Phone = 123 };
        var patchUserResult = await userService.PatchUser(patchUserReq);
        AssertErrorEnvelope(
            patchUserResult,
            400,
            EnumErrosApi.PATCHUSERASYNC_CORESERVICE_400_FULLNAME_NULL_OR_EMPTY,
            EnumErrosApi.PATCHUSERASYNC_CORESERVICE_400_PHONE_INVALID
        );
        LogTestResult("Core_PatchUser_MultiValidation", patchUserResult, passed: true);

        var deletePaymentResult = await CreatePaymentService(origin, replica, authOrigin, authReplica)
            .DeletePaymentTransaction(new DeletePaymentTransactionRequestBuilder().WithEmail("bad").WithId(Guid.Empty));
        var deleteError = AssertErrorEnvelope(
            deletePaymentResult,
            400,
            EnumErrosApi.DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_EMAIL,
            EnumErrosApi.DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_ID
        );
        deleteError.Errors.Should().Be(2);
        deleteError.Code.Should().Equal(
            (int)EnumErrosApi.DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_EMAIL,
            (int)EnumErrosApi.DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_ID
        );
        LogTestResult("Core_DeletePaymentTransaction_MultiValidation", deletePaymentResult, passed: true);
    }

    #endregion

    #region All GET & Success Endpoint Enum Codes

    [Fact(DisplayName = "All Core GET endpoints return their exact 200_SUCCESS enum code inside ResponseApiSucess.Code")]
    public async Task Core_AllGetEndpoints_ReturnExactSuccessEnumCodes()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var activeStatus = new UserStatusEntity
        {
            Id = (int)EnumUserStatus.ACTIVE,
            Name = "ACTIVE",
            Description = "Active user",
            Active = true,
            CreatedAt = DateTime.UtcNow
        };
        authOrigin.UserStatuses.Add(activeStatus);

        var user = UserEntityFaker.Create().Generate();
        user.StatusId = (int)EnumUserStatus.ACTIVE;
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();
        await DbContextMockFactory.SyncToAttachedDatabasesAsync(authOrigin);

        var bankService = CreateBankService(origin, replica, authOrigin, authReplica);
        var cardService = CreateCardService(origin, replica, authOrigin, authReplica);
        var userService = CreateUserService(origin, replica, authOrigin, authReplica);
        var paymentService = CreatePaymentService(origin, replica, authOrigin, authReplica);

        AssertSuccessEnvelope(
            await bankService.GetBanks(new GetBanksRequestBuilder()),
            200,
            EnumErrosApi.GETBANKSASYNC_CORESERVICE_200_SUCCESS
        );

        AssertSuccessEnvelope(
            await bankService.GetBankCard(new GetBankCardRequestBuilder()),
            200,
            EnumErrosApi.GETBANKCARDASYNC_CORESERVICE_200_SUCCESS
        );

        AssertSuccessEnvelope(
            await cardService.GetCardType(new GetCardTypeRequestBuilder()),
            200,
            EnumErrosApi.GETCARDTYPEASYNC_CORESERVICE_200_SUCCESS
        );

        AssertSuccessEnvelope(
            await cardService.GetCardFlag(new GetCardFlagRequestBuilder()),
            200,
            EnumErrosApi.GETCARDFLAGASYNC_CORESERVICE_200_SUCCESS
        );

        var getUserBanksReq = new GetUserBanksRequest();
        getUserBanksReq.SetEmail(user.Email!);
        AssertSuccessEnvelope(
            await userService.GetUserBanks(getUserBanksReq),
            200,
            EnumErrosApi.GETUSERBANKSASYNC_CORESERVICE_200_SUCCESS
        );

        var getUserCardReq = new GetUserCardRequestBuilder();
        getUserCardReq.SetEmail(user.Email!);
        AssertSuccessEnvelope(
            await userService.GetUserCard(getUserCardReq),
            200,
            EnumErrosApi.GETUSERCARDASYNC_CORESERVICE_200_SUCCESS
        );

        var getUserGoalReq = new GetUserGoalRequestBuilder().WithEmail(user.Email!);
        AssertSuccessEnvelope(
            await userService.GetUserGoal(getUserGoalReq),
            200,
            EnumErrosApi.GETUSERGOALASYNC_CORESERVICE_200_SUCCESS
        );

        var getUserCategoryReq = new GetUserCategoryRequestBuilder().WithEmail(user.Email!);
        AssertSuccessEnvelope(
            await userService.GetUserCategory(getUserCategoryReq),
            200,
            EnumErrosApi.GETUSERCATEGORYASYNC_CORESERVICE_200_SUCCESS
        );

        var getUserDetailsReq = new GetUserDetailsRequestBuilder().WithEmail(user.Email!);
        var userDetailsResult = await userService.GetUserDetails(getUserDetailsReq);
        AssertSuccessEnvelope(
            userDetailsResult,
            200,
            EnumErrosApi.GETUSERDETAILSASYNC_CORESERVICE_200_SUCCESS
        );

        AssertSuccessEnvelope(
            await paymentService.GetPaymentTransactionStatus(new GetPaymentTransactionStatusRequestBuilder()),
            200,
            EnumErrosApi.GETPAYMENTTRANSACTIONSTATUS_CORESERVICE_200_SUCCESS
        );

        AssertSuccessEnvelope(
            await paymentService.GetPaymentTransactionType(new GetPaymentTransactionTypeRequestBuilder()),
            200,
            EnumErrosApi.GETPAYMENTTRANSACTIONTYPE_CORESERVICE_200_SUCCESS
        );

        AssertSuccessEnvelope(
            await paymentService.GetPaymentScheduler(new GetPaymentSchedulerRequestBuilder()),
            200,
            EnumErrosApi.GETPAYMENTSCHEDULER_CORESERVICE_200_SUCCESS
        );

        AssertSuccessEnvelope(
            await paymentService.GetPaymentTransaction(new GetPaymentTransactionRequestBuilder().WithEmail(user.Email!)),
            200,
            EnumErrosApi.GETPAYMENTTRANSACTION_CORESERVICE_200_SUCCESS
        );

        var situationResult = await paymentService.GetPaymentTransactionSituation(new GetPaymentTransactionSituationRequestBuilder());
        AssertSuccessEnvelope(
            situationResult,
            200,
            EnumErrosApi.GETPAYMENTTRANSACTIONSITUATION_CORESERVICE_200_SUCCESS
        );

        LogTestResult(nameof(Core_AllGetEndpoints_ReturnExactSuccessEnumCodes), situationResult, passed: true);
    }

    [Fact(DisplayName = "Analytics HealthCheck endpoint returns exact HEALTHCHECK_ANALYTICSSERVICE_200_ALIVE enum code inside ResponseApiSucess.Code")]
    public async Task Analytics_HealthCheck_ReturnsExactSuccessEnumCode()
    {
        var controller = new NievoEasyFin.Analytics.Controllers.Admin.HealthCheckController(new AnalyticsHealthCheckService());

        var result = await controller.HealthCheckAsync();

        var success = AssertSuccessEnvelope(
            result,
            200,
            EnumErrosApi.HEALTHCHECK_ANALYTICSSERVICE_200_ALIVE
        );
        success.Data.Should().BeOfType<GetAnalyticsHealthCheckResponse>()
            .Which.Message.Should().Be("Alive");

        LogTestResult(nameof(Analytics_HealthCheck_ReturnsExactSuccessEnumCode), result, passed: true);
    }

    [Fact(DisplayName = "Analytics GetPaymentSummaryBalanceAsync returns exact multi-validation, 404, and 200 enum codes")]
    public async Task Analytics_GetPaymentSummaryBalanceAsync_ReturnsExactValidationNotFoundAndSuccessEnumCodes()
    {
        var (coreOrigin, coreReplica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var connection = (Microsoft.Data.Sqlite.SqliteConnection)coreReplica.Database.GetDbConnection();
        Analytics.Public.AnalyticsServiceTestBase.RegisterPostgresCompatibilityHelpers(connection);

        var service = new AnalyticsPaymentService(
            new AnalyticsUserModel(authReplica),
            new AnalyticsTransactionModel(coreReplica)
        );

        var multiInvalidRequest = new GetPaymentSummaryBalanceRequest
        {
            Page = 0,
            PageSize = 0,
            FromDate = null,
            ToDate = null
        };
        multiInvalidRequest.SetEmail(string.Empty);

        var multiInvalidResult = await service.GetPaymentSummaryBalanceAsync(multiInvalidRequest);
        var multiInvalidError = AssertErrorEnvelope(
            multiInvalidResult,
            400,
            EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_EMPTY_EMAIL,
            EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_INVALID_PAGE,
            EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_INVALID_PAGE_SIZE,
            EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_EMPTY_FROM_DATE,
            EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_EMPTY_TO_DATE
        );
        multiInvalidError.Errors.Should().Be(5);
        LogTestResult("Analytics_GetPaymentSummaryBalanceAsync_MultiValidation", multiInvalidResult, passed: true);

        var notFoundRequest = new GetPaymentSummaryBalanceRequestBuilder().WithEmail("missing.analytics@nievo.com");
        var notFoundResult = await service.GetPaymentSummaryBalanceAsync(notFoundRequest);
        AssertErrorEnvelope(
            notFoundResult,
            404,
            EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_404_USER_NOT_FOUND
        );
        LogTestResult("Analytics_GetPaymentSummaryBalanceAsync_NotFound", notFoundResult, passed: true);

        var activeUser = UserEntityFaker.Create().Generate();
        activeUser.StatusId = (int)EnumUserStatus.ACTIVE;
        authOrigin.Users.Add(activeUser);
        await authOrigin.SaveChangesAsync();

        var successRequest = new GetPaymentSummaryBalanceRequestBuilder().WithEmail(activeUser.Email!);
        var successResult = await service.GetPaymentSummaryBalanceAsync(successRequest);
        AssertSuccessEnvelope(
            successResult,
            200,
            EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_200_SUCCESS
        );
        LogTestResult("Analytics_GetPaymentSummaryBalanceAsync_Success", successResult, passed: true);
    }

    [Fact(DisplayName = "Analytics GetPaymentSummaryGoalsAsync returns exact multi-validation, 404, and 200 enum codes")]
    public async Task Analytics_GetPaymentSummaryGoalsAsync_ReturnsExactValidationNotFoundAndSuccessEnumCodes()
    {
        var (_, coreReplica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var connection = (Microsoft.Data.Sqlite.SqliteConnection)coreReplica.Database.GetDbConnection();
        Analytics.Public.AnalyticsServiceTestBase.RegisterPostgresCompatibilityHelpers(connection);

        var service = new AnalyticsPaymentService(
            new AnalyticsUserModel(authReplica),
            new AnalyticsTransactionModel(coreReplica)
        );

        var multiInvalidRequest = new GetPaymentSummaryGoalsRequest
        {
            Page = 0,
            PageSize = 0,
            TransactionStatusId = (EnumTransactionStatus)999,
            TransactionSituationId = (EnumTransactionSituation)999,
            StartPeriod = string.Empty,
            EndPeriod = string.Empty
        };
        multiInvalidRequest.SetEmail(string.Empty);

        var multiInvalidResult = await service.GetPaymentSummaryGoalsAsync(multiInvalidRequest);
        var multiInvalidError = AssertErrorEnvelope(
            multiInvalidResult,
            400,
            EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_EMPTY_EMAIL,
            EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_PAGE,
            EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_PAGE_SIZE,
            EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_TRANSACTION_STATUS_ID,
            EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_TRANSACTION_SITUATION_ID,
            EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_EMPTY_START_PERIOD,
            EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_EMPTY_END_PERIOD
        );
        multiInvalidError.Errors.Should().Be(7);
        LogTestResult("Analytics_GetPaymentSummaryGoalsAsync_MultiValidation", multiInvalidResult, passed: true);

        var notFoundRequest = new GetPaymentSummaryGoalsRequestBuilder().WithEmail("missing.goals@nievo.com");
        var notFoundResult = await service.GetPaymentSummaryGoalsAsync(notFoundRequest);
        AssertErrorEnvelope(
            notFoundResult,
            404,
            EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_404_USER_NOT_FOUND
        );
        LogTestResult("Analytics_GetPaymentSummaryGoalsAsync_NotFound", notFoundResult, passed: true);

        var activeUser = UserEntityFaker.Create().Generate();
        activeUser.StatusId = (int)EnumUserStatus.ACTIVE;
        authOrigin.Users.Add(activeUser);
        await authOrigin.SaveChangesAsync();

        var successRequest = new GetPaymentSummaryGoalsRequestBuilder().WithEmail(activeUser.Email!);
        var successResult = await service.GetPaymentSummaryGoalsAsync(successRequest);
        AssertSuccessEnvelope(
            successResult,
            200,
            EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_200_SUCCESS
        );
        LogTestResult("Analytics_GetPaymentSummaryGoalsAsync_Success", successResult, passed: true);
    }

    #endregion
}
