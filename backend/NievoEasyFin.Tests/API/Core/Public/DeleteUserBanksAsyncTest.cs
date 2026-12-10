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
/// Service integration tests for <see cref="NievoEasyFin.Application.Services.Base.CoreUserService.DeleteUserBanks"/>.
/// </summary>
public class DeleteUserBanksAsyncTest : AccountsServiceTestBase
{
    public DeleteUserBanksAsyncTest(ITestOutputHelper output) : base(output) { }

    #region BadRequest Errors

    [Fact(DisplayName = "DeleteUserBanks When Email Is Empty Returns BadRequest")]
    public async Task DeleteUserBanks_WhenEmailIsEmpty_ReturnsBadRequest()
    {
        var request = new DeleteUserBanksRequestBuilder().WithEmail("");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.DeleteUserBanks(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.DELETEUSERBANKSASYNC_CORESERVICE_400_EMPTY_EMAIL.GetDescription());
        response.Errors.Should().Be(1);
        response.Code.Should().Equal((int)EnumErrosApi.DELETEUSERBANKSASYNC_CORESERVICE_400_EMPTY_EMAIL);
        LogTestResult(nameof(DeleteUserBanks_WhenEmailIsEmpty_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "DeleteUserBanks When Email Is Invalid Returns BadRequest")]
    public async Task DeleteUserBanks_WhenEmailIsInvalid_ReturnsBadRequest()
    {
        var request = new DeleteUserBanksRequestBuilder().WithEmail("invalid-email");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.DeleteUserBanks(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.DELETEUSERBANKSASYNC_CORESERVICE_400_INVALID_EMAIL.GetDescription());
        response.Errors.Should().Be(1);
        response.Code.Should().Equal((int)EnumErrosApi.DELETEUSERBANKSASYNC_CORESERVICE_400_INVALID_EMAIL);
        LogTestResult(nameof(DeleteUserBanks_WhenEmailIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "DeleteUserBanks When BankName Is Empty Or Whitespace Returns BadRequest")]
    public async Task DeleteUserBanks_WhenBankNameIsEmpty_ReturnsBadRequest()
    {
        var request = new DeleteUserBanksRequestBuilder().WithBankName("   ");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.DeleteUserBanks(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.DELETEUSERBANKSASYNC_CORESERVICE_400_EMPTY_BANK_NAME.GetDescription());
        response.Errors.Should().Be(1);
        response.Code.Should().Equal((int)EnumErrosApi.DELETEUSERBANKSASYNC_CORESERVICE_400_EMPTY_BANK_NAME);
        LogTestResult(nameof(DeleteUserBanks_WhenBankNameIsEmpty_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "DeleteUserBanks When BankName Exceeds 150 Characters Returns BadRequest")]
    public async Task DeleteUserBanks_WhenBankNameTooLong_ReturnsBadRequest()
    {
        var request = new DeleteUserBanksRequestBuilder().WithBankName(new string('B', 151));
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.DeleteUserBanks(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.DELETEUSERBANKSASYNC_CORESERVICE_400_INVALID_BANK_NAME.GetDescription());
        response.Errors.Should().Be(1);
        response.Code.Should().Equal((int)EnumErrosApi.DELETEUSERBANKSASYNC_CORESERVICE_400_INVALID_BANK_NAME);
        LogTestResult(nameof(DeleteUserBanks_WhenBankNameTooLong_ReturnsBadRequest), result, passed: true);
    }

    #endregion

    #region NotFound Errors

    [Fact(DisplayName = "DeleteUserBanks When User Not Found Returns NotFound")]
    public async Task DeleteUserBanks_WhenUserNotFound_ReturnsNotFound()
    {
        var request = new DeleteUserBanksRequestBuilder().WithEmail("missing@nievo.com");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.DeleteUserBanks(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.DELETEUSERBANKSASYNC_CORESERVICE_404_USER_NOT_FOUND.GetDescription());
        response.Errors.Should().Be(1);
        response.Code.Should().Equal((int)EnumErrosApi.DELETEUSERBANKSASYNC_CORESERVICE_404_USER_NOT_FOUND);
        LogTestResult(nameof(DeleteUserBanks_WhenUserNotFound_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "DeleteUserBanks Searches Only UserBank NickName And Ignores Catalog Bank Name")]
    public async Task DeleteUserBanks_WhenOnlyCatalogBankNameMatches_ReturnsNotFound()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var catalogBank = BankEntityFaker.Create().Generate();
        catalogBank.Name = "Banco Catalogo";
        catalogBank.Active = true;
        origin.Bank.Add(catalogBank);
        await origin.SaveChangesAsync();

        var userBank = UserBankEntityFaker.Create().Generate();
        userBank.UserId = user.Id;
        userBank.BankId = catalogBank.Id;
        userBank.NickName = "Minha Conta Pessoal";
        userBank.Active = true;
        origin.UserBank.Add(userBank);
        await origin.SaveChangesAsync();

        var request = new DeleteUserBanksRequestBuilder()
            .WithEmail(user.Email)
            .WithBankName("Banco Catalogo");
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.DeleteUserBanks(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.DELETEUSERBANKSASYNC_CORESERVICE_404_USER_BANK_NOT_FOUND.GetDescription());

        var catalogInDb = await origin.Bank.AsNoTracking().FirstAsync(x => x.Id == catalogBank.Id);
        catalogInDb.Active.Should().BeTrue();
        var userBankInDb = await origin.UserBank.AsNoTracking().FirstAsync(x => x.Id == userBank.Id);
        userBankInDb.Active.Should().BeTrue();
        LogTestResult(nameof(DeleteUserBanks_WhenOnlyCatalogBankNameMatches_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "DeleteUserBanks When UserBank Is Already Inactive Returns NotFound")]
    public async Task DeleteUserBanks_WhenUserBankIsInactive_ReturnsNotFound()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var inactiveUserBank = UserBankEntityFaker.Create().Generate();
        inactiveUserBank.UserId = user.Id;
        inactiveUserBank.BankId = 10;
        inactiveUserBank.NickName = "Conta Inativa";
        inactiveUserBank.Active = false;
        origin.UserBank.Add(inactiveUserBank);
        await origin.SaveChangesAsync();

        var request = new DeleteUserBanksRequestBuilder()
            .WithEmail(user.Email)
            .WithBankName("Conta Inativa");
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.DeleteUserBanks(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.DELETEUSERBANKSASYNC_CORESERVICE_404_USER_BANK_NOT_FOUND.GetDescription());
        LogTestResult(nameof(DeleteUserBanks_WhenUserBankIsInactive_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "DeleteUserBanks When UserBank Belongs To Another User Returns NotFound")]
    public async Task DeleteUserBanks_WhenUserBankOwnedByAnotherUser_ReturnsNotFound()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var otherUserBank = UserBankEntityFaker.Create().Generate();
        otherUserBank.UserId = user.Id + 99;
        otherUserBank.BankId = 15;
        otherUserBank.NickName = "Conta Outro Usuario";
        otherUserBank.Active = true;
        origin.UserBank.Add(otherUserBank);
        await origin.SaveChangesAsync();

        var request = new DeleteUserBanksRequestBuilder()
            .WithEmail(user.Email)
            .WithBankName("Conta Outro Usuario");
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.DeleteUserBanks(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.DELETEUSERBANKSASYNC_CORESERVICE_404_USER_BANK_NOT_FOUND.GetDescription());
        LogTestResult(nameof(DeleteUserBanks_WhenUserBankOwnedByAnotherUser_ReturnsNotFound), result, passed: true);
    }

    #endregion

    #region Success

    [Fact(DisplayName = "DeleteUserBanks Cascades To UserBank Cards And Transactions Without Altering Catalog Bank Or Other Records")]
    public async Task DeleteUserBanks_ValidRequest_CascadesCardsAndTransactionsAndPreservesUnrelatedRecords()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        DateTime oldTimestamp = new(2025, 1, 10, 12, 0, 0);

        var catalogBank = BankEntityFaker.Create().Generate();
        catalogBank.Id = 1;
        catalogBank.Name = "Nubank";
        catalogBank.Active = true;
        catalogBank.UpdatedAt = oldTimestamp;

        var otherCatalogBank = BankEntityFaker.Create().Generate();
        otherCatalogBank.Id = 2;
        otherCatalogBank.Name = "Itau";
        otherCatalogBank.Active = true;
        otherCatalogBank.UpdatedAt = oldTimestamp;

        origin.Bank.AddRange(catalogBank, otherCatalogBank);

        var catalogCard = BankCardEntityFaker.Create().Generate();
        catalogCard.Id = 100;
        catalogCard.BankId = catalogBank.Id;
        catalogCard.Active = true;
        catalogCard.UpdatedAt = oldTimestamp;
        origin.BankCard.Add(catalogCard);
        await origin.SaveChangesAsync();

        var targetUserBank = UserBankEntityFaker.Create().Generate();
        targetUserBank.Id = 10;
        targetUserBank.UserId = user.Id;
        targetUserBank.BankId = catalogBank.Id;
        targetUserBank.NickName = "Conta Principal";
        targetUserBank.Active = true;
        targetUserBank.UpdatedAt = oldTimestamp;

        var otherUserBankSameUser = UserBankEntityFaker.Create().Generate();
        otherUserBankSameUser.Id = 11;
        otherUserBankSameUser.UserId = user.Id;
        otherUserBankSameUser.BankId = otherCatalogBank.Id;
        otherUserBankSameUser.NickName = "Conta Reserva";
        otherUserBankSameUser.Active = true;
        otherUserBankSameUser.UpdatedAt = oldTimestamp;

        var sameNickOtherUser = UserBankEntityFaker.Create().Generate();
        sameNickOtherUser.Id = 12;
        sameNickOtherUser.UserId = user.Id + 500;
        sameNickOtherUser.BankId = catalogBank.Id;
        sameNickOtherUser.NickName = "Conta Principal";
        sameNickOtherUser.Active = true;
        sameNickOtherUser.UpdatedAt = oldTimestamp;

        origin.UserBank.AddRange(targetUserBank, otherUserBankSameUser, sameNickOtherUser);
        await origin.SaveChangesAsync();

        var card1 = UserBankCardEntityFaker.Create().Generate();
        card1.Id = 20;
        card1.CardId = catalogCard.Id;
        card1.UserId = user.Id;
        card1.BankId = catalogBank.Id;
        card1.Active = true;
        card1.UpdatedAt = oldTimestamp;

        var card2 = UserBankCardEntityFaker.Create().Generate();
        card2.Id = 21;
        card2.UserId = user.Id;
        card2.BankId = catalogBank.Id;
        card2.Active = true;
        card2.UpdatedAt = oldTimestamp;

        var unrelatedCardSameUser = UserBankCardEntityFaker.Create().Generate();
        unrelatedCardSameUser.Id = 22;
        unrelatedCardSameUser.UserId = user.Id;
        unrelatedCardSameUser.BankId = otherCatalogBank.Id;
        unrelatedCardSameUser.Active = true;
        unrelatedCardSameUser.UpdatedAt = oldTimestamp;

        var otherUserCardSameBank = UserBankCardEntityFaker.Create().Generate();
        otherUserCardSameBank.Id = 23;
        otherUserCardSameBank.UserId = user.Id + 500;
        otherUserCardSameBank.BankId = catalogBank.Id;
        otherUserCardSameBank.Active = true;
        otherUserCardSameBank.UpdatedAt = oldTimestamp;

        origin.UserBankCard.AddRange(card1, card2, unrelatedCardSameUser, otherUserCardSameBank);
        await origin.SaveChangesAsync();

        var txByBankOnly = TransactionEntityFaker.Create().Generate();
        txByBankOnly.UserId = user.Id;
        txByBankOnly.BankId = targetUserBank.Id;
        txByBankOnly.CardId = null;
        txByBankOnly.TransactionStatusId = (int)EnumTransactionStatus.EFETIVADO;
        txByBankOnly.UpdatedAt = oldTimestamp;

        var txByCardOnly = TransactionEntityFaker.Create().Generate();
        txByCardOnly.UserId = user.Id;
        txByCardOnly.BankId = otherUserBankSameUser.Id;
        txByCardOnly.CardId = card2.Id;
        txByCardOnly.TransactionStatusId = (int)EnumTransactionStatus.PENDENTE;
        txByCardOnly.UpdatedAt = oldTimestamp;

        var txAlreadyCancelled = TransactionEntityFaker.Create().Generate();
        txAlreadyCancelled.UserId = user.Id;
        txAlreadyCancelled.BankId = targetUserBank.Id;
        txAlreadyCancelled.CardId = card1.Id;
        txAlreadyCancelled.TransactionStatusId = (int)EnumTransactionStatus.CANCELADO;
        txAlreadyCancelled.UpdatedAt = oldTimestamp;

        var txUnrelatedSameUser = TransactionEntityFaker.Create().Generate();
        txUnrelatedSameUser.UserId = user.Id;
        txUnrelatedSameUser.BankId = otherUserBankSameUser.Id;
        txUnrelatedSameUser.CardId = unrelatedCardSameUser.Id;
        txUnrelatedSameUser.TransactionStatusId = (int)EnumTransactionStatus.EFETIVADO;
        txUnrelatedSameUser.UpdatedAt = oldTimestamp;

        var txOtherUser = TransactionEntityFaker.Create().Generate();
        txOtherUser.UserId = user.Id + 500;
        txOtherUser.BankId = sameNickOtherUser.Id;
        txOtherUser.CardId = otherUserCardSameBank.Id;
        txOtherUser.TransactionStatusId = (int)EnumTransactionStatus.EFETIVADO;
        txOtherUser.UpdatedAt = oldTimestamp;

        origin.Transaction.AddRange(txByBankOnly, txByCardOnly, txAlreadyCancelled, txUnrelatedSameUser, txOtherUser);
        await origin.SaveChangesAsync();

        var request = new DeleteUserBanksRequestBuilder()
            .WithEmail(user.Email)
            .WithBankName("  Conta Principal  ");
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.DeleteUserBanks(request);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var apiSuccess = okResult.Value.Should().BeOfType<ResponseApiSucess>().Subject;
        apiSuccess.Code.Should().Equal((int)EnumErrosApi.DELETEUSERBANKSASYNC_CORESERVICE_200_DELETED);
        var payload = apiSuccess.Data.Should().BeOfType<DeleteUserBanksResponse>().Subject;
        payload.Code.Should().Be((int)EnumErrosApi.DELETEUSERBANKSASYNC_CORESERVICE_200_DELETED);
        payload.Message.Should().Be(EnumErrosApi.DELETEUSERBANKSASYNC_CORESERVICE_200_DELETED.GetDescription());

        // Catalog bank and catalog bank card must remain untouched
        var catalogInDb = await origin.Bank.AsNoTracking().FirstAsync(x => x.Id == catalogBank.Id);
        catalogInDb.Active.Should().BeTrue();
        catalogInDb.UpdatedAt.Should().Be(oldTimestamp);

        var catalogCardInDb = await origin.BankCard.AsNoTracking().FirstAsync(x => x.Id == catalogCard.Id);
        catalogCardInDb.Active.Should().BeTrue();
        catalogCardInDb.UpdatedAt.Should().Be(oldTimestamp);

        // Target user bank inactivated
        var targetBankInDb = await origin.UserBank.AsNoTracking().FirstAsync(x => x.Id == targetUserBank.Id);
        targetBankInDb.Active.Should().BeFalse();
        targetBankInDb.UpdatedAt.Should().BeAfter(oldTimestamp);

        // Linked active cards inactivated
        var card1InDb = await origin.UserBankCard.AsNoTracking().FirstAsync(x => x.Id == card1.Id);
        card1InDb.Active.Should().BeFalse();
        card1InDb.UpdatedAt.Should().BeAfter(oldTimestamp);

        var card2InDb = await origin.UserBankCard.AsNoTracking().FirstAsync(x => x.Id == card2.Id);
        card2InDb.Active.Should().BeFalse();
        card2InDb.UpdatedAt.Should().BeAfter(oldTimestamp);

        // Related non-cancelled transactions cancelled
        var txByBankInDb = await origin.Transaction.AsNoTracking().FirstAsync(x => x.Id == txByBankOnly.Id);
        txByBankInDb.TransactionStatusId.Should().Be((int)EnumTransactionStatus.CANCELADO);
        txByBankInDb.UpdatedAt.Should().BeAfter(oldTimestamp);

        var txByCardInDb = await origin.Transaction.AsNoTracking().FirstAsync(x => x.Id == txByCardOnly.Id);
        txByCardInDb.TransactionStatusId.Should().Be((int)EnumTransactionStatus.CANCELADO);
        txByCardInDb.UpdatedAt.Should().BeAfter(oldTimestamp);

        // Already-cancelled transaction preserved its UpdatedAt
        var txAlreadyCancelledInDb = await origin.Transaction.AsNoTracking().FirstAsync(x => x.Id == txAlreadyCancelled.Id);
        txAlreadyCancelledInDb.TransactionStatusId.Should().Be((int)EnumTransactionStatus.CANCELADO);
        txAlreadyCancelledInDb.UpdatedAt.Should().Be(oldTimestamp);

        // Unrelated user records and other user records untouched
        (await origin.UserBank.AsNoTracking().FirstAsync(x => x.Id == otherUserBankSameUser.Id)).Active.Should().BeTrue();
        (await origin.UserBank.AsNoTracking().FirstAsync(x => x.Id == sameNickOtherUser.Id)).Active.Should().BeTrue();
        (await origin.UserBankCard.AsNoTracking().FirstAsync(x => x.Id == unrelatedCardSameUser.Id)).Active.Should().BeTrue();
        (await origin.UserBankCard.AsNoTracking().FirstAsync(x => x.Id == otherUserCardSameBank.Id)).Active.Should().BeTrue();
        (await origin.Transaction.AsNoTracking().FirstAsync(x => x.Id == txUnrelatedSameUser.Id)).TransactionStatusId.Should().Be((int)EnumTransactionStatus.EFETIVADO);
        (await origin.Transaction.AsNoTracking().FirstAsync(x => x.Id == txOtherUser.Id)).TransactionStatusId.Should().Be((int)EnumTransactionStatus.EFETIVADO);

        LogTestResult(nameof(DeleteUserBanks_ValidRequest_CascadesCardsAndTransactionsAndPreservesUnrelatedRecords), result, passed: true);
    }

    [Fact(DisplayName = "DeleteUserBanks With No Cards Or Transactions Inactivates UserBank And Returns Ok")]
    public async Task DeleteUserBanks_WithoutCardsOrTransactions_InactivatesUserBankAndReturnsOk()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var userBank = UserBankEntityFaker.Create().Generate();
        userBank.UserId = user.Id;
        userBank.BankId = 44;
        userBank.NickName = "Conta Simples";
        userBank.Active = true;
        origin.UserBank.Add(userBank);
        await origin.SaveChangesAsync();

        var request = new DeleteUserBanksRequestBuilder()
            .WithEmail(user.Email)
            .WithBankName("Conta Simples");
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.DeleteUserBanks(request);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var apiSuccess = okResult.Value.Should().BeOfType<ResponseApiSucess>().Subject;
        var payload = apiSuccess.Data.Should().BeOfType<DeleteUserBanksResponse>().Subject;
        payload.Code.Should().Be((int)EnumErrosApi.DELETEUSERBANKSASYNC_CORESERVICE_200_DELETED);

        var updated = await origin.UserBank.AsNoTracking().FirstAsync(x => x.Id == userBank.Id);
        updated.Active.Should().BeFalse();
        LogTestResult(nameof(DeleteUserBanks_WithoutCardsOrTransactions_InactivatesUserBankAndReturnsOk), result, passed: true);
    }

    [Fact(DisplayName = "DeleteUserBanks With Multiple Active UserBanks Sharing Same NickName Inactivates Only First Account And Preserves Second")]
    public async Task DeleteUserBanks_MultipleActiveBanksWithSameNickName_InactivatesOnlyFirstAccountAndPreservesSecond()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        DateTime oldTimestamp = new(2025, 3, 5, 9, 0, 0);

        var catalogBank1 = BankEntityFaker.Create().Generate();
        catalogBank1.Id = 101;
        catalogBank1.Active = true;
        catalogBank1.UpdatedAt = oldTimestamp;

        var catalogBank2 = BankEntityFaker.Create().Generate();
        catalogBank2.Id = 102;
        catalogBank2.Active = true;
        catalogBank2.UpdatedAt = oldTimestamp;
        origin.Bank.AddRange(catalogBank1, catalogBank2);

        var catalogCard1 = BankCardEntityFaker.Create().Generate();
        catalogCard1.Id = 201;
        catalogCard1.BankId = 101;
        catalogCard1.Active = true;
        catalogCard1.UpdatedAt = oldTimestamp;

        var catalogCard2 = BankCardEntityFaker.Create().Generate();
        catalogCard2.Id = 202;
        catalogCard2.BankId = 102;
        catalogCard2.Active = true;
        catalogCard2.UpdatedAt = oldTimestamp;
        origin.BankCard.AddRange(catalogCard1, catalogCard2);

        var ub1 = UserBankEntityFaker.Create().Generate();
        ub1.Id = 30;
        ub1.UserId = user.Id;
        ub1.BankId = 101;
        ub1.NickName = "Conta Compartilhada";
        ub1.Active = true;
        ub1.UpdatedAt = oldTimestamp;

        var ub2 = UserBankEntityFaker.Create().Generate();
        ub2.Id = 31;
        ub2.UserId = user.Id;
        ub2.BankId = 102;
        ub2.NickName = "Conta Compartilhada";
        ub2.Active = true;
        ub2.UpdatedAt = oldTimestamp;

        origin.UserBank.AddRange(ub1, ub2);
        await origin.SaveChangesAsync();

        var cardBank1 = UserBankCardEntityFaker.Create().Generate();
        cardBank1.Id = 40;
        cardBank1.CardId = 201;
        cardBank1.UserId = user.Id;
        cardBank1.BankId = 101;
        cardBank1.Active = true;
        cardBank1.UpdatedAt = oldTimestamp;

        var cardBank2 = UserBankCardEntityFaker.Create().Generate();
        cardBank2.Id = 41;
        cardBank2.CardId = 202;
        cardBank2.UserId = user.Id;
        cardBank2.BankId = 102;
        cardBank2.Active = true;
        cardBank2.UpdatedAt = oldTimestamp;

        origin.UserBankCard.AddRange(cardBank1, cardBank2);
        await origin.SaveChangesAsync();

        var tx1Direct = TransactionEntityFaker.Create().Generate();
        tx1Direct.UserId = user.Id;
        tx1Direct.BankId = ub1.Id;
        tx1Direct.CardId = null;
        tx1Direct.TransactionStatusId = (int)EnumTransactionStatus.PENDENTE;
        tx1Direct.UpdatedAt = oldTimestamp;

        var tx1Card = TransactionEntityFaker.Create().Generate();
        tx1Card.UserId = user.Id;
        tx1Card.BankId = ub1.Id;
        tx1Card.CardId = cardBank1.Id;
        tx1Card.TransactionStatusId = (int)EnumTransactionStatus.EFETIVADO;
        tx1Card.UpdatedAt = oldTimestamp;

        var tx2 = TransactionEntityFaker.Create().Generate();
        tx2.UserId = user.Id;
        tx2.BankId = ub2.Id;
        tx2.CardId = cardBank2.Id;
        tx2.TransactionStatusId = (int)EnumTransactionStatus.EFETIVADO;
        tx2.UpdatedAt = oldTimestamp;

        origin.Transaction.AddRange(tx1Direct, tx1Card, tx2);
        await origin.SaveChangesAsync();

        var request = new DeleteUserBanksRequestBuilder()
            .WithEmail(user.Email)
            .WithBankName("Conta Compartilhada");
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.DeleteUserBanks(request);

        result.Should().BeOfType<OkObjectResult>();

        // Only the first matching user bank (lowest Id) and its linked card/transactions are affected
        (await origin.UserBank.AsNoTracking().FirstAsync(x => x.Id == ub1.Id)).Active.Should().BeFalse();
        (await origin.UserBankCard.AsNoTracking().FirstAsync(x => x.Id == cardBank1.Id)).Active.Should().BeFalse();
        (await origin.Transaction.AsNoTracking().FirstAsync(x => x.Id == tx1Direct.Id)).TransactionStatusId.Should().Be((int)EnumTransactionStatus.CANCELADO);
        (await origin.Transaction.AsNoTracking().FirstAsync(x => x.Id == tx1Card.Id)).TransactionStatusId.Should().Be((int)EnumTransactionStatus.CANCELADO);

        // Second user bank, its cards, and its transactions remain completely intact
        var ub2InDb = await origin.UserBank.AsNoTracking().FirstAsync(x => x.Id == ub2.Id);
        ub2InDb.Active.Should().BeTrue();
        ub2InDb.UpdatedAt.Should().Be(oldTimestamp);
        (await origin.UserBankCard.AsNoTracking().FirstAsync(x => x.Id == cardBank2.Id)).Active.Should().BeTrue();
        (await origin.Transaction.AsNoTracking().FirstAsync(x => x.Id == tx2.Id)).TransactionStatusId.Should().Be((int)EnumTransactionStatus.EFETIVADO);

        // Catalog tables (accounts.bank and accounts.bank_card) must remain untouched
        (await origin.Bank.AsNoTracking().FirstAsync(x => x.Id == catalogBank1.Id)).Active.Should().BeTrue();
        (await origin.Bank.AsNoTracking().FirstAsync(x => x.Id == catalogBank2.Id)).Active.Should().BeTrue();
        (await origin.BankCard.AsNoTracking().FirstAsync(x => x.Id == catalogCard1.Id)).Active.Should().BeTrue();
        (await origin.BankCard.AsNoTracking().FirstAsync(x => x.Id == catalogCard2.Id)).Active.Should().BeTrue();

        LogTestResult(nameof(DeleteUserBanks_MultipleActiveBanksWithSameNickName_InactivatesOnlyFirstAccountAndPreservesSecond), result, passed: true);
    }

