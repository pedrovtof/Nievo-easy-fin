using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NievoEasyFin.Application.Extensions.Enum;
using NievoEasyFin.Application.Interfaces.Enum;
using NievoEasyFin.Application.Interfaces.Response;
using NievoEasyFin.Tests.Build.Request;
using NievoEasyFin.Tests.Mocks.Database;
using NievoEasyFin.Tests.Mocks.Fakers;
using Xunit.Abstractions;

namespace NievoEasyFin.Tests.API.Core.Public;

/// <summary>
/// Service integration tests for <see cref="NievoEasyFin.Application.Services.Base.CoreUserService.PutUserBanks"/>.
/// </summary>
public class PutUserBanksAsyncTest : AccountsServiceTestBase
{
    public PutUserBanksAsyncTest(ITestOutputHelper output) : base(output) { }

    #region BadRequest Errors

    [Fact(DisplayName = "PutUserBanks When Email Is Empty Returns BadRequest")]
    public async Task PutUserBanks_WhenEmailIsEmpty_ReturnsBadRequest()
    {
        var request = new PutUserBanksRequestBuilder().WithEmail("");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PutUserBanks(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PUTUSERBANKSASYNC_CORESERVICE_400_EMPTY_EMAIL.GetDescription());
        response.Errors.Should().Be(1);
        response.Code.Should().Equal((int)EnumErrosApi.PUTUSERBANKSASYNC_CORESERVICE_400_EMPTY_EMAIL);
        LogTestResult(nameof(PutUserBanks_WhenEmailIsEmpty_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PutUserBanks When Email Is Invalid Returns BadRequest")]
    public async Task PutUserBanks_WhenEmailIsInvalid_ReturnsBadRequest()
    {
        var request = new PutUserBanksRequestBuilder().WithEmail("invalid-email");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PutUserBanks(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PUTUSERBANKSASYNC_CORESERVICE_400_INVALID_EMAIL.GetDescription());
        LogTestResult(nameof(PutUserBanks_WhenEmailIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PutUserBanks When BankId Is Invalid Returns BadRequest")]
    public async Task PutUserBanks_WhenBankIdIsInvalid_ReturnsBadRequest()
    {
        var request = new PutUserBanksRequestBuilder().WithBankId(0);
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PutUserBanks(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PUTUSERBANKSASYNC_CORESERVICE_400_INVALID_BANK_ID.GetDescription());
        LogTestResult(nameof(PutUserBanks_WhenBankIdIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PutUserBanks When NickName Is Empty Or Whitespace Returns BadRequest")]
    public async Task PutUserBanks_WhenNickNameIsEmpty_ReturnsBadRequest()
    {
        var request = new PutUserBanksRequestBuilder().WithNickName("   ");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PutUserBanks(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PUTUSERBANKSASYNC_CORESERVICE_400_EMPTY_NICKNAME.GetDescription());
        LogTestResult(nameof(PutUserBanks_WhenNickNameIsEmpty_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PutUserBanks When NickName Exceeds 150 Characters Returns BadRequest")]
    public async Task PutUserBanks_WhenNickNameTooLong_ReturnsBadRequest()
    {
        var request = new PutUserBanksRequestBuilder().WithNickName(new string('A', 151));
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PutUserBanks(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PUTUSERBANKSASYNC_CORESERVICE_400_INVALID_NICKNAME.GetDescription());
        LogTestResult(nameof(PutUserBanks_WhenNickNameTooLong_ReturnsBadRequest), result, passed: true);
    }

    #endregion

    #region NotFound Errors

    [Fact(DisplayName = "PutUserBanks When User Not Found Returns NotFound")]
    public async Task PutUserBanks_WhenUserNotFound_ReturnsNotFound()
    {
        var request = new PutUserBanksRequestBuilder().WithEmail("missing@nievo.com");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PutUserBanks(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PUTUSERBANKSASYNC_CORESERVICE_404_USER_NOT_FOUND.GetDescription());
        response.Errors.Should().Be(1);
        response.Code.Should().Equal((int)EnumErrosApi.PUTUSERBANKSASYNC_CORESERVICE_404_USER_NOT_FOUND);
        LogTestResult(nameof(PutUserBanks_WhenUserNotFound_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "PutUserBanks When UserBank Does Not Exist Returns NotFound")]
    public async Task PutUserBanks_WhenUserBankNotFound_ReturnsNotFound()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var request = new PutUserBanksRequestBuilder()
            .WithEmail(user.Email)
            .WithBankId(999);
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PutUserBanks(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PUTUSERBANKSASYNC_CORESERVICE_404_USER_BANK_NOT_FOUND.GetDescription());
        LogTestResult(nameof(PutUserBanks_WhenUserBankNotFound_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "PutUserBanks When UserBank Is Inactive Returns NotFound")]
    public async Task PutUserBanks_WhenUserBankIsInactive_ReturnsNotFound()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var inactiveUserBank = UserBankEntityFaker.Create().Generate();
        inactiveUserBank.UserId = user.Id;
        inactiveUserBank.BankId = 10;
        inactiveUserBank.Active = false;
        origin.UserBank.Add(inactiveUserBank);
        await origin.SaveChangesAsync();

        var request = new PutUserBanksRequestBuilder()
            .WithEmail(user.Email)
            .WithBankId(10);
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PutUserBanks(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PUTUSERBANKSASYNC_CORESERVICE_404_USER_BANK_NOT_FOUND.GetDescription());
        LogTestResult(nameof(PutUserBanks_WhenUserBankIsInactive_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "PutUserBanks When UserBank Belongs To Another User Returns NotFound")]
    public async Task PutUserBanks_WhenUserBankOwnedByAnotherUser_ReturnsNotFound()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var otherUserBank = UserBankEntityFaker.Create().Generate();
        otherUserBank.UserId = user.Id + 50;
        otherUserBank.BankId = 15;
        otherUserBank.Active = true;
        origin.UserBank.Add(otherUserBank);
        await origin.SaveChangesAsync();

        var request = new PutUserBanksRequestBuilder()
            .WithEmail(user.Email)
            .WithBankId(15);
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PutUserBanks(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PUTUSERBANKSASYNC_CORESERVICE_404_USER_BANK_NOT_FOUND.GetDescription());
        LogTestResult(nameof(PutUserBanks_WhenUserBankOwnedByAnotherUser_ReturnsNotFound), result, passed: true);
    }

    #endregion

    #region Success

    [Fact(DisplayName = "PutUserBanks With Valid Request Updates NickName Preserving Active And Returns Ok")]
    public async Task PutUserBanks_WithValidRequest_UpdatesNicknameAndReturnsOk()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var userBank = UserBankEntityFaker.Create().Generate();
        userBank.UserId = user.Id;
        userBank.BankId = 20;
        userBank.NickName = "Old Nickname";
        userBank.Active = true;
        origin.UserBank.Add(userBank);
        await origin.SaveChangesAsync();

        var request = new PutUserBanksRequestBuilder()
            .WithEmail(user.Email)
            .WithBankId(20)
            .WithNickName("  Conta Principal  ");
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PutUserBanks(request);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var apiSuccess = okResult.Value.Should().BeOfType<ResponseApiSucess>().Subject;
        apiSuccess.Code.Should().Equal((int)EnumErrosApi.PUTUSERBANKSASYNC_CORESERVICE_200_UPDATED);
        var payload = apiSuccess.Data.Should().BeOfType<PutUserBanksResponse>().Subject;
        payload.Code.Should().Be((int)EnumErrosApi.PUTUSERBANKSASYNC_CORESERVICE_200_UPDATED);
        payload.Message.Should().Be(EnumErrosApi.PUTUSERBANKSASYNC_CORESERVICE_200_UPDATED.GetDescription());

        var updatedInDb = await origin.UserBank.AsNoTracking().FirstOrDefaultAsync(x => x.Id == userBank.Id);
        updatedInDb.Should().NotBeNull();
        updatedInDb!.NickName.Should().Be("Conta Principal");
        updatedInDb.Active.Should().BeTrue();
        LogTestResult(nameof(PutUserBanks_WithValidRequest_UpdatesNicknameAndReturnsOk), result, passed: true);
    }

    #endregion
}
