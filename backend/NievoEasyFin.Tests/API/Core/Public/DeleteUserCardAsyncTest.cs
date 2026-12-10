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
/// Service integration tests for <see cref="NievoEasyFin.Application.Services.Base.CoreUserService.DeleteUserCard"/>.
/// </summary>
public class DeleteUserCardAsyncTest : AccountsServiceTestBase
{
    public DeleteUserCardAsyncTest(ITestOutputHelper output) : base(output) { }

    #region BadRequest Errors

    [Fact(DisplayName = "DeleteUserCard When Email Is Empty Returns BadRequest")]
    public async Task DeleteUserCard_WhenEmailIsEmpty_ReturnsBadRequest()
    {
        var request = new DeleteUserCardRequestBuilder().WithEmail("");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.DeleteUserCard(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.DELETEUSERCARDASYNC_CORESERVICE_400_EMPTY_EMAIL.GetDescription());
        LogTestResult(nameof(DeleteUserCard_WhenEmailIsEmpty_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "DeleteUserCard When Email Is Invalid Returns BadRequest")]
    public async Task DeleteUserCard_WhenEmailIsInvalid_ReturnsBadRequest()
    {
        var request = new DeleteUserCardRequestBuilder().WithEmail("invalid-email");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.DeleteUserCard(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.DELETEUSERCARDASYNC_CORESERVICE_400_INVALID_EMAIL.GetDescription());
        LogTestResult(nameof(DeleteUserCard_WhenEmailIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "DeleteUserCard When UserBankCardId Is Zero Or Negative Returns BadRequest")]
    public async Task DeleteUserCard_WhenIdIsInvalid_ReturnsBadRequest()
    {
        var request = new DeleteUserCardRequestBuilder().WithUserBankCardId(0);
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.DeleteUserCard(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.DELETEUSERCARDASYNC_CORESERVICE_400_INVALID_ID.GetDescription());
        LogTestResult(nameof(DeleteUserCard_WhenIdIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    #endregion

    #region NotFound Errors

    [Fact(DisplayName = "DeleteUserCard When User Not Found Returns NotFound")]
    public async Task DeleteUserCard_WhenUserNotFound_ReturnsNotFound()
    {
        var request = new DeleteUserCardRequestBuilder().WithEmail("missing@nievo.com");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.DeleteUserCard(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.DELETEUSERCARDASYNC_CORESERVICE_404_USER_NOT_FOUND.GetDescription());
        LogTestResult(nameof(DeleteUserCard_WhenUserNotFound_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "DeleteUserCard When Card Does Not Exist Returns NotFound")]
    public async Task DeleteUserCard_WhenCardNotFound_ReturnsNotFound()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var request = new DeleteUserCardRequestBuilder()
            .WithEmail(user.Email)
            .WithUserBankCardId(9999);
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.DeleteUserCard(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.DELETEUSERCARDASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND.GetDescription());
        LogTestResult(nameof(DeleteUserCard_WhenCardNotFound_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "DeleteUserCard When Card Is Already Inactive Returns NotFound")]
    public async Task DeleteUserCard_WhenCardIsInactive_ReturnsNotFound()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var inactiveCard = UserBankCardEntityFaker.Create().Generate();
        inactiveCard.UserId = user.Id;
        inactiveCard.Active = false;
        origin.UserBankCard.Add(inactiveCard);
        await origin.SaveChangesAsync();

        var request = new DeleteUserCardRequestBuilder()
            .WithEmail(user.Email)
            .WithUserBankCardId(inactiveCard.Id);
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.DeleteUserCard(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.DELETEUSERCARDASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND.GetDescription());
        LogTestResult(nameof(DeleteUserCard_WhenCardIsInactive_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "DeleteUserCard When Card Belongs To Another User Returns NotFound")]
    public async Task DeleteUserCard_WhenCardOwnedByAnotherUser_ReturnsNotFound()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var otherUserCard = UserBankCardEntityFaker.Create().Generate();
        otherUserCard.UserId = user.Id + 50;
        otherUserCard.Active = true;
        origin.UserBankCard.Add(otherUserCard);
        await origin.SaveChangesAsync();

        var request = new DeleteUserCardRequestBuilder()
            .WithEmail(user.Email)
            .WithUserBankCardId(otherUserCard.Id);
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.DeleteUserCard(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.DELETEUSERCARDASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND.GetDescription());
        LogTestResult(nameof(DeleteUserCard_WhenCardOwnedByAnotherUser_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "DeleteUserCard When Only Catalog CardId Matches And Not Primary Id Returns NotFound")]
    public async Task DeleteUserCard_WhenOnlyCatalogCardIdMatches_ReturnsNotFound()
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
        card.Active = true;
        origin.UserBankCard.Add(card);
        await origin.SaveChangesAsync();

        var request = new DeleteUserCardRequestBuilder()
            .WithEmail(user.Email)
            .WithUserBankCardId(10);
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.DeleteUserCard(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.DELETEUSERCARDASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND.GetDescription());

        (await origin.UserBankCard.AsNoTracking().FirstAsync(x => x.Id == card.Id)).Active.Should().BeTrue();
        LogTestResult(nameof(DeleteUserCard_WhenOnlyCatalogCardIdMatches_ReturnsNotFound), result, passed: true);
    }

    #endregion

    #region Success

    [Fact(DisplayName = "DeleteUserCard Inactivates Card And Cancels Linked Transactions While Preserving Other Records")]
    public async Task DeleteUserCard_ValidRequest_InactivatesCardAndCancelsLinkedTransactions()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        DateTime oldTimestamp = new(2025, 2, 15, 10, 0, 0);

        var catalogBank = BankEntityFaker.Create().Generate();
        catalogBank.Id = 7;
        catalogBank.Active = true;
        catalogBank.UpdatedAt = oldTimestamp;
        origin.Bank.Add(catalogBank);

        var catalogCard = BankCardEntityFaker.Create().Generate();
        catalogCard.Id = 100;
        catalogCard.BankId = 7;
        catalogCard.Active = true;
        catalogCard.UpdatedAt = oldTimestamp;
        origin.BankCard.Add(catalogCard);

        var userBank = UserBankEntityFaker.Create().Generate();
        userBank.UserId = user.Id;
        userBank.BankId = 7;
        userBank.Active = true;
        userBank.UpdatedAt = oldTimestamp;
        origin.UserBank.Add(userBank);
        await origin.SaveChangesAsync();

        var targetCard = UserBankCardEntityFaker.Create().Generate();
        targetCard.Id = 10;
        targetCard.CardId = 100;
        targetCard.UserId = user.Id;
        targetCard.BankId = 7;
        targetCard.Active = true;
        targetCard.UpdatedAt = oldTimestamp;

        // Intentionally set otherCard.CardId == targetCard.Id to ensure lookup uses UserBankCard.Id only
        var otherCard = UserBankCardEntityFaker.Create().Generate();
        otherCard.Id = 11;
        otherCard.CardId = 10;
        otherCard.UserId = user.Id;
        otherCard.BankId = 7;
        otherCard.Active = true;
        otherCard.UpdatedAt = oldTimestamp;

        origin.UserBankCard.AddRange(targetCard, otherCard);
        await origin.SaveChangesAsync();

        var txLinked = TransactionEntityFaker.Create().Generate();
        txLinked.UserId = user.Id;
        txLinked.BankId = userBank.Id;
        txLinked.CardId = targetCard.Id;
        txLinked.TransactionStatusId = (int)EnumTransactionStatus.EFETIVADO;
        txLinked.UpdatedAt = oldTimestamp;

        var txLinkedPending = TransactionEntityFaker.Create().Generate();
        txLinkedPending.UserId = user.Id;
        txLinkedPending.BankId = userBank.Id;
        txLinkedPending.CardId = targetCard.Id;
        txLinkedPending.TransactionStatusId = (int)EnumTransactionStatus.PENDENTE;
        txLinkedPending.UpdatedAt = oldTimestamp;

        var txAlreadyCancelled = TransactionEntityFaker.Create().Generate();
        txAlreadyCancelled.UserId = user.Id;
        txAlreadyCancelled.BankId = userBank.Id;
        txAlreadyCancelled.CardId = targetCard.Id;
        txAlreadyCancelled.TransactionStatusId = (int)EnumTransactionStatus.CANCELADO;
        txAlreadyCancelled.UpdatedAt = oldTimestamp;

        var txOtherCard = TransactionEntityFaker.Create().Generate();
        txOtherCard.UserId = user.Id;
        txOtherCard.BankId = userBank.Id;
        txOtherCard.CardId = otherCard.Id;
        txOtherCard.TransactionStatusId = (int)EnumTransactionStatus.EFETIVADO;
        txOtherCard.UpdatedAt = oldTimestamp;

        var txWithoutCard = TransactionEntityFaker.Create().Generate();
        txWithoutCard.UserId = user.Id;
        txWithoutCard.BankId = userBank.Id;
        txWithoutCard.CardId = null;
        txWithoutCard.TransactionStatusId = (int)EnumTransactionStatus.EFETIVADO;
        txWithoutCard.UpdatedAt = oldTimestamp;

        var txOtherUserSameCardId = TransactionEntityFaker.Create().Generate();
        txOtherUserSameCardId.UserId = user.Id + 200;
        txOtherUserSameCardId.CardId = targetCard.Id;
        txOtherUserSameCardId.TransactionStatusId = (int)EnumTransactionStatus.EFETIVADO;
        txOtherUserSameCardId.UpdatedAt = oldTimestamp;

        origin.Transaction.AddRange(txLinked, txLinkedPending, txAlreadyCancelled, txOtherCard, txWithoutCard, txOtherUserSameCardId);
        await origin.SaveChangesAsync();

        var request = new DeleteUserCardRequestBuilder()
            .WithEmail(user.Email)
            .WithUserBankCardId(targetCard.Id);
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.DeleteUserCard(request);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var apiSuccess = okResult.Value.Should().BeOfType<ResponseApiSucess>().Subject;
        var payload = apiSuccess.Data.Should().BeOfType<DeleteUserCardResponse>().Subject;
        payload.Code.Should().Be((int)EnumErrosApi.DELETEUSERCARDASYNC_CORESERVICE_200_DELETED);
        payload.Message.Should().Be(EnumErrosApi.DELETEUSERCARDASYNC_CORESERVICE_200_DELETED.GetDescription());

        var targetCardInDb = await origin.UserBankCard.AsNoTracking().FirstAsync(x => x.Id == targetCard.Id);
        targetCardInDb.Active.Should().BeFalse();
        targetCardInDb.UpdatedAt.Should().BeAfter(oldTimestamp);

        var txLinkedInDb = await origin.Transaction.AsNoTracking().FirstAsync(x => x.Id == txLinked.Id);
        txLinkedInDb.TransactionStatusId.Should().Be((int)EnumTransactionStatus.CANCELADO);
        txLinkedInDb.UpdatedAt.Should().BeAfter(oldTimestamp);

        var txPendingInDb = await origin.Transaction.AsNoTracking().FirstAsync(x => x.Id == txLinkedPending.Id);
        txPendingInDb.TransactionStatusId.Should().Be((int)EnumTransactionStatus.CANCELADO);
        txPendingInDb.UpdatedAt.Should().BeAfter(oldTimestamp);

        // Already cancelled preserves timestamp
        var txAlreadyCancelledInDb = await origin.Transaction.AsNoTracking().FirstAsync(x => x.Id == txAlreadyCancelled.Id);
        txAlreadyCancelledInDb.TransactionStatusId.Should().Be((int)EnumTransactionStatus.CANCELADO);
        txAlreadyCancelledInDb.UpdatedAt.Should().Be(oldTimestamp);

        // Unrelated entities and catalog tables remain active / untouched
        (await origin.UserBank.AsNoTracking().FirstAsync(x => x.Id == userBank.Id)).Active.Should().BeTrue();
        (await origin.UserBankCard.AsNoTracking().FirstAsync(x => x.Id == otherCard.Id)).Active.Should().BeTrue();
        (await origin.Transaction.AsNoTracking().FirstAsync(x => x.Id == txOtherCard.Id)).TransactionStatusId.Should().Be((int)EnumTransactionStatus.EFETIVADO);
        (await origin.Transaction.AsNoTracking().FirstAsync(x => x.Id == txWithoutCard.Id)).TransactionStatusId.Should().Be((int)EnumTransactionStatus.EFETIVADO);
        (await origin.Transaction.AsNoTracking().FirstAsync(x => x.Id == txOtherUserSameCardId.Id)).TransactionStatusId.Should().Be((int)EnumTransactionStatus.EFETIVADO);

        var catalogBankInDb = await origin.Bank.AsNoTracking().FirstAsync(x => x.Id == catalogBank.Id);
        catalogBankInDb.Active.Should().BeTrue();
        catalogBankInDb.UpdatedAt.Should().Be(oldTimestamp);

        var catalogCardInDb = await origin.BankCard.AsNoTracking().FirstAsync(x => x.Id == catalogCard.Id);
        catalogCardInDb.Active.Should().BeTrue();
        catalogCardInDb.UpdatedAt.Should().Be(oldTimestamp);

        LogTestResult(nameof(DeleteUserCard_ValidRequest_InactivatesCardAndCancelsLinkedTransactions), result, passed: true);
    }

    [Fact(DisplayName = "DeleteUserCard With No Linked Transactions Inactivates Card And Returns Ok")]
    public async Task DeleteUserCard_WithoutTransactions_InactivatesCardAndReturnsOk()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var card = UserBankCardEntityFaker.Create().Generate();
        card.UserId = user.Id;
        card.Active = true;
        origin.UserBankCard.Add(card);
        await origin.SaveChangesAsync();

        var request = new DeleteUserCardRequestBuilder()
            .WithEmail(user.Email)
            .WithUserBankCardId(card.Id);
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.DeleteUserCard(request);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var apiSuccess = okResult.Value.Should().BeOfType<ResponseApiSucess>().Subject;
        var payload = apiSuccess.Data.Should().BeOfType<DeleteUserCardResponse>().Subject;
        payload.Code.Should().Be((int)EnumErrosApi.DELETEUSERCARDASYNC_CORESERVICE_200_DELETED);

        var updated = await origin.UserBankCard.AsNoTracking().FirstAsync(x => x.Id == card.Id);
        updated.Active.Should().BeFalse();
        LogTestResult(nameof(DeleteUserCard_WithoutTransactions_InactivatesCardAndReturnsOk), result, passed: true);
    }

    #endregion
}