    [Fact(DisplayName = "DeleteUserBanks Without Cards Cancels Only Target Account Direct Transactions And Preserves Other Accounts")]
    public async Task DeleteUserBanks_WithoutCardsWithDirectTransactions_CancelsOnlyTargetBankTransactions()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        DateTime oldTimestamp = new(2025, 4, 1, 8, 0, 0);

        var catalogBank = BankEntityFaker.Create().Generate();
        catalogBank.Id = 60;
        catalogBank.Active = true;
        catalogBank.UpdatedAt = oldTimestamp;
        origin.Bank.Add(catalogBank);

        var targetUserBank = UserBankEntityFaker.Create().Generate();
        targetUserBank.Id = 61;
        targetUserBank.UserId = user.Id;
        targetUserBank.BankId = catalogBank.Id;
        targetUserBank.NickName = "Conta Sem Cartao";
        targetUserBank.Active = true;

        var otherUserBank = UserBankEntityFaker.Create().Generate();
        otherUserBank.Id = 62;
        otherUserBank.UserId = user.Id;
        otherUserBank.BankId = 65;
        otherUserBank.NickName = "Conta Preservada";
        otherUserBank.Active = true;
        origin.UserBank.AddRange(targetUserBank, otherUserBank);

        var txTarget = TransactionEntityFaker.Create().Generate();
        txTarget.UserId = user.Id;
        txTarget.BankId = targetUserBank.Id;
        txTarget.CardId = null;
        txTarget.TransactionStatusId = (int)EnumTransactionStatus.EFETIVADO;
        txTarget.UpdatedAt = oldTimestamp;

