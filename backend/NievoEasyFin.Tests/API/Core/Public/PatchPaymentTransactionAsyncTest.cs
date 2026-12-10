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
/// Service integration tests for <see cref="NievoEasyFin.Application.Services.Base.PaymentService.PatchPaymentTransaction"/>.
/// </summary>
public class PatchPaymentTransactionAsyncTest : AccountsServiceTestBase
{
    public PatchPaymentTransactionAsyncTest(ITestOutputHelper output) : base(output) { }

    #region BadRequest Errors

    [Fact(DisplayName = "PatchPaymentTransaction When Email Is Empty Returns BadRequest")]
    public async Task PatchPaymentTransaction_WhenEmailIsEmpty_ReturnsBadRequest()
    {
        var request = new PatchPaymentTransactionRequestBuilder().WithEmail("");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_EMPTY_EMAIL.GetDescription());
        LogTestResult(nameof(PatchPaymentTransaction_WhenEmailIsEmpty_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PatchPaymentTransaction When Email Is Invalid Returns BadRequest")]
    public async Task PatchPaymentTransaction_WhenEmailIsInvalid_ReturnsBadRequest()
    {
        var request = new PatchPaymentTransactionRequestBuilder().WithEmail("invalid-email");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_EMAIL.GetDescription());
        LogTestResult(nameof(PatchPaymentTransaction_WhenEmailIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PatchPaymentTransaction When Id Is Empty Guid Returns BadRequest")]
    public async Task PatchPaymentTransaction_WhenIdIsEmpty_ReturnsBadRequest()
    {
        var request = new PatchPaymentTransactionRequestBuilder().WithId(Guid.Empty);
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_ID.GetDescription());
        LogTestResult(nameof(PatchPaymentTransaction_WhenIdIsEmpty_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PatchPaymentTransaction When TransactionStatus Is Invalid Returns BadRequest")]
    public async Task PatchPaymentTransaction_WhenTransactionStatusIsInvalid_ReturnsBadRequest()
    {
        var request = new PatchPaymentTransactionRequestBuilder().WithNoFields().WithTransactionStatus((EnumTransactionStatus)0);
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_TRANSACTION_STATUS.GetDescription());
        LogTestResult(nameof(PatchPaymentTransaction_WhenTransactionStatusIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PatchPaymentTransaction When TransactionSituation Is Invalid Returns BadRequest")]
    public async Task PatchPaymentTransaction_WhenSituationIsInvalid_ReturnsBadRequest()
    {
        var request = new PatchPaymentTransactionRequestBuilder().WithNoFields().WithTransactionSituation((EnumTransactionSituation)0);
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_SITUATION.GetDescription());
        LogTestResult(nameof(PatchPaymentTransaction_WhenSituationIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PatchPaymentTransaction When TransactionType Is Invalid Returns BadRequest")]
    public async Task PatchPaymentTransaction_WhenTransactionTypeIsInvalid_ReturnsBadRequest()
    {
        var request = new PatchPaymentTransactionRequestBuilder().WithNoFields().WithTransactionType((EnumTransactionType)0);
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_TRANSACTION_TYPE.GetDescription());
        LogTestResult(nameof(PatchPaymentTransaction_WhenTransactionTypeIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PatchPaymentTransaction When Bank Is Invalid Returns BadRequest")]
    public async Task PatchPaymentTransaction_WhenBankIsInvalid_ReturnsBadRequest()
    {
        var request = new PatchPaymentTransactionRequestBuilder().WithNoFields().WithBank(0);
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_BANK.GetDescription());
        LogTestResult(nameof(PatchPaymentTransaction_WhenBankIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PatchPaymentTransaction When Card Is Negative Returns BadRequest")]
    public async Task PatchPaymentTransaction_WhenCardIsNegative_ReturnsBadRequest()
    {
        var request = new PatchPaymentTransactionRequestBuilder().WithNoFields().WithCard(-1);
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_CARD.GetDescription());
        LogTestResult(nameof(PatchPaymentTransaction_WhenCardIsNegative_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PatchPaymentTransaction When Scheduler Is Negative Returns BadRequest")]
    public async Task PatchPaymentTransaction_WhenSchedulerIsNegative_ReturnsBadRequest()
    {
        var request = new PatchPaymentTransactionRequestBuilder().WithNoFields().WithScheduler((EnumSchedulerType)(-1));
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_SCHEDULER.GetDescription());
        LogTestResult(nameof(PatchPaymentTransaction_WhenSchedulerIsNegative_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PatchPaymentTransaction When Amount Below 0.01 Returns BadRequest")]
    public async Task PatchPaymentTransaction_WhenAmountIsInvalid_ReturnsBadRequest()
    {
        var request = new PatchPaymentTransactionRequestBuilder().WithNoFields().WithAmount(0m);
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_AMOUNT.GetDescription());
        LogTestResult(nameof(PatchPaymentTransaction_WhenAmountIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PatchPaymentTransaction When Name Is Empty Returns BadRequest")]
    public async Task PatchPaymentTransaction_WhenNameIsEmpty_ReturnsBadRequest()
    {
        var request = new PatchPaymentTransactionRequestBuilder().WithNoFields().WithName("   ");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_EMPTY_NAME.GetDescription());
        LogTestResult(nameof(PatchPaymentTransaction_WhenNameIsEmpty_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PatchPaymentTransaction When Name Exceeds 150 Characters Returns BadRequest")]
    public async Task PatchPaymentTransaction_WhenNameTooLong_ReturnsBadRequest()
    {
        var request = new PatchPaymentTransactionRequestBuilder().WithNoFields().WithName(new string('N', 151));
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_NAME.GetDescription());
        LogTestResult(nameof(PatchPaymentTransaction_WhenNameTooLong_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PatchPaymentTransaction When Description Exceeds 255 Characters Returns BadRequest")]
    public async Task PatchPaymentTransaction_WhenDescriptionTooLong_ReturnsBadRequest()
    {
        var request = new PatchPaymentTransactionRequestBuilder().WithNoFields().WithDescription(new string('D', 256));
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_DESCRIPTION.GetDescription());
        LogTestResult(nameof(PatchPaymentTransaction_WhenDescriptionTooLong_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PatchPaymentTransaction When Description Is 256 Whitespace Characters Returns BadRequest")]
    public async Task PatchPaymentTransaction_WhenDescriptionWhitespaceTooLong_ReturnsBadRequest()
    {
        var request = new PatchPaymentTransactionRequestBuilder().WithNoFields().WithDescription(new string(' ', 256));
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_DESCRIPTION.GetDescription());
        LogTestResult(nameof(PatchPaymentTransaction_WhenDescriptionWhitespaceTooLong_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PatchPaymentTransaction When CategoryName Is Empty String Returns BadRequest")]
    public async Task PatchPaymentTransaction_WhenCategoryNameIsEmptyString_ReturnsBadRequest()
    {
        var request = new PatchPaymentTransactionRequestBuilder().WithNoFields().WithCategoryName("");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_EMPTY_CATEGORY.GetDescription());
        LogTestResult(nameof(PatchPaymentTransaction_WhenCategoryNameIsEmptyString_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PatchPaymentTransaction When CategoryName Is Whitespace Returns BadRequest")]
    public async Task PatchPaymentTransaction_WhenCategoryNameIsWhitespace_ReturnsBadRequest()
    {
        var request = new PatchPaymentTransactionRequestBuilder().WithNoFields().WithCategoryName("   ");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_EMPTY_CATEGORY.GetDescription());
        LogTestResult(nameof(PatchPaymentTransaction_WhenCategoryNameIsWhitespace_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PatchPaymentTransaction When CategoryName Exceeds 150 Characters Returns BadRequest")]
    public async Task PatchPaymentTransaction_WhenCategoryNameTooLong_ReturnsBadRequest()
    {
        var request = new PatchPaymentTransactionRequestBuilder().WithNoFields().WithCategoryName(new string('C', 151));
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_CATEGORY.GetDescription());
        LogTestResult(nameof(PatchPaymentTransaction_WhenCategoryNameTooLong_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PatchPaymentTransaction When PayDate Is Invalid Returns BadRequest")]
    public async Task PatchPaymentTransaction_WhenPayDateIsInvalid_ReturnsBadRequest()
    {
        var request = new PatchPaymentTransactionRequestBuilder().WithNoFields().WithPayDate(new DateTime(1899, 12, 31));
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_PAYDATE.GetDescription());
        LogTestResult(nameof(PatchPaymentTransaction_WhenPayDateIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    #endregion

    #region NotFound Errors

    [Fact(DisplayName = "PatchPaymentTransaction When User Not Found Returns NotFound")]
    public async Task PatchPaymentTransaction_WhenUserNotFound_ReturnsNotFound()
    {
        var request = new PatchPaymentTransactionRequestBuilder().WithEmail("missing@nievo.com");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_NOT_FOUND.GetDescription());
        LogTestResult(nameof(PatchPaymentTransaction_WhenUserNotFound_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "PatchPaymentTransaction When Transaction Not Found Or Owned By Another User Returns NotFound")]
    public async Task PatchPaymentTransaction_WhenTransactionNotFound_ReturnsNotFound()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var otherUserTransaction = TransactionEntityFaker.Create().Generate();
        otherUserTransaction.UserId = user.Id + 50;
        origin.Transaction.Add(otherUserTransaction);
        await origin.SaveChangesAsync();

        var request = new PatchPaymentTransactionRequestBuilder()
            .WithEmail(user.Email)
            .WithId(otherUserTransaction.Id)
            .WithNoFields()
            .WithName("Tentativa Indevida");
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_TRANSACTION_NOT_FOUND.GetDescription());
        LogTestResult(nameof(PatchPaymentTransaction_WhenTransactionNotFound_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "PatchPaymentTransaction When Bank Not Found Returns NotFound")]
    public async Task PatchPaymentTransaction_WhenBankNotFound_ReturnsNotFound()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var tx = TransactionEntityFaker.Create().Generate();
        tx.UserId = user.Id;
        origin.Transaction.Add(tx);
        await origin.SaveChangesAsync();

        var request = new PatchPaymentTransactionRequestBuilder()
            .WithEmail(user.Email)
            .WithId(tx.Id)
            .WithNoFields()
            .WithBank(999);
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_BANK_NOT_FOUND.GetDescription());
        LogTestResult(nameof(PatchPaymentTransaction_WhenBankNotFound_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "PatchPaymentTransaction When Card Not Found Returns NotFound")]
    public async Task PatchPaymentTransaction_WhenCardNotFound_ReturnsNotFound()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var tx = TransactionEntityFaker.Create().Generate();
        tx.UserId = user.Id;
        origin.Transaction.Add(tx);
        await origin.SaveChangesAsync();

        var request = new PatchPaymentTransactionRequestBuilder()
            .WithEmail(user.Email)
            .WithId(tx.Id)
            .WithNoFields()
            .WithCard(999);
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND.GetDescription());
        LogTestResult(nameof(PatchPaymentTransaction_WhenCardNotFound_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "PatchPaymentTransaction When Card Matches Only Catalog CardId Returns NotFound")]
    public async Task PatchPaymentTransaction_WhenCardMatchesOnlyCatalogCardId_ReturnsNotFound()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var userBank = UserBankEntityFaker.Create().Generate();
        userBank.Id = 30;
        userBank.UserId = user.Id;
        userBank.BankId = 7;
        userBank.Active = true;
        origin.UserBank.Add(userBank);

        var userCard = UserBankCardEntityFaker.Create().Generate();
        userCard.Id = 40;
        userCard.CardId = 77;
        userCard.BankId = 7;
        userCard.UserId = user.Id;
        userCard.Active = true;
        origin.UserBankCard.Add(userCard);

        var tx = TransactionEntityFaker.Create().Generate();
        tx.UserId = user.Id;
        tx.BankId = userBank.Id;
        tx.CardId = null;
        origin.Transaction.Add(tx);
        await origin.SaveChangesAsync();

        var request = new PatchPaymentTransactionRequestBuilder()
            .WithEmail(user.Email)
            .WithId(tx.Id)
            .WithNoFields()
            .WithCard(userCard.CardId!.Value);
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND.GetDescription());
        LogTestResult(nameof(PatchPaymentTransaction_WhenCardMatchesOnlyCatalogCardId_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "PatchPaymentTransaction When Changing Only Card To Card Of Another Bank Returns NotFound")]
    public async Task PatchPaymentTransaction_WhenChangingOnlyCardToCardOfAnotherBank_ReturnsNotFound()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var userBankA = UserBankEntityFaker.Create().Generate();
        userBankA.Id = 30;
        userBankA.UserId = user.Id;
        userBankA.BankId = 7;
        userBankA.Active = true;
        origin.UserBank.Add(userBankA);

        var cardBankB = UserBankCardEntityFaker.Create().Generate();
        cardBankB.Id = 45;
        cardBankB.CardId = 88;
        cardBankB.BankId = 8;
        cardBankB.UserId = user.Id;
        cardBankB.Active = true;
        origin.UserBankCard.Add(cardBankB);

        var tx = TransactionEntityFaker.Create().Generate();
        tx.UserId = user.Id;
        tx.BankId = userBankA.Id;
        tx.CardId = null;
        origin.Transaction.Add(tx);
        await origin.SaveChangesAsync();

        var request = new PatchPaymentTransactionRequestBuilder()
            .WithEmail(user.Email)
            .WithId(tx.Id)
            .WithNoFields()
            .WithCard(cardBankB.Id);
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND_WITH_THIS_BANK.GetDescription());

        var untouched = await origin.Transaction.AsNoTracking().FirstAsync(x => x.Id == tx.Id);
        untouched.CardId.Should().BeNull();
        LogTestResult(nameof(PatchPaymentTransaction_WhenChangingOnlyCardToCardOfAnotherBank_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "PatchPaymentTransaction When Changing Bank And Card To Incompatible Bank Returns NotFound")]
    public async Task PatchPaymentTransaction_WhenChangingBankAndCardToIncompatibleBank_ReturnsNotFound()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var userBankB = UserBankEntityFaker.Create().Generate();
        userBankB.Id = 31;
        userBankB.UserId = user.Id;
        userBankB.BankId = 8;
        userBankB.Active = true;
        origin.UserBank.Add(userBankB);

        var cardBankA = UserBankCardEntityFaker.Create().Generate();
        cardBankA.Id = 40;
        cardBankA.CardId = 77;
        cardBankA.BankId = 7;
        cardBankA.UserId = user.Id;
        cardBankA.Active = true;
        origin.UserBankCard.Add(cardBankA);

        var tx = TransactionEntityFaker.Create().Generate();
        tx.UserId = user.Id;
        tx.BankId = 30;
        tx.CardId = null;
        origin.Transaction.Add(tx);
        await origin.SaveChangesAsync();

        var request = new PatchPaymentTransactionRequestBuilder()
            .WithEmail(user.Email)
            .WithId(tx.Id)
            .WithNoFields()
            .WithBank(userBankB.BankId)
            .WithCard(cardBankA.Id);
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND_WITH_THIS_BANK.GetDescription());

        var untouched = await origin.Transaction.AsNoTracking().FirstAsync(x => x.Id == tx.Id);
        untouched.BankId.Should().Be(30);
        untouched.CardId.Should().BeNull();
        LogTestResult(nameof(PatchPaymentTransaction_WhenChangingBankAndCardToIncompatibleBank_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "PatchPaymentTransaction When Changing Only Bank And Existing Card Belongs To Another Bank Returns NotFound")]
    public async Task PatchPaymentTransaction_WhenChangingOnlyBankAndExistingCardBelongsToAnotherBank_ReturnsNotFound()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var userBankA = UserBankEntityFaker.Create().Generate();
        userBankA.Id = 30;
        userBankA.UserId = user.Id;
        userBankA.BankId = 7;
        userBankA.Active = true;

        var userBankB = UserBankEntityFaker.Create().Generate();
        userBankB.Id = 31;
        userBankB.UserId = user.Id;
        userBankB.BankId = 8;
        userBankB.Active = true;
        origin.UserBank.AddRange(userBankA, userBankB);

        var existingCardBankA = UserBankCardEntityFaker.Create().Generate();
        existingCardBankA.Id = 40;
        existingCardBankA.CardId = 77;
        existingCardBankA.BankId = 7;
        existingCardBankA.UserId = user.Id;
        existingCardBankA.Active = true;
        origin.UserBankCard.Add(existingCardBankA);

        var tx = TransactionEntityFaker.Create().Generate();
        tx.UserId = user.Id;
        tx.BankId = userBankA.Id;
        tx.CardId = existingCardBankA.Id;
        origin.Transaction.Add(tx);
        await origin.SaveChangesAsync();

        var request = new PatchPaymentTransactionRequestBuilder()
            .WithEmail(user.Email)
            .WithId(tx.Id)
            .WithNoFields()
            .WithBank(userBankB.BankId);
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND_WITH_THIS_BANK.GetDescription());

        var untouched = await origin.Transaction.AsNoTracking().FirstAsync(x => x.Id == tx.Id);
        untouched.BankId.Should().Be(userBankA.Id);
        untouched.CardId.Should().Be(existingCardBankA.Id);
        LogTestResult(nameof(PatchPaymentTransaction_WhenChangingOnlyBankAndExistingCardBelongsToAnotherBank_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "PatchPaymentTransaction When Changing Only Bank And Existing Card Is Inactive Returns NotFound")]
    public async Task PatchPaymentTransaction_WhenChangingOnlyBankAndExistingCardIsInactive_ReturnsNotFound()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var userBankB = UserBankEntityFaker.Create().Generate();
        userBankB.Id = 31;
        userBankB.UserId = user.Id;
        userBankB.BankId = 8;
        userBankB.Active = true;
        origin.UserBank.Add(userBankB);

        var inactiveCard = UserBankCardEntityFaker.Create().Generate();
        inactiveCard.Id = 40;
        inactiveCard.CardId = 77;
        inactiveCard.BankId = 8;
        inactiveCard.UserId = user.Id;
        inactiveCard.Active = false;
        origin.UserBankCard.Add(inactiveCard);

        var tx = TransactionEntityFaker.Create().Generate();
        tx.UserId = user.Id;
        tx.BankId = 30;
        tx.CardId = inactiveCard.Id;
        origin.Transaction.Add(tx);
        await origin.SaveChangesAsync();

        var request = new PatchPaymentTransactionRequestBuilder()
            .WithEmail(user.Email)
            .WithId(tx.Id)
            .WithNoFields()
            .WithBank(userBankB.BankId);
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_BANKCARD_NOT_FOUND.GetDescription());
        LogTestResult(nameof(PatchPaymentTransaction_WhenChangingOnlyBankAndExistingCardIsInactive_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "PatchPaymentTransaction When Changing Only Card On Transaction Without Active Bank Returns NotFound")]
    public async Task PatchPaymentTransaction_WhenChangingOnlyCardWithoutActiveBank_ReturnsNotFound()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var activeCard = UserBankCardEntityFaker.Create().Generate();
        activeCard.Id = 40;
        activeCard.CardId = 77;
        activeCard.BankId = 7;
        activeCard.UserId = user.Id;
        activeCard.Active = true;
        origin.UserBankCard.Add(activeCard);

        var tx = TransactionEntityFaker.Create().Generate();
        tx.UserId = user.Id;
        tx.BankId = null;
        tx.CardId = null;
        origin.Transaction.Add(tx);
        await origin.SaveChangesAsync();

        var request = new PatchPaymentTransactionRequestBuilder()
            .WithEmail(user.Email)
            .WithId(tx.Id)
            .WithNoFields()
            .WithCard(activeCard.Id);
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND_WITH_THIS_BANK.GetDescription());
        LogTestResult(nameof(PatchPaymentTransaction_WhenChangingOnlyCardWithoutActiveBank_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "PatchPaymentTransaction When TransactionType Not Found Returns NotFound")]
    public async Task PatchPaymentTransaction_WhenTransactionTypeNotFound_ReturnsNotFound()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var tx = TransactionEntityFaker.Create().Generate();
        tx.UserId = user.Id;
        origin.Transaction.Add(tx);
        await origin.SaveChangesAsync();

        var request = new PatchPaymentTransactionRequestBuilder()
            .WithEmail(user.Email)
            .WithId(tx.Id)
            .WithNoFields()
            .WithTransactionType((EnumTransactionType)999);
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_TRANSACTION_TYPE_NOT_FOUND.GetDescription());
        LogTestResult(nameof(PatchPaymentTransaction_WhenTransactionTypeNotFound_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "PatchPaymentTransaction When TransactionStatus Not Found Returns NotFound")]
    public async Task PatchPaymentTransaction_WhenTransactionStatusNotFound_ReturnsNotFound()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var tx = TransactionEntityFaker.Create().Generate();
        tx.UserId = user.Id;
        origin.Transaction.Add(tx);
        await origin.SaveChangesAsync();

        var request = new PatchPaymentTransactionRequestBuilder()
            .WithEmail(user.Email)
            .WithId(tx.Id)
            .WithNoFields()
            .WithTransactionStatus((EnumTransactionStatus)999);
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_TRANSACTION_STATUS_NOT_FOUND.GetDescription());
        LogTestResult(nameof(PatchPaymentTransaction_WhenTransactionStatusNotFound_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "PatchPaymentTransaction When Scheduler Not Found Returns NotFound")]
    public async Task PatchPaymentTransaction_WhenSchedulerNotFound_ReturnsNotFound()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var tx = TransactionEntityFaker.Create().Generate();
        tx.UserId = user.Id;
        origin.Transaction.Add(tx);
        await origin.SaveChangesAsync();

        var request = new PatchPaymentTransactionRequestBuilder()
            .WithEmail(user.Email)
            .WithId(tx.Id)
            .WithNoFields()
            .WithScheduler((EnumSchedulerType)999);
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_SCHEDULER_NOT_FOUND.GetDescription());
        LogTestResult(nameof(PatchPaymentTransaction_WhenSchedulerNotFound_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "PatchPaymentTransaction When Category Not Found Returns NotFound")]
    public async Task PatchPaymentTransaction_WhenCategoryNotFound_ReturnsNotFound()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var tx = TransactionEntityFaker.Create().Generate();
        tx.UserId = user.Id;
        origin.Transaction.Add(tx);
        await origin.SaveChangesAsync();

        var request = new PatchPaymentTransactionRequestBuilder()
            .WithEmail(user.Email)
            .WithId(tx.Id)
            .WithNoFields()
            .WithCategoryName("Categoria Inexistente");
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_CATEGORY_NOT_FOUND.GetDescription());
        LogTestResult(nameof(PatchPaymentTransaction_WhenCategoryNotFound_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "PatchPaymentTransaction When Situation Not Found Returns NotFound")]
    public async Task PatchPaymentTransaction_WhenSituationNotFound_ReturnsNotFound()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var tx = TransactionEntityFaker.Create().Generate();
        tx.UserId = user.Id;
        origin.Transaction.Add(tx);
        await origin.SaveChangesAsync();

        var request = new PatchPaymentTransactionRequestBuilder()
            .WithEmail(user.Email)
            .WithId(tx.Id)
            .WithNoFields()
            .WithTransactionSituation((EnumTransactionSituation)999);
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_SITUATION_NOT_FOUND.GetDescription());
        LogTestResult(nameof(PatchPaymentTransaction_WhenSituationNotFound_ReturnsNotFound), result, passed: true);
    }

    #endregion

    #region Success

    [Fact(DisplayName = "PatchPaymentTransaction Partial Name Update Preserves Other Fields And Existing Signed Amount")]
    public async Task PatchPaymentTransaction_PartialNameUpdate_PreservesExistingFieldsAndReturnsOk()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var tx = TransactionEntityFaker.Create().Generate();
        tx.UserId = user.Id;
        tx.Name = "Compra Antiga";
        tx.Description = "Descricao Antiga";
        tx.Amount = -120.50m;
        tx.SchedulerId = (int)EnumSchedulerType.MENSAL;
        origin.Transaction.Add(tx);
        await origin.SaveChangesAsync();

        var request = new PatchPaymentTransactionRequestBuilder()
            .WithNoFields()
            .WithEmail(user.Email)
            .WithId(tx.Id)
            .WithName("  Supermercado  ");
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var apiSuccess = okResult.Value.Should().BeOfType<ResponseApiSucess>().Subject;
        var payload = apiSuccess.Data.Should().BeOfType<PatchPaymentTransactionResponse>().Subject;
        payload.Code.Should().Be((int)EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_200_UPDATED);
        payload.Message.Should().Be(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_200_UPDATED.GetDescription());

        var updated = await origin.Transaction.AsNoTracking().FirstOrDefaultAsync(x => x.Id == tx.Id);
        updated.Should().NotBeNull();
        updated!.Name.Should().Be("Supermercado");
        updated.Description.Should().Be("Descricao Antiga");
        updated.Amount.Should().Be(-120.50m);
        updated.SchedulerId.Should().Be((int)EnumSchedulerType.MENSAL);
        LogTestResult(nameof(PatchPaymentTransaction_PartialNameUpdate_PreservesExistingFieldsAndReturnsOk), result, passed: true);
    }

    [Fact(DisplayName = "PatchPaymentTransaction Switching Situation From Saida To Entrada Flips Amount To Positive")]
    public async Task PatchPaymentTransaction_SwitchSaidaToEntrada_FlipsAmountToPositive()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var entrada = TransactionSituationEntityFaker.Create().Generate();
        entrada.Id = (int)EnumTransactionSituation.ENTRADA;
        entrada.Name = EnumTransactionSituation.ENTRADA.GetDescription();
        entrada.Active = true;

        var saida = TransactionSituationEntityFaker.Create().Generate();
        saida.Id = (int)EnumTransactionSituation.SAIDA;
        saida.Name = EnumTransactionSituation.SAIDA.GetDescription();
        saida.Active = true;

        origin.TransactionSituation.AddRange(entrada, saida);

        var tx = TransactionEntityFaker.Create().Generate();
        tx.UserId = user.Id;
        tx.Amount = -350.25m;
        tx.TransactionSituationId = saida.Id;
        origin.Transaction.Add(tx);
        await origin.SaveChangesAsync();

        var request = new PatchPaymentTransactionRequestBuilder()
            .WithEmail(user.Email)
            .WithId(tx.Id)
            .WithNoFields()
            .WithTransactionSituation((EnumTransactionSituation)entrada.Id);
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        result.Should().BeOfType<OkObjectResult>();
        var updated = await origin.Transaction.AsNoTracking().FirstOrDefaultAsync(x => x.Id == tx.Id);
        updated.Should().NotBeNull();
        updated!.TransactionSituationId.Should().Be(entrada.Id);
        updated.Amount.Should().Be(350.25m);
        updated.Name.Should().Be(tx.Name);
        LogTestResult(nameof(PatchPaymentTransaction_SwitchSaidaToEntrada_FlipsAmountToPositive), result, passed: true);
    }

    [Fact(DisplayName = "PatchPaymentTransaction Updating Amount On Saida Keeps Negative Sign")]
    public async Task PatchPaymentTransaction_UpdateAmountOnSaida_AppliesNegativeSign()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var saida = TransactionSituationEntityFaker.Create().Generate();
        saida.Id = (int)EnumTransactionSituation.SAIDA;
        saida.Name = EnumTransactionSituation.SAIDA.GetDescription();
        saida.Active = true;
        origin.TransactionSituation.Add(saida);

        var tx = TransactionEntityFaker.Create().Generate();
        tx.UserId = user.Id;
        tx.Amount = -100m;
        tx.TransactionSituationId = saida.Id;
        origin.Transaction.Add(tx);
        await origin.SaveChangesAsync();

        var request = new PatchPaymentTransactionRequestBuilder()
            .WithEmail(user.Email)
            .WithId(tx.Id)
            .WithNoFields()
            .WithAmount(275.80m);
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        result.Should().BeOfType<OkObjectResult>();
        var updated = await origin.Transaction.AsNoTracking().FirstOrDefaultAsync(x => x.Id == tx.Id);
        updated.Should().NotBeNull();
        updated!.Amount.Should().Be(-275.80m);
        updated.Name.Should().Be(tx.Name);
        LogTestResult(nameof(PatchPaymentTransaction_UpdateAmountOnSaida_AppliesNegativeSign), result, passed: true);
    }

    [Fact(DisplayName = "PatchPaymentTransaction Clearing Card With Zero Sets Card Null And Preserves Existing Scheduler")]
    public async Task PatchPaymentTransaction_ClearCardWithZero_SetsCardNullAndPreservesScheduler()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var tx = TransactionEntityFaker.Create().Generate();
        tx.UserId = user.Id;
        tx.CardId = 5;
        tx.SchedulerId = (int)EnumSchedulerType.QUINZENAL;
        origin.Transaction.Add(tx);
        await origin.SaveChangesAsync();

        var request = new PatchPaymentTransactionRequestBuilder()
            .WithEmail(user.Email)
            .WithId(tx.Id)
            .WithNoFields()
            .WithCard(0);
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        result.Should().BeOfType<OkObjectResult>();
        var updated = await origin.Transaction.AsNoTracking().FirstOrDefaultAsync(x => x.Id == tx.Id);
        updated.Should().NotBeNull();
        updated!.CardId.Should().BeNull();
        updated.SchedulerId.Should().Be((int)EnumSchedulerType.QUINZENAL);
        updated.Name.Should().Be(tx.Name);
        LogTestResult(nameof(PatchPaymentTransaction_ClearCardWithZero_SetsCardNullAndPreservesScheduler), result, passed: true);
    }

    [Fact(DisplayName = "PatchPaymentTransaction Full Update Resolves Compatible Bank And Card By UserBankCardId")]
    public async Task PatchPaymentTransaction_FullUpdate_ResolvesReferencesAndReturnsOk()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var userBank = UserBankEntityFaker.Create().Generate();
        userBank.Id = 30;
        userBank.UserId = user.Id;
        userBank.BankId = 7;
        userBank.Active = true;
        origin.UserBank.Add(userBank);

        var userCard = UserBankCardEntityFaker.Create().Generate();
        userCard.Id = 40;
        userCard.CardId = 77;
        userCard.BankId = 7;
        userCard.UserId = user.Id;
        userCard.Active = true;

        var secondCardSameBank = UserBankCardEntityFaker.Create().Generate();
        secondCardSameBank.Id = 41;
        secondCardSameBank.CardId = 78;
        secondCardSameBank.BankId = 7;
        secondCardSameBank.UserId = user.Id;
        secondCardSameBank.Active = true;
        origin.UserBankCard.AddRange(userCard, secondCardSameBank);

        var txType = TransactionTypeEntityFaker.Create().Generate();
        txType.Id = 2;
        txType.Active = true;
        origin.TransactionType.Add(txType);

        var txStatus = TransactionStatusEntityFaker.Create().Generate();
        txStatus.Id = 3;
        txStatus.Active = true;
        origin.TransactionStatus.Add(txStatus);

        var scheduler = SchedulerTypeEntityFaker.Create().Generate();
        scheduler.Id = 4;
        scheduler.Active = true;
        origin.SchedulerType.Add(scheduler);

        var category = CategoryEntityFaker.Create().Generate();
        category.Id = 50;
        category.UserId = user.Id;
        category.Name = "Lazer";
        category.Active = true;
        origin.Category.Add(category);

        var saida = TransactionSituationEntityFaker.Create().Generate();
        saida.Id = (int)EnumTransactionSituation.SAIDA;
        saida.Name = EnumTransactionSituation.SAIDA.GetDescription();
        saida.Active = true;
        origin.TransactionSituation.Add(saida);

        var tx = TransactionEntityFaker.Create().Generate();
        tx.UserId = user.Id;
        tx.BankId = 999;
        tx.CardId = null;
        tx.Amount = 50m;
        origin.Transaction.Add(tx);
        await origin.SaveChangesAsync();

        var newPayDate = new DateTime(2026, 11, 20, 14, 30, 0);
        var request = new PatchPaymentTransactionRequestBuilder()
            .WithEmail(user.Email)
            .WithId(tx.Id)
            .WithName("  Cinema  ")
            .WithDescription("Ingresso IMAX")
            .WithTransactionStatus((EnumTransactionStatus)txStatus.Id)
            .WithTransactionSituation((EnumTransactionSituation)saida.Id)
            .WithTransactionType((EnumTransactionType)txType.Id)
            .WithCategoryName("Lazer")
            .WithPayDate(newPayDate)
            .WithAmount(89.90m)
            .WithBank(userBank.BankId)
            .WithCard(userCard.Id)
            .WithScheduler((EnumSchedulerType)scheduler.Id);
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var apiSuccess = okResult.Value.Should().BeOfType<ResponseApiSucess>().Subject;
        var payload = apiSuccess.Data.Should().BeOfType<PatchPaymentTransactionResponse>().Subject;
        payload.Code.Should().Be((int)EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_200_UPDATED);

        var updated = await origin.Transaction.AsNoTracking().FirstOrDefaultAsync(x => x.Id == tx.Id);
        updated.Should().NotBeNull();
        updated!.Name.Should().Be("Cinema");
        updated.Description.Should().Be("Ingresso IMAX");
        updated.TransactionStatusId.Should().Be(txStatus.Id);
        updated.TransactionSituationId.Should().Be(saida.Id);
        updated.TransactionTypeId.Should().Be(txType.Id);
        updated.CategorieId.Should().Be(category.Id);
        updated.PayDate.Should().Be(newPayDate);
        updated.Amount.Should().Be(-89.90m);
        updated.BankId.Should().Be(userBank.Id);
        updated.CardId.Should().Be(userCard.Id);
        updated.SchedulerId.Should().Be(scheduler.Id);

        // Switch only the card to another active card belonging to the same effective bank
        var switchCardRequest = new PatchPaymentTransactionRequestBuilder()
            .WithEmail(user.Email)
            .WithId(tx.Id)
            .WithNoFields()
            .WithCard(secondCardSameBank.Id);
        var switchCardResult = await service.PatchPaymentTransaction(switchCardRequest);
        switchCardResult.Should().BeOfType<OkObjectResult>();

        var updatedAfterCardSwitch = await origin.Transaction.AsNoTracking().FirstOrDefaultAsync(x => x.Id == tx.Id);
        updatedAfterCardSwitch.Should().NotBeNull();
        updatedAfterCardSwitch!.BankId.Should().Be(userBank.Id);
        updatedAfterCardSwitch.CardId.Should().Be(secondCardSameBank.Id);
        updatedAfterCardSwitch.Name.Should().Be("Cinema");

        LogTestResult(nameof(PatchPaymentTransaction_FullUpdate_ResolvesReferencesAndReturnsOk), result, passed: true);
    }

    [Fact(DisplayName = "PatchPaymentTransaction Changing Bank And Clearing Card With Zero Updates Bank And Clears Card")]
    public async Task PatchPaymentTransaction_ChangeBankAndClearCardWithZero_UpdatesBankAndClearsCard()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var userBankA = UserBankEntityFaker.Create().Generate();
        userBankA.Id = 30;
        userBankA.UserId = user.Id;
        userBankA.BankId = 7;
        userBankA.Active = true;

        var userBankB = UserBankEntityFaker.Create().Generate();
        userBankB.Id = 31;
        userBankB.UserId = user.Id;
        userBankB.BankId = 8;
        userBankB.Active = true;
        origin.UserBank.AddRange(userBankA, userBankB);

        var cardBankA = UserBankCardEntityFaker.Create().Generate();
        cardBankA.Id = 40;
        cardBankA.CardId = 77;
        cardBankA.BankId = 7;
        cardBankA.UserId = user.Id;
        cardBankA.Active = true;
        origin.UserBankCard.Add(cardBankA);

        var tx = TransactionEntityFaker.Create().Generate();
        tx.UserId = user.Id;
        tx.BankId = userBankA.Id;
        tx.CardId = cardBankA.Id;
        origin.Transaction.Add(tx);
        await origin.SaveChangesAsync();

        var request = new PatchPaymentTransactionRequestBuilder()
            .WithEmail(user.Email)
            .WithId(tx.Id)
            .WithNoFields()
            .WithBank(userBankB.BankId)
            .WithCard(0);
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var apiSuccess = okResult.Value.Should().BeOfType<ResponseApiSucess>().Subject;
        var payload = apiSuccess.Data.Should().BeOfType<PatchPaymentTransactionResponse>().Subject;
        payload.Code.Should().Be((int)EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_200_UPDATED);

        var updated = await origin.Transaction.AsNoTracking().FirstAsync(x => x.Id == tx.Id);
        updated.BankId.Should().Be(userBankB.Id);
        updated.CardId.Should().BeNull();
        LogTestResult(nameof(PatchPaymentTransaction_ChangeBankAndClearCardWithZero_UpdatesBankAndClearsCard), result, passed: true);
    }

    [Fact(DisplayName = "PatchPaymentTransaction Changing Only Bank When Existing Card Belongs To Same Bank Returns Ok")]
    public async Task PatchPaymentTransaction_ChangeOnlyBankWithCompatibleExistingCard_ReturnsOk()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var userBank = UserBankEntityFaker.Create().Generate();
        userBank.Id = 30;
        userBank.UserId = user.Id;
        userBank.BankId = 7;
        userBank.Active = true;
        origin.UserBank.Add(userBank);

        var userCard = UserBankCardEntityFaker.Create().Generate();
        userCard.Id = 40;
        userCard.CardId = 77;
        userCard.BankId = 7;
        userCard.UserId = user.Id;
        userCard.Active = true;
        origin.UserBankCard.Add(userCard);

        var tx = TransactionEntityFaker.Create().Generate();
        tx.UserId = user.Id;
        tx.BankId = userBank.Id;
        tx.CardId = userCard.Id;
        origin.Transaction.Add(tx);
        await origin.SaveChangesAsync();

        var request = new PatchPaymentTransactionRequestBuilder()
            .WithEmail(user.Email)
            .WithId(tx.Id)
            .WithNoFields()
            .WithBank(userBank.BankId);
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var apiSuccess = okResult.Value.Should().BeOfType<ResponseApiSucess>().Subject;
        var payload = apiSuccess.Data.Should().BeOfType<PatchPaymentTransactionResponse>().Subject;
        payload.Code.Should().Be((int)EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_200_UPDATED);

        var updated = await origin.Transaction.AsNoTracking().FirstAsync(x => x.Id == tx.Id);
        updated.BankId.Should().Be(userBank.Id);
        updated.CardId.Should().Be(userCard.Id);
        LogTestResult(nameof(PatchPaymentTransaction_ChangeOnlyBankWithCompatibleExistingCard_ReturnsOk), result, passed: true);
    }

    [Fact(DisplayName = "PatchPaymentTransaction When Name Is Null Preserves Original Name And Returns Ok")]
    public async Task PatchPaymentTransaction_WhenNameIsNull_PreservesOriginalNameAndReturnsOk()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var tx = TransactionEntityFaker.Create().Generate();
        tx.UserId = user.Id;
        tx.Name = "Conta de Luz";
        tx.Description = "Descricao Original";
        tx.Amount = -150.00m;
        origin.Transaction.Add(tx);
        await origin.SaveChangesAsync();

        var request = new PatchPaymentTransactionRequestBuilder()
            .WithNoFields()
            .WithEmail(user.Email)
            .WithId(tx.Id)
            .WithDescription("Vencimento ajustado");
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var apiSuccess = okResult.Value.Should().BeOfType<ResponseApiSucess>().Subject;
        var payload = apiSuccess.Data.Should().BeOfType<PatchPaymentTransactionResponse>().Subject;
        payload.Code.Should().Be((int)EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_200_UPDATED);

        var updated = await origin.Transaction.AsNoTracking().FirstOrDefaultAsync(x => x.Id == tx.Id);
        updated.Should().NotBeNull();
        updated!.Name.Should().Be("Conta de Luz");
        updated.Description.Should().Be("Vencimento ajustado");
        updated.Amount.Should().Be(-150.00m);
        LogTestResult(nameof(PatchPaymentTransaction_WhenNameIsNull_PreservesOriginalNameAndReturnsOk), result, passed: true);
    }

    [Fact(DisplayName = "PatchPaymentTransaction Clearing Only Scheduler With Default (0) Sets SchedulerId Null")]
    public async Task PatchPaymentTransaction_ClearSchedulerWithDefault_SetsSchedulerNullAndReturnsOk()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var tx = TransactionEntityFaker.Create().Generate();
        tx.UserId = user.Id;
        tx.Name = "Assinatura Streaming";
        tx.CardId = 5;
        tx.SchedulerId = (int)EnumSchedulerType.MENSAL;
        origin.Transaction.Add(tx);
        await origin.SaveChangesAsync();

        var request = new PatchPaymentTransactionRequestBuilder()
            .WithNoFields()
            .WithEmail(user.Email)
            .WithId(tx.Id)
            .WithScheduler(EnumSchedulerType.DEFAULT);
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var apiSuccess = okResult.Value.Should().BeOfType<ResponseApiSucess>().Subject;
        var payload = apiSuccess.Data.Should().BeOfType<PatchPaymentTransactionResponse>().Subject;
        payload.Code.Should().Be((int)EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_200_UPDATED);

        var updated = await origin.Transaction.AsNoTracking().FirstOrDefaultAsync(x => x.Id == tx.Id);
        updated.Should().NotBeNull();
        updated!.SchedulerId.Should().BeNull();
        updated.CardId.Should().Be(5);
        updated.Name.Should().Be("Assinatura Streaming");
        LogTestResult(nameof(PatchPaymentTransaction_ClearSchedulerWithDefault_SetsSchedulerNullAndReturnsOk), result, passed: true);
    }
    #endregion
}
