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
/// Service integration tests for <see cref="NievoEasyFin.Application.Services.Base.CoreUserService.PutUserCard"/>.
/// </summary>
public class PutUserCardAsyncTest : AccountsServiceTestBase
{
    public PutUserCardAsyncTest(ITestOutputHelper output) : base(output) { }

    #region BadRequest Errors

    [Fact(DisplayName = "PutUserCard When Email Is Empty Returns BadRequest")]
    public async Task PutUserCard_WhenEmailIsEmpty_ReturnsBadRequest()
    {
        var request = new PutUserCardRequestBuilder().WithEmail("");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PutUserCard(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PUTUSERCARDASYNC_CORESERVICE_400_EMPTY_EMAIL.GetDescription());
        response.Errors.Should().Be(1);
        response.Code.Should().Equal((int)EnumErrosApi.PUTUSERCARDASYNC_CORESERVICE_400_EMPTY_EMAIL);
        LogTestResult(nameof(PutUserCard_WhenEmailIsEmpty_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PutUserCard When Email Is Invalid Returns BadRequest")]
    public async Task PutUserCard_WhenEmailIsInvalid_ReturnsBadRequest()
    {
        var request = new PutUserCardRequestBuilder().WithEmail("not-an-email");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PutUserCard(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PUTUSERCARDASYNC_CORESERVICE_400_INVALID_EMAIL.GetDescription());
        LogTestResult(nameof(PutUserCard_WhenEmailIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PutUserCard When Id Is Invalid Returns BadRequest")]
    public async Task PutUserCard_WhenIdIsInvalid_ReturnsBadRequest()
    {
        var request = new PutUserCardRequestBuilder().WithId(0);
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PutUserCard(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PUTUSERCARDASYNC_CORESERVICE_400_INVALID_ID.GetDescription());
        LogTestResult(nameof(PutUserCard_WhenIdIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PutUserCard When NickName Is Empty Returns BadRequest")]
    public async Task PutUserCard_WhenNickNameIsEmpty_ReturnsBadRequest()
    {
        var request = new PutUserCardRequestBuilder().WithCardUserName("   ");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PutUserCard(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PUTUSERCARDASYNC_CORESERVICE_400_EMPTY_NICKNAME.GetDescription());
        LogTestResult(nameof(PutUserCard_WhenNickNameIsEmpty_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PutUserCard When NickName Exceeds 150 Characters Returns BadRequest")]
    public async Task PutUserCard_WhenNickNameTooLong_ReturnsBadRequest()
    {
        var request = new PutUserCardRequestBuilder().WithCardUserName(new string('C', 151));
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PutUserCard(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PUTUSERCARDASYNC_CORESERVICE_400_INVALID_NICKNAME.GetDescription());
        LogTestResult(nameof(PutUserCard_WhenNickNameTooLong_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PutUserCard When ExpireAt Is Today Or Past Returns BadRequest")]
    public async Task PutUserCard_WhenExpireAtIsNotFuture_ReturnsBadRequest()
    {
        var request = new PutUserCardRequestBuilder().WithExpireAt(DateTime.Today);
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PutUserCard(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PUTUSERCARDASYNC_CORESERVICE_400_INVALID_EXPIRE_AT.GetDescription());
        LogTestResult(nameof(PutUserCard_WhenExpireAtIsNotFuture_ReturnsBadRequest), result, passed: true);
    }

    #endregion

    #region NotFound Errors

    [Fact(DisplayName = "PutUserCard When User Not Found Returns NotFound")]
    public async Task PutUserCard_WhenUserNotFound_ReturnsNotFound()
    {
        var request = new PutUserCardRequestBuilder().WithEmail("missing@nievo.com");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PutUserCard(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PUTUSERCARDASYNC_CORESERVICE_404_USER_NOT_FOUND.GetDescription());
        response.Errors.Should().Be(1);
        response.Code.Should().Equal((int)EnumErrosApi.PUTUSERCARDASYNC_CORESERVICE_404_USER_NOT_FOUND);
        LogTestResult(nameof(PutUserCard_WhenUserNotFound_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "PutUserCard When Card Not Found Returns NotFound")]
    public async Task PutUserCard_WhenCardNotFound_ReturnsNotFound()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var request = new PutUserCardRequestBuilder()
            .WithEmail(user.Email)
            .WithId(999);
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PutUserCard(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PUTUSERCARDASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND.GetDescription());
        LogTestResult(nameof(PutUserCard_WhenCardNotFound_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "PutUserCard When Card Is Inactive Returns NotFound")]
    public async Task PutUserCard_WhenCardIsInactive_ReturnsNotFound()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var card = UserBankCardEntityFaker.Create().Generate();
        card.UserId = user.Id;
        card.Active = false;
        origin.UserBankCard.Add(card);
        await origin.SaveChangesAsync();

        var request = new PutUserCardRequestBuilder()
            .WithEmail(user.Email)
            .WithId(card.Id);
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PutUserCard(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PUTUSERCARDASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND.GetDescription());
        LogTestResult(nameof(PutUserCard_WhenCardIsInactive_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "PutUserCard When Card Belongs To Another User Returns NotFound")]
    public async Task PutUserCard_WhenCardOwnedByAnotherUser_ReturnsNotFound()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var card = UserBankCardEntityFaker.Create().Generate();
        card.UserId = user.Id + 99;
        card.Active = true;
        origin.UserBankCard.Add(card);
        await origin.SaveChangesAsync();

        var request = new PutUserCardRequestBuilder()
            .WithEmail(user.Email)
            .WithId(card.Id);
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PutUserCard(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PUTUSERCARDASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND.GetDescription());
        LogTestResult(nameof(PutUserCard_WhenCardOwnedByAnotherUser_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "PutUserCard When Only Catalog CardId Matches And Not Primary Id Returns NotFound")]
    public async Task PutUserCard_WhenOnlyCatalogCardIdMatches_ReturnsNotFound()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var card = UserBankCardEntityFaker.Create().Generate();
        card.Id = 50;
        card.CardId = 10;
        card.UserId = user.Id;
        card.Name = "Original Card";
        card.Active = true;
        origin.UserBankCard.Add(card);
        await origin.SaveChangesAsync();

        var request = new PutUserCardRequestBuilder()
            .WithEmail(user.Email)
            .WithId(10)
            .WithCardUserName("Tentativa Errada");
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PutUserCard(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PUTUSERCARDASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND.GetDescription());

        var untouched = await origin.UserBankCard.AsNoTracking().FirstAsync(x => x.Id == card.Id);
        untouched.Name.Should().Be("Original Card");
        LogTestResult(nameof(PutUserCard_WhenOnlyCatalogCardIdMatches_ReturnsNotFound), result, passed: true);
    }

    #endregion

    #region Success

    [Fact(DisplayName = "PutUserCard With Valid Request Updates Nickname And ExpireAt Preserving Active And Returns Ok")]
    public async Task PutUserCard_WithValidRequest_UpdatesCardAndReturnsOk()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        DateTime oldTimestamp = new(2025, 2, 10, 12, 0, 0);

        var catalogBank = BankEntityFaker.Create().Generate();
        catalogBank.Id = 7;
        catalogBank.Active = true;
        catalogBank.UpdatedAt = oldTimestamp;
        origin.Bank.Add(catalogBank);

        var catalogCard = BankCardEntityFaker.Create().Generate();
        catalogCard.Id = 100;
        catalogCard.BankId = 7;
        catalogCard.Name = "Catalog Card";
        catalogCard.Active = true;
        catalogCard.UpdatedAt = oldTimestamp;
        origin.BankCard.Add(catalogCard);

        var card = UserBankCardEntityFaker.Create().Generate();
        card.Id = 10;
        card.CardId = 100;
        card.BankId = 7;
        card.UserId = user.Id;
        card.Name = "Old Card";
        card.ExpiredAt = DateTime.Today.AddMonths(1);
        card.Active = true;

        // Intentionally set otherCard.CardId == card.Id to verify lookup strictly targets UserBankCard.Id
        var otherCard = UserBankCardEntityFaker.Create().Generate();
        otherCard.Id = 11;
        otherCard.CardId = 10;
        otherCard.BankId = 7;
        otherCard.UserId = user.Id;
        otherCard.Name = "Other User Card";
        otherCard.Active = true;
        origin.UserBankCard.AddRange(card, otherCard);
        await origin.SaveChangesAsync();

        var newExpireAt = DateTime.Today.AddYears(2);
        var request = new PutUserCardRequestBuilder()
            .WithEmail(user.Email)
            .WithId(card.Id)
            .WithCardUserName("  Cartao Black  ")
            .WithExpireAt(newExpireAt);
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PutUserCard(request);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var apiSuccess = okResult.Value.Should().BeOfType<ResponseApiSucess>().Subject;
        apiSuccess.Code.Should().Equal((int)EnumErrosApi.PUTUSERCARDASYNC_CORESERVICE_200_UPDATED);
        var payload = apiSuccess.Data.Should().BeOfType<PutUserCardResponse>().Subject;
        payload.Code.Should().Be((int)EnumErrosApi.PUTUSERCARDASYNC_CORESERVICE_200_UPDATED);
        payload.Message.Should().Be(EnumErrosApi.PUTUSERCARDASYNC_CORESERVICE_200_UPDATED.GetDescription());

        var updatedInDb = await origin.UserBankCard.AsNoTracking().FirstOrDefaultAsync(x => x.Id == card.Id);
        updatedInDb.Should().NotBeNull();
        updatedInDb!.Name.Should().Be("Cartao Black");
        updatedInDb.ExpiredAt.Should().Be(newExpireAt);
        updatedInDb.Active.Should().BeTrue();

        var otherCardInDb = await origin.UserBankCard.AsNoTracking().FirstAsync(x => x.Id == otherCard.Id);
        otherCardInDb.Name.Should().Be("Other User Card");

        var catalogBankInDb = await origin.Bank.AsNoTracking().FirstAsync(x => x.Id == catalogBank.Id);
        catalogBankInDb.Active.Should().BeTrue();
        catalogBankInDb.UpdatedAt.Should().Be(oldTimestamp);

        var catalogCardInDb = await origin.BankCard.AsNoTracking().FirstAsync(x => x.Id == catalogCard.Id);
        catalogCardInDb.Name.Should().Be("Catalog Card");
        catalogCardInDb.Active.Should().BeTrue();
        catalogCardInDb.UpdatedAt.Should().Be(oldTimestamp);

        LogTestResult(nameof(PutUserCard_WithValidRequest_UpdatesCardAndReturnsOk), result, passed: true);
    }

    #endregion
}