        var txOther = TransactionEntityFaker.Create().Generate();
        txOther.UserId = user.Id;
        txOther.BankId = otherUserBank.Id;
        txOther.CardId = null;
        txOther.TransactionStatusId = (int)EnumTransactionStatus.EFETIVADO;
        txOther.UpdatedAt = oldTimestamp;

        origin.Transaction.AddRange(txTarget, txOther);
        await origin.SaveChangesAsync();

        var request = new DeleteUserBanksRequestBuilder()
            .WithEmail(user.Email)
            .WithBankName("Conta Sem Cartao");
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.DeleteUserBanks(request);

        result.Should().BeOfType<OkObjectResult>();
        (await origin.UserBank.AsNoTracking().FirstAsync(x => x.Id == targetUserBank.Id)).Active.Should().BeFalse();
        (await origin.UserBank.AsNoTracking().FirstAsync(x => x.Id == otherUserBank.Id)).Active.Should().BeTrue();
        (await origin.Transaction.AsNoTracking().FirstAsync(x => x.Id == txTarget.Id)).TransactionStatusId.Should().Be((int)EnumTransactionStatus.CANCELADO);
        (await origin.Transaction.AsNoTracking().FirstAsync(x => x.Id == txOther.Id)).TransactionStatusId.Should().Be((int)EnumTransactionStatus.EFETIVADO);

        var catalogBankInDb = await origin.Bank.AsNoTracking().FirstAsync(x => x.Id == catalogBank.Id);
        catalogBankInDb.Active.Should().BeTrue();
        catalogBankInDb.UpdatedAt.Should().Be(oldTimestamp);

        LogTestResult(nameof(DeleteUserBanks_WithoutCardsWithDirectTransactions_CancelsOnlyTargetBankTransactions), result, passed: true);
    }

    [Fact(DisplayName = "DeleteUserBanks When Another Active Account Shares Same Catalog Bank Preserves Shared Cards And Other Account Transactions")]
    public async Task DeleteUserBanks_WhenAnotherActiveAccountSharesSameCatalogBank_PreservesSharedCardsAndOtherTransactions()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var targetAccount = UserBankEntityFaker.Create().Generate();
        targetAccount.Id = 70;
        targetAccount.UserId = user.Id;
        targetAccount.BankId = 90;
        targetAccount.NickName = "Conta A";
        targetAccount.Active = true;

        var siblingAccountSameBank = UserBankEntityFaker.Create().Generate();
        siblingAccountSameBank.Id = 71;
        siblingAccountSameBank.UserId = user.Id;
        siblingAccountSameBank.BankId = 90;
        siblingAccountSameBank.NickName = "Conta B";
        siblingAccountSameBank.Active = true;
        origin.UserBank.AddRange(targetAccount, siblingAccountSameBank);

        var sharedBankCard = UserBankCardEntityFaker.Create().Generate();
        sharedBankCard.Id = 72;
        sharedBankCard.CardId = 700;
        sharedBankCard.UserId = user.Id;
        sharedBankCard.BankId = 90;
        sharedBankCard.Active = true;
        origin.UserBankCard.Add(sharedBankCard);

        var txTarget = TransactionEntityFaker.Create().Generate();
        txTarget.UserId = user.Id;
        txTarget.BankId = targetAccount.Id;
        txTarget.CardId = null;
        txTarget.TransactionStatusId = (int)EnumTransactionStatus.EFETIVADO;

        var txSibling = TransactionEntityFaker.Create().Generate();
        txSibling.UserId = user.Id;
        txSibling.BankId = siblingAccountSameBank.Id;
        txSibling.CardId = sharedBankCard.Id;
        txSibling.TransactionStatusId = (int)EnumTransactionStatus.EFETIVADO;
        origin.Transaction.AddRange(txTarget, txSibling);
        await origin.SaveChangesAsync();

        var request = new DeleteUserBanksRequestBuilder()
            .WithEmail(user.Email)
            .WithBankName("Conta A");
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.DeleteUserBanks(request);

        result.Should().BeOfType<OkObjectResult>();
        (await origin.UserBank.AsNoTracking().FirstAsync(x => x.Id == targetAccount.Id)).Active.Should().BeFalse();
        (await origin.UserBank.AsNoTracking().FirstAsync(x => x.Id == siblingAccountSameBank.Id)).Active.Should().BeTrue();
        (await origin.UserBankCard.AsNoTracking().FirstAsync(x => x.Id == sharedBankCard.Id)).Active.Should().BeTrue();
        (await origin.Transaction.AsNoTracking().FirstAsync(x => x.Id == txTarget.Id)).TransactionStatusId.Should().Be((int)EnumTransactionStatus.CANCELADO);
        (await origin.Transaction.AsNoTracking().FirstAsync(x => x.Id == txSibling.Id)).TransactionStatusId.Should().Be((int)EnumTransactionStatus.EFETIVADO);

        LogTestResult(nameof(DeleteUserBanks_WhenAnotherActiveAccountSharesSameCatalogBank_PreservesSharedCardsAndOtherTransactions), result, passed: true);
    }

    #endregion
}
