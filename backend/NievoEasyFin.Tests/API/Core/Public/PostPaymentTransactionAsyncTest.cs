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

public class PostPaymentTransactionAsyncTest : AccountsServiceTestBase
{
    public PostPaymentTransactionAsyncTest(ITestOutputHelper output) : base(output) { }

    #region BadRequest Errors

    [Fact(DisplayName = "PostPaymentTransaction When Email Is Empty Returns BadRequest")]
    public async Task PostPaymentTransaction_WhenEmailIsEmpty_ReturnsBadRequest()
    {
        // Arrange
        var request = new PostPaymentTransactionRequestBuilder().WithEmail("");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        // Act
        var result = await service.PostPaymentTransaction(request);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequest = (BadRequestObjectResult)result;
        var response = (ResponseApiError)badRequest.Value!;
        response.Messages.Should().Contain(e => e.Contains("must not be empty."));
        LogTestResult(nameof(PostPaymentTransaction_WhenEmailIsEmpty_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PostPaymentTransaction When Email Is Invalid Returns BadRequest")]
    public async Task PostPaymentTransaction_WhenEmailIsInvalid_ReturnsBadRequest()
    {
        // Arrange
        var request = new PostPaymentTransactionRequestBuilder().WithEmail("invalid-email");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        // Act
        var result = await service.PostPaymentTransaction(request);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequest = (BadRequestObjectResult)result;
        var response = (ResponseApiError)badRequest.Value!;
        response.Messages.Should().Contain(e => e.Contains("is not a valid email address."));
        LogTestResult(nameof(PostPaymentTransaction_WhenEmailIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PostPaymentTransaction When Card Is Invalid Returns BadRequest")]
    public async Task PostPaymentTransaction_WhenCardIsInvalid_ReturnsBadRequest()
    {
        // Arrange
        var request = new PostPaymentTransactionRequestBuilder().WithCard(-1);
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        // Act
        var result = await service.PostPaymentTransaction(request);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequest = (BadRequestObjectResult)result;
        var response = (ResponseApiError)badRequest.Value!;
        response.Messages.Should().Contain(e => e.Contains("'Card' must be greater than or equal to '0'."));
        LogTestResult(nameof(PostPaymentTransaction_WhenCardIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PostPaymentTransaction When Bank Is Invalid Returns BadRequest")]
    public async Task PostPaymentTransaction_WhenBankIsInvalid_ReturnsBadRequest()
    {
        // Arrange
        var request = new PostPaymentTransactionRequestBuilder().WithBank(-1);
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        // Act
        var result = await service.PostPaymentTransaction(request);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequest = (BadRequestObjectResult)result;
        var response = (ResponseApiError)badRequest.Value!;
        response.Messages.Should().Contain(e => e.Contains("'Bank' must be greater than or equal to '0'."));
        LogTestResult(nameof(PostPaymentTransaction_WhenBankIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PostPaymentTransaction When TransactionStatus Is Invalid Returns BadRequest")]
    public async Task PostPaymentTransaction_WhenTransactionStatusIsInvalid_ReturnsBadRequest()
    {
        // Arrange
        var request = new PostPaymentTransactionRequestBuilder().WithTransactionStatus((EnumTransactionStatus)0);
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        // Act
        var result = await service.PostPaymentTransaction(request);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequest = (BadRequestObjectResult)result;
        var response = (ResponseApiError)badRequest.Value!;
        response.Messages.Should().Contain(e => e.Contains("'Transaction Status' must be greater than '0'."));
        LogTestResult(nameof(PostPaymentTransaction_WhenTransactionStatusIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PostPaymentTransaction When Amount Is Invalid Returns BadRequest")]
    public async Task PostPaymentTransaction_WhenAmountIsInvalid_ReturnsBadRequest()
    {
        // Arrange
        var request = new PostPaymentTransactionRequestBuilder().WithAmount(0m);
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        // Act
        var result = await service.PostPaymentTransaction(request);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequest = (BadRequestObjectResult)result;
        var response = (ResponseApiError)badRequest.Value!;
        response.Messages.Should().Contain(e => e.Contains("'Amount' must be greater than '0.00'."));
        LogTestResult(nameof(PostPaymentTransaction_WhenAmountIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PostPaymentTransaction When TransactionType Is Invalid Returns BadRequest")]
    public async Task PostPaymentTransaction_WhenTransactionTypeIsInvalid_ReturnsBadRequest()
    {
        // Arrange
        var request = new PostPaymentTransactionRequestBuilder().WithTransactionType((EnumTransactionType)0);
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        // Act
        var result = await service.PostPaymentTransaction(request);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequest = (BadRequestObjectResult)result;
        var response = (ResponseApiError)badRequest.Value!;
        response.Messages.Should().Contain(e => e.Contains("'Transaction Type' must be greater than '0'."));
        LogTestResult(nameof(PostPaymentTransaction_WhenTransactionTypeIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PostPaymentTransaction When Scheduler Is Invalid Returns BadRequest")]
    public async Task PostPaymentTransaction_WhenSchedulerIsInvalid_ReturnsBadRequest()
    {
        // Arrange
        var request = new PostPaymentTransactionRequestBuilder().WithScheduler((EnumSchedulerType)(-1));
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        // Act
        var result = await service.PostPaymentTransaction(request);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequest = (BadRequestObjectResult)result;
        var response = (ResponseApiError)badRequest.Value!;
        response.Messages.Should().Contain(EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_SCHEDULER.GetDescription());
        LogTestResult(nameof(PostPaymentTransaction_WhenSchedulerIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PostPaymentTransaction When TransactionSituation Is Invalid Returns BadRequest")]
    public async Task PostPaymentTransaction_WhenTransactionSituationIsInvalid_ReturnsBadRequest()
    {
        // Arrange
        var request = new PostPaymentTransactionRequestBuilder().WithTransactionSituation((EnumTransactionSituation)0);
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        // Act
        var result = await service.PostPaymentTransaction(request);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequest = (BadRequestObjectResult)result;
        var response = (ResponseApiError)badRequest.Value!;
        response.Messages.Should().Contain(e => e.Contains("'Transaction Situation' must be greater than or equal to '1'."));
        LogTestResult(nameof(PostPaymentTransaction_WhenTransactionSituationIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PostPaymentTransaction When Description Is Null Returns BadRequest")]
    public async Task PostPaymentTransaction_WhenDescriptionIsNull_ReturnsBadRequest()
    {
        // Arrange
        var request = new PostPaymentTransactionRequestBuilder().WithDescription(null!);
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        // Act
        var result = await service.PostPaymentTransaction(request);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequest = (BadRequestObjectResult)result;
        var response = (ResponseApiError)badRequest.Value!;
        response.Messages.Should().Contain(e => e.Contains("'Description' must not be empty."));
        LogTestResult(nameof(PostPaymentTransaction_WhenDescriptionIsNull_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PostPaymentTransaction When Description Is Empty Returns BadRequest")]
    public async Task PostPaymentTransaction_WhenDescriptionIsEmpty_ReturnsBadRequest()
    {
        // Arrange
        var request = new PostPaymentTransactionRequestBuilder().WithDescription("");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        // Act
        var result = await service.PostPaymentTransaction(request);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequest = (BadRequestObjectResult)result;
        var response = (ResponseApiError)badRequest.Value!;
        response.Messages.Should().Contain(e => e.Contains("'Description' must not be empty."));
        LogTestResult(nameof(PostPaymentTransaction_WhenDescriptionIsEmpty_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PostPaymentTransaction When Name Is Null Returns BadRequest")]
    public async Task PostPaymentTransaction_WhenNameIsNull_ReturnsBadRequest()
    {
        // Arrange
        var request = new PostPaymentTransactionRequestBuilder().WithName(null!);
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        // Act
        var result = await service.PostPaymentTransaction(request);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequest = (BadRequestObjectResult)result;
        var response = (ResponseApiError)badRequest.Value!;
        response.Messages.Should().Contain(e => e.Contains("'Name' must not be empty."));
        LogTestResult(nameof(PostPaymentTransaction_WhenNameIsNull_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PostPaymentTransaction When Name Is Empty Returns BadRequest")]
    public async Task PostPaymentTransaction_WhenNameIsEmpty_ReturnsBadRequest()
    {
        // Arrange
        var request = new PostPaymentTransactionRequestBuilder().WithName("");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        // Act
        var result = await service.PostPaymentTransaction(request);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequest = (BadRequestObjectResult)result;
        var response = (ResponseApiError)badRequest.Value!;
        response.Messages.Should().Contain(e => e.Contains("'Name' must not be empty."));
        LogTestResult(nameof(PostPaymentTransaction_WhenNameIsEmpty_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PostPaymentTransaction When CategoryName Is Null Returns BadRequest")]
    public async Task PostPaymentTransaction_WhenCategoryNameIsNull_ReturnsBadRequest()
    {
        // Arrange
        var request = new PostPaymentTransactionRequestBuilder().WithCategoryName(null!);
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        // Act
        var result = await service.PostPaymentTransaction(request);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequest = (BadRequestObjectResult)result;
        var response = (ResponseApiError)badRequest.Value!;
        response.Messages.Should().Contain(e => e.Contains("'Category Name' must not be empty."));
        LogTestResult(nameof(PostPaymentTransaction_WhenCategoryNameIsNull_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PostPaymentTransaction When CategoryName Is Empty Returns BadRequest")]
    public async Task PostPaymentTransaction_WhenCategoryNameIsEmpty_ReturnsBadRequest()
    {
        // Arrange
        var request = new PostPaymentTransactionRequestBuilder().WithCategoryName("");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        // Act
        var result = await service.PostPaymentTransaction(request);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequest = (BadRequestObjectResult)result;
        var response = (ResponseApiError)badRequest.Value!;
        response.Messages.Should().Contain(e => e.Contains("'Category Name' must not be empty."));
        LogTestResult(nameof(PostPaymentTransaction_WhenCategoryNameIsEmpty_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PostPaymentTransaction When PayDate Is Invalid Returns BadRequest")]
    public async Task PostPaymentTransaction_WhenPayDateIsInvalid_ReturnsBadRequest()
    {
        // Arrange
        var request = new PostPaymentTransactionRequestBuilder().WithPayDate(new DateTime(1899, 12, 31));
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        // Act
        var result = await service.PostPaymentTransaction(request);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequest = (BadRequestObjectResult)result;
        var response = (ResponseApiError)badRequest.Value!;
        response.Messages.Should().Contain(e => e.Contains("'Pay Date' must be greater than"));
        LogTestResult(nameof(PostPaymentTransaction_WhenPayDateIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    #endregion

    #region NotFound Errors

    [Fact(DisplayName = "PostPaymentTransaction When User Not Found Returns NotFound")]
    public async Task PostPaymentTransaction_WhenUserNotFound_ReturnsNotFound()
    {
        // Arrange
        var request = new PostPaymentTransactionRequestBuilder().WithScheduler(EnumSchedulerType.DIARIO);
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        // Act
        var result = await service.PostPaymentTransaction(request);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
        var notFound = (NotFoundObjectResult)result;
        var response = (ResponseApiError)notFound.Value!;
        response.Messages.Should().Contain(EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_NOT_FOUND.GetDescription());
        LogTestResult(nameof(PostPaymentTransaction_WhenUserNotFound_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "PostPaymentTransaction When Bank Not Found Returns NotFound")]
    public async Task PostPaymentTransaction_WhenBankNotFound_ReturnsNotFound()
    {
        // Arrange
        var request = new PostPaymentTransactionRequestBuilder();
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var existingUser = UserEntityFaker.Create().Generate();
        existingUser.Email = request.GetEmail()!;
        authOrigin.Users.Add(existingUser);
        await authOrigin.SaveChangesAsync();

        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        // Act
        var result = await service.PostPaymentTransaction(request);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
        var notFound = (NotFoundObjectResult)result;
        var response = (ResponseApiError)notFound.Value!;
        response.Messages.Should().Contain(EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_404_BANK_NOT_FOUND.GetDescription());
        LogTestResult(nameof(PostPaymentTransaction_WhenBankNotFound_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "PostPaymentTransaction When Card Not Found Returns NotFound")]
    public async Task PostPaymentTransaction_WhenCardNotFound_ReturnsNotFound()
    {
        // Arrange
        var request = new PostPaymentTransactionRequestBuilder().WithCard(999).WithScheduler(EnumSchedulerType.DIARIO);
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var existingUser = UserEntityFaker.Create().Generate();
        existingUser.Email = request.GetEmail()!;
        authOrigin.Users.Add(existingUser);
        await authOrigin.SaveChangesAsync();

        var userBank = UserBankEntityFaker.Create().Generate();
        userBank.Id = request.Bank + 100;
        userBank.UserId = existingUser.Id;
        userBank.BankId = request.Bank;
        origin.UserBank.Add(userBank);
        await origin.SaveChangesAsync();

        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        // Act
        var result = await service.PostPaymentTransaction(request);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
        var notFound = (NotFoundObjectResult)result;
        var response = (ResponseApiError)notFound.Value!;
        response.Messages.Should().Contain(EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND.GetDescription());
        LogTestResult(nameof(PostPaymentTransaction_WhenCardNotFound_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "PostPaymentTransaction When Card Matches Only Catalog CardId And Not UserBankCardId Returns NotFound")]
    public async Task PostPaymentTransaction_WhenCardMatchesOnlyCatalogCardId_ReturnsNotFound()
    {
        // Arrange
        var request = new PostPaymentTransactionRequestBuilder()
            .WithBank(10)
            .WithCard(15);
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var existingUser = UserEntityFaker.Create().Generate();
        existingUser.Email = request.GetEmail()!;
        authOrigin.Users.Add(existingUser);
        await authOrigin.SaveChangesAsync();

        var userBank = UserBankEntityFaker.Create().Generate();
        userBank.Id = 110;
        userBank.UserId = existingUser.Id;
        userBank.BankId = 10;
        origin.UserBank.Add(userBank);

        var userBankCard = UserBankCardEntityFaker.Create().Generate();
        userBankCard.Id = 77;
        userBankCard.CardId = 15;
        userBankCard.UserId = existingUser.Id;
        userBankCard.BankId = 10;
        userBankCard.Active = true;
        origin.UserBankCard.Add(userBankCard);
        await origin.SaveChangesAsync();

        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        // Act
        var result = await service.PostPaymentTransaction(request);

        // Assert
        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND.GetDescription());
        (await origin.Transaction.AsNoTracking().CountAsync()).Should().Be(0);
        LogTestResult(nameof(PostPaymentTransaction_WhenCardMatchesOnlyCatalogCardId_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "PostPaymentTransaction When Card Belongs To Another Bank Returns NotFound")]
    public async Task PostPaymentTransaction_WhenCardBelongsToAnotherBank_ReturnsNotFound()
    {
        // Arrange
        var request = new PostPaymentTransactionRequestBuilder()
            .WithBank(10)
            .WithCard(25);
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var existingUser = UserEntityFaker.Create().Generate();
        existingUser.Email = request.GetEmail()!;
        authOrigin.Users.Add(existingUser);
        await authOrigin.SaveChangesAsync();

        var userBank = UserBankEntityFaker.Create().Generate();
        userBank.Id = 50;
        userBank.UserId = existingUser.Id;
        userBank.BankId = 10;
        userBank.Active = true;
        origin.UserBank.Add(userBank);

        var cardFromAnotherBank = UserBankCardEntityFaker.Create().Generate();
        cardFromAnotherBank.Id = 25;
        cardFromAnotherBank.CardId = 99;
        cardFromAnotherBank.UserId = existingUser.Id;
        cardFromAnotherBank.BankId = 20;
        cardFromAnotherBank.Active = true;
        origin.UserBankCard.Add(cardFromAnotherBank);
        await origin.SaveChangesAsync();

        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        // Act
        var result = await service.PostPaymentTransaction(request);

        // Assert
        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND_FOR_THIS_BANK.GetDescription());
        (await origin.Transaction.AsNoTracking().CountAsync()).Should().Be(0);
        LogTestResult(nameof(PostPaymentTransaction_WhenCardBelongsToAnotherBank_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "PostPaymentTransaction When TransactionType Not Found Returns NotFound")]
    public async Task PostPaymentTransaction_WhenTransactionTypeNotFound_ReturnsNotFound()
    {
        // Arrange
        var request = new PostPaymentTransactionRequestBuilder();
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var existingUser = UserEntityFaker.Create().Generate();
        existingUser.Email = request.GetEmail()!;
        authOrigin.Users.Add(existingUser);
        await authOrigin.SaveChangesAsync();

        var userBank = UserBankEntityFaker.Create().Generate();
        userBank.Id = request.Bank + 100;
        userBank.UserId = existingUser.Id;
        userBank.BankId = request.Bank;
        origin.UserBank.Add(userBank);

        var userBankCard = UserBankCardEntityFaker.Create().Generate();
        userBankCard.Id = request.Card;
        userBankCard.UserId = existingUser.Id;
        userBankCard.CardId = request.Card + 50;
        userBankCard.BankId = request.Bank;
        origin.UserBankCard.Add(userBankCard);

        await origin.SaveChangesAsync();

        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        // Act
        var result = await service.PostPaymentTransaction(request);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
        var notFound = (NotFoundObjectResult)result;
        var response = (ResponseApiError)notFound.Value!;
        response.Messages.Should().Contain(EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_404_TRANSACTION_TYPE_NOT_FOUND.GetDescription());
        LogTestResult(nameof(PostPaymentTransaction_WhenTransactionTypeNotFound_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "PostPaymentTransaction When TransactionStatus Not Found Returns NotFound")]
    public async Task PostPaymentTransaction_WhenTransactionStatusNotFound_ReturnsNotFound()
    {
        // Arrange
        var request = new PostPaymentTransactionRequestBuilder();
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var existingUser = UserEntityFaker.Create().Generate();
        existingUser.Email = request.GetEmail()!;
        authOrigin.Users.Add(existingUser);
        await authOrigin.SaveChangesAsync();

        var userBank = UserBankEntityFaker.Create().Generate();
        userBank.Id = request.Bank + 100;
        userBank.UserId = existingUser.Id;
        userBank.BankId = request.Bank;
        origin.UserBank.Add(userBank);

        var userBankCard = UserBankCardEntityFaker.Create().Generate();
        userBankCard.Id = request.Card;
        userBankCard.UserId = existingUser.Id;
        userBankCard.CardId = request.Card + 50;
        userBankCard.BankId = request.Bank;
        origin.UserBankCard.Add(userBankCard);

        var transactionType = TransactionTypeEntityFaker.Create().Generate();
        transactionType.Id = (int)request.TransactionType;
        origin.TransactionType.Add(transactionType);

        await origin.SaveChangesAsync();

        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        // Act
        var result = await service.PostPaymentTransaction(request);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
        var notFound = (NotFoundObjectResult)result;
        var response = (ResponseApiError)notFound.Value!;
        response.Messages.Should().Contain(EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_404_TRANSACTION_STATUS_NOT_FOUND.GetDescription());
        LogTestResult(nameof(PostPaymentTransaction_WhenTransactionStatusNotFound_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "PostPaymentTransaction When Scheduler Not Found Returns NotFound")]
    public async Task PostPaymentTransaction_WhenSchedulerNotFound_ReturnsNotFound()
    {
        // Arrange
        var request = new PostPaymentTransactionRequestBuilder().WithScheduler((EnumSchedulerType)999);
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var existingUser = UserEntityFaker.Create().Generate();
        existingUser.Email = request.GetEmail()!;
        authOrigin.Users.Add(existingUser);
        await authOrigin.SaveChangesAsync();

        var userBank = UserBankEntityFaker.Create().Generate();
        userBank.Id = request.Bank + 100;
        userBank.UserId = existingUser.Id;
        userBank.BankId = request.Bank;
        origin.UserBank.Add(userBank);

        var userBankCard = UserBankCardEntityFaker.Create().Generate();
        userBankCard.Id = request.Card;
        userBankCard.UserId = existingUser.Id;
        userBankCard.CardId = request.Card + 50;
        userBankCard.BankId = request.Bank;
        origin.UserBankCard.Add(userBankCard);

        var transactionType = TransactionTypeEntityFaker.Create().Generate();
        transactionType.Id = (int)request.TransactionType;
        origin.TransactionType.Add(transactionType);

        var transactionStatus = TransactionStatusEntityFaker.Create().Generate();
        transactionStatus.Id = (int)request.TransactionStatus;
        origin.TransactionStatus.Add(transactionStatus);

        await origin.SaveChangesAsync();

        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        // Act
        var result = await service.PostPaymentTransaction(request);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
        var notFound = (NotFoundObjectResult)result;
        var response = (ResponseApiError)notFound.Value!;
        response.Messages.Should().Contain(EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_404_SCHEDULER_NOT_FOUND.GetDescription());
        LogTestResult(nameof(PostPaymentTransaction_WhenSchedulerNotFound_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "PostPaymentTransaction When Category Not Found Returns NotFound")]
    public async Task PostPaymentTransaction_WhenCategoryNotFound_ReturnsNotFound()
    {
        // Arrange
        var request = new PostPaymentTransactionRequestBuilder();
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var existingUser = UserEntityFaker.Create().Generate();
        existingUser.Email = request.GetEmail()!;
        authOrigin.Users.Add(existingUser);
        await authOrigin.SaveChangesAsync();

        var userBank = UserBankEntityFaker.Create().Generate();
        userBank.Id = request.Bank + 100;
        userBank.UserId = existingUser.Id;
        userBank.BankId = request.Bank;
        origin.UserBank.Add(userBank);

        var userBankCard = UserBankCardEntityFaker.Create().Generate();
        userBankCard.Id = request.Card;
        userBankCard.UserId = existingUser.Id;
        userBankCard.CardId = request.Card + 50;
        userBankCard.BankId = request.Bank;
        origin.UserBankCard.Add(userBankCard);

        var transactionType = TransactionTypeEntityFaker.Create().Generate();
        transactionType.Id = (int)request.TransactionType;
        origin.TransactionType.Add(transactionType);

        var transactionStatus = TransactionStatusEntityFaker.Create().Generate();
        transactionStatus.Id = (int)request.TransactionStatus;
        origin.TransactionStatus.Add(transactionStatus);

        var schedulerType = SchedulerTypeEntityFaker.Create().Generate();
        schedulerType.Id = (int)request.Scheduler!.Value;
        origin.SchedulerType.Add(schedulerType);

        await origin.SaveChangesAsync();

        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        // Act
        var result = await service.PostPaymentTransaction(request);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
        var notFound = (NotFoundObjectResult)result;
        var response = (ResponseApiError)notFound.Value!;
        response.Messages.Should().Contain(EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_404_CATEGORY_NOT_FOUND.GetDescription());
        LogTestResult(nameof(PostPaymentTransaction_WhenCategoryNotFound_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "PostPaymentTransaction When Situation Not Found Returns NotFound")]
    public async Task PostPaymentTransaction_WhenSituationNotFound_ReturnsNotFound()
    {
        // Arrange
        var request = new PostPaymentTransactionRequestBuilder();
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var existingUser = UserEntityFaker.Create().Generate();
        existingUser.Email = request.GetEmail()!;
        authOrigin.Users.Add(existingUser);
        await authOrigin.SaveChangesAsync();

        var userBank = UserBankEntityFaker.Create().Generate();
        userBank.Id = request.Bank + 100;
        userBank.UserId = existingUser.Id;
        userBank.BankId = request.Bank;
        origin.UserBank.Add(userBank);

        var userBankCard = UserBankCardEntityFaker.Create().Generate();
        userBankCard.Id = request.Card;
        userBankCard.UserId = existingUser.Id;
        userBankCard.CardId = request.Card + 50;
        userBankCard.BankId = request.Bank;
        origin.UserBankCard.Add(userBankCard);

        var transactionType = TransactionTypeEntityFaker.Create().Generate();
        transactionType.Id = (int)request.TransactionType;
        origin.TransactionType.Add(transactionType);

        var transactionStatus = TransactionStatusEntityFaker.Create().Generate();
        transactionStatus.Id = (int)request.TransactionStatus;
        origin.TransactionStatus.Add(transactionStatus);

        var schedulerType = SchedulerTypeEntityFaker.Create().Generate();
        schedulerType.Id = (int)request.Scheduler!.Value;
        origin.SchedulerType.Add(schedulerType);

        var category = CategoryEntityFaker.Create().Generate();
        category.UserId = existingUser.Id;
        category.Name = request.CategoryName;
        origin.Category.Add(category);

        await origin.SaveChangesAsync();

        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        // Act
        var result = await service.PostPaymentTransaction(request);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
        var notFound = (NotFoundObjectResult)result;
        var response = (ResponseApiError)notFound.Value!;
        response.Messages.Should().Contain(EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_404_SITUATION_NOT_FOUND.GetDescription());
        LogTestResult(nameof(PostPaymentTransaction_WhenSituationNotFound_ReturnsNotFound), result, passed: true);
    }

    #endregion

    #region Success

    [Fact(DisplayName = "PostPaymentTransaction With Valid Request Including Card And Scheduler Returns Created")]
    public async Task PostPaymentTransaction_WithValidRequest_ReturnsCreated()
    {
        // Arrange
        var request = new PostPaymentTransactionRequestBuilder()
            .WithTransactionSituation(EnumTransactionSituation.ENTRADA);
        var expectedAmount = request.Amount;
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var existingUser = UserEntityFaker.Create().Generate();
        existingUser.Email = request.GetEmail()!;
        authOrigin.Users.Add(existingUser);
        await authOrigin.SaveChangesAsync();

        var userBank = UserBankEntityFaker.Create().Generate();
        userBank.Id = request.Bank + 100;
        userBank.UserId = existingUser.Id;
        userBank.BankId = request.Bank;
        origin.UserBank.Add(userBank);

        var userBankCard = UserBankCardEntityFaker.Create().Generate();
        userBankCard.Id = request.Card;
        userBankCard.UserId = existingUser.Id;
        userBankCard.CardId = request.Card + 50;
        userBankCard.BankId = request.Bank;
        origin.UserBankCard.Add(userBankCard);

        var transactionType = TransactionTypeEntityFaker.Create().Generate();
        transactionType.Id = (int)request.TransactionType;
        origin.TransactionType.Add(transactionType);

        var transactionStatus = TransactionStatusEntityFaker.Create().Generate();
        transactionStatus.Id = (int)request.TransactionStatus;
        origin.TransactionStatus.Add(transactionStatus);

        var schedulerType = SchedulerTypeEntityFaker.Create().Generate();
        schedulerType.Id = (int)request.Scheduler!.Value;
        origin.SchedulerType.Add(schedulerType);

        var category = CategoryEntityFaker.Create().Generate();
        category.UserId = existingUser.Id;
        category.Name = request.CategoryName;
        origin.Category.Add(category);

        var situation = TransactionSituationEntityFaker.Create().Generate();
        situation.Id = (int)EnumTransactionSituation.ENTRADA;
        situation.Name = EnumTransactionSituation.ENTRADA.GetDescription();
        origin.TransactionSituation.Add(situation);

        await origin.SaveChangesAsync();

        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        // Act
        var result = await service.PostPaymentTransaction(request);

        // Assert
        result.Should().BeOfType<ObjectResult>();
        var createdResult = (ObjectResult)result;
        createdResult.StatusCode.Should().Be(201);
        createdResult.Value.Should().BeOfType<ResponseApiSucess>();

        var response = (ResponseApiSucess)createdResult.Value!;
        response.Data.Should().Be(EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_201_SUCESS.GetDescription());

        var transactionInDb = await origin.Transaction.FirstOrDefaultAsync(t => t.Name == request.Name && t.UserId == existingUser.Id);
        transactionInDb.Should().NotBeNull();
        transactionInDb!.Amount.Should().Be(expectedAmount);
        transactionInDb.BankId.Should().Be(userBank.Id);
        transactionInDb.CardId.Should().Be(userBankCard.Id);
        transactionInDb.SchedulerId.Should().Be(schedulerType.Id);
        transactionInDb.TransactionSituationId.Should().Be(situation.Id);

        LogTestResult(nameof(PostPaymentTransaction_WithValidRequest_ReturnsCreated), result, passed: true);
    }

    [Fact(DisplayName = "PostPaymentTransaction When Situation Is Saida Negates Amount And Returns Created")]
    public async Task PostPaymentTransaction_WhenSituationIsSaida_NegatesAmountAndReturnsCreated()
    {
        // Arrange
        var initialAmount = 250.75m;
        var request = new PostPaymentTransactionRequestBuilder()
            .WithAmount(initialAmount)
            .WithTransactionSituation(EnumTransactionSituation.SAIDA);
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var existingUser = UserEntityFaker.Create().Generate();
        existingUser.Email = request.GetEmail()!;
        authOrigin.Users.Add(existingUser);
        await authOrigin.SaveChangesAsync();

        var userBank = UserBankEntityFaker.Create().Generate();
        userBank.Id = request.Bank + 100;
        userBank.UserId = existingUser.Id;
        userBank.BankId = request.Bank;
        origin.UserBank.Add(userBank);

        var userBankCard = UserBankCardEntityFaker.Create().Generate();
        userBankCard.Id = request.Card;
        userBankCard.UserId = existingUser.Id;
        userBankCard.CardId = request.Card + 50;
        userBankCard.BankId = request.Bank;
        origin.UserBankCard.Add(userBankCard);

        var transactionType = TransactionTypeEntityFaker.Create().Generate();
        transactionType.Id = (int)request.TransactionType;
        origin.TransactionType.Add(transactionType);

        var transactionStatus = TransactionStatusEntityFaker.Create().Generate();
        transactionStatus.Id = (int)request.TransactionStatus;
        origin.TransactionStatus.Add(transactionStatus);

        var schedulerType = SchedulerTypeEntityFaker.Create().Generate();
        schedulerType.Id = (int)request.Scheduler!.Value;
        origin.SchedulerType.Add(schedulerType);

        var category = CategoryEntityFaker.Create().Generate();
        category.UserId = existingUser.Id;
        category.Name = request.CategoryName;
        origin.Category.Add(category);

        var situation = TransactionSituationEntityFaker.Create().Generate();
        situation.Id = (int)EnumTransactionSituation.SAIDA;
        situation.Name = EnumTransactionSituation.SAIDA.GetDescription();
        origin.TransactionSituation.Add(situation);

        await origin.SaveChangesAsync();

        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        // Act
        var result = await service.PostPaymentTransaction(request);

        // Assert
        result.Should().BeOfType<ObjectResult>();
        var createdResult = (ObjectResult)result;
        createdResult.StatusCode.Should().Be(201);
        createdResult.Value.Should().BeOfType<ResponseApiSucess>();

        var response = (ResponseApiSucess)createdResult.Value!;
        response.Data.Should().Be(EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_201_SUCESS.GetDescription());

        var transactionInDb = await origin.Transaction.FirstOrDefaultAsync(t => t.Name == request.Name && t.UserId == existingUser.Id);
        transactionInDb.Should().NotBeNull();
        transactionInDb!.Amount.Should().Be(-initialAmount);
        transactionInDb.BankId.Should().Be(userBank.Id);
        transactionInDb.CardId.Should().Be(userBankCard.Id);
        transactionInDb.TransactionSituationId.Should().Be(situation.Id);

        LogTestResult(nameof(PostPaymentTransaction_WhenSituationIsSaida_NegatesAmountAndReturnsCreated), result, passed: true);
    }

    [Fact(DisplayName = "PostPaymentTransaction With Minimum Valid Request Returns Created")]
    public async Task PostPaymentTransaction_WithMinimumValidRequest_ReturnsCreated()
    {
        // Arrange
        var request = new PostPaymentTransactionRequestBuilder()
            .WithCard(0)
            .WithScheduler(null)
            .WithTransactionStatus(EnumTransactionStatus.EFETIVADO)
            .WithTransactionType(EnumTransactionType.PIX)
            .WithTransactionSituation(EnumTransactionSituation.ENTRADA);
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var existingUser = UserEntityFaker.Create().Generate();
        existingUser.Email = request.GetEmail()!;
        authOrigin.Users.Add(existingUser);
        await authOrigin.SaveChangesAsync();

        var userBank = UserBankEntityFaker.Create().Generate();
        userBank.UserId = existingUser.Id;
        userBank.BankId = request.Bank;
        origin.UserBank.Add(userBank);

        var transactionType = TransactionTypeEntityFaker.Create().Generate();
        transactionType.Id = (int)request.TransactionType;
        origin.TransactionType.Add(transactionType);

        var transactionStatus = TransactionStatusEntityFaker.Create().Generate();
        transactionStatus.Id = (int)request.TransactionStatus;
        origin.TransactionStatus.Add(transactionStatus);

        var category = CategoryEntityFaker.Create().Generate();
        category.UserId = existingUser.Id;
        category.Name = request.CategoryName;
        origin.Category.Add(category);

        var situation = TransactionSituationEntityFaker.Create().Generate();
        situation.Id = (int)EnumTransactionSituation.ENTRADA;
        situation.Name = EnumTransactionSituation.ENTRADA.GetDescription();
        origin.TransactionSituation.Add(situation);

        await origin.SaveChangesAsync();

        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        // Act
        var result = await service.PostPaymentTransaction(request);

        // Assert
        result.Should().BeOfType<ObjectResult>();
        var createdResult = (ObjectResult)result;
        createdResult.StatusCode.Should().Be(201);
        createdResult.Value.Should().BeOfType<ResponseApiSucess>();

        var response = (ResponseApiSucess)createdResult.Value!;
        response.Data.Should().Be(EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_201_SUCESS.GetDescription());

        var transactionInDb = await origin.Transaction.FirstOrDefaultAsync(t => t.Name == request.Name && t.UserId == existingUser.Id);
        transactionInDb.Should().NotBeNull();
        transactionInDb!.CardId.Should().BeNull();
        transactionInDb.SchedulerId.Should().BeNull();
        transactionInDb.TransactionSituationId.Should().Be(situation.Id);

        LogTestResult(nameof(PostPaymentTransaction_WithMinimumValidRequest_ReturnsCreated), result, passed: true);
    }

    [Fact(DisplayName = "PostPaymentTransaction When Scheduler Is Default (0) Creates Transaction With Null SchedulerId")]
    public async Task PostPaymentTransaction_WhenSchedulerIsDefault_CreatesTransactionWithNullScheduler()
    {
        // Arrange
        var request = new PostPaymentTransactionRequestBuilder()
            .WithCard(0)
            .WithScheduler(EnumSchedulerType.DEFAULT)
            .WithTransactionStatus(EnumTransactionStatus.EFETIVADO)
            .WithTransactionType(EnumTransactionType.PIX)
            .WithTransactionSituation(EnumTransactionSituation.ENTRADA);
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var existingUser = UserEntityFaker.Create().Generate();
        existingUser.Email = request.GetEmail()!;
        authOrigin.Users.Add(existingUser);
        await authOrigin.SaveChangesAsync();

        var userBank = UserBankEntityFaker.Create().Generate();
        userBank.UserId = existingUser.Id;
        userBank.BankId = request.Bank;
        origin.UserBank.Add(userBank);

        var transactionType = TransactionTypeEntityFaker.Create().Generate();
        transactionType.Id = (int)request.TransactionType;
        origin.TransactionType.Add(transactionType);

        var transactionStatus = TransactionStatusEntityFaker.Create().Generate();
        transactionStatus.Id = (int)request.TransactionStatus;
        origin.TransactionStatus.Add(transactionStatus);

        var category = CategoryEntityFaker.Create().Generate();
        category.UserId = existingUser.Id;
        category.Name = request.CategoryName;
        origin.Category.Add(category);

        var situation = TransactionSituationEntityFaker.Create().Generate();
        situation.Id = (int)EnumTransactionSituation.ENTRADA;
        situation.Name = EnumTransactionSituation.ENTRADA.GetDescription();
        origin.TransactionSituation.Add(situation);

        await origin.SaveChangesAsync();

        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        // Act
        var result = await service.PostPaymentTransaction(request);

        // Assert
        result.Should().BeOfType<ObjectResult>();
        var createdResult = (ObjectResult)result;
        createdResult.StatusCode.Should().Be(201);
        createdResult.Value.Should().BeOfType<ResponseApiSucess>();

        var response = (ResponseApiSucess)createdResult.Value!;
        response.Data.Should().Be(EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_201_SUCESS.GetDescription());

        var transactionInDb = await origin.Transaction.FirstOrDefaultAsync(t => t.Name == request.Name && t.UserId == existingUser.Id);
        transactionInDb.Should().NotBeNull();
        transactionInDb!.CardId.Should().BeNull();
        transactionInDb.SchedulerId.Should().BeNull();
        transactionInDb.TransactionSituationId.Should().Be(situation.Id);

        LogTestResult(nameof(PostPaymentTransaction_WhenSchedulerIsDefault_CreatesTransactionWithNullScheduler), result, passed: true);
    }

    [Fact(DisplayName = "PostPaymentTransaction When UserBank Id Differs From Catalog BankId And Card Belongs To Bank Returns Created")]
    public async Task PostPaymentTransaction_WhenUserBankIdDiffersFromCatalogBankId_CreatesTransactionAndPreservesCatalogTables()
    {
        // Arrange
        DateTime oldTimestamp = new(2025, 1, 15, 10, 0, 0);
        var request = new PostPaymentTransactionRequestBuilder()
            .WithBank(10)
            .WithCard(25)
            .WithAmount(320.40m)
            .WithScheduler(EnumSchedulerType.DEFAULT)
            .WithTransactionStatus(EnumTransactionStatus.EFETIVADO)
            .WithTransactionType(EnumTransactionType.CARTAO_DE_CREDITO)
            .WithTransactionSituation(EnumTransactionSituation.SAIDA);
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var existingUser = UserEntityFaker.Create().Generate();
        existingUser.Email = request.GetEmail()!;
        authOrigin.Users.Add(existingUser);
        await authOrigin.SaveChangesAsync();

        var catalogBank = BankEntityFaker.Create().Generate();
        catalogBank.Id = 10;
        catalogBank.Active = true;
        catalogBank.UpdatedAt = oldTimestamp;
        origin.Bank.Add(catalogBank);

        var catalogCard = BankCardEntityFaker.Create().Generate();
        catalogCard.Id = 300;
        catalogCard.BankId = 10;
        catalogCard.Active = true;
        catalogCard.UpdatedAt = oldTimestamp;
        origin.BankCard.Add(catalogCard);

        var userBank = UserBankEntityFaker.Create().Generate();
        userBank.Id = 150;
        userBank.UserId = existingUser.Id;
        userBank.BankId = 10;
        userBank.Active = true;
        origin.UserBank.Add(userBank);

        var userBankCard = UserBankCardEntityFaker.Create().Generate();
        userBankCard.Id = 25;
        userBankCard.CardId = 300;
        userBankCard.UserId = existingUser.Id;
        userBankCard.BankId = 10;
        userBankCard.Active = true;
        origin.UserBankCard.Add(userBankCard);

        var transactionType = TransactionTypeEntityFaker.Create().Generate();
        transactionType.Id = (int)request.TransactionType;
        origin.TransactionType.Add(transactionType);

        var transactionStatus = TransactionStatusEntityFaker.Create().Generate();
        transactionStatus.Id = (int)request.TransactionStatus;
        origin.TransactionStatus.Add(transactionStatus);

        var category = CategoryEntityFaker.Create().Generate();
        category.UserId = existingUser.Id;
        category.Name = request.CategoryName;
        origin.Category.Add(category);

        var situation = TransactionSituationEntityFaker.Create().Generate();
        situation.Id = (int)EnumTransactionSituation.SAIDA;
        situation.Name = EnumTransactionSituation.SAIDA.GetDescription();
        origin.TransactionSituation.Add(situation);

        await origin.SaveChangesAsync();

        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        // Act
        var result = await service.PostPaymentTransaction(request);

        // Assert
        var createdResult = result.Should().BeOfType<ObjectResult>().Subject;
        createdResult.StatusCode.Should().Be(201);
        var response = createdResult.Value.Should().BeOfType<ResponseApiSucess>().Subject;
        response.Data.Should().Be(EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_201_SUCESS.GetDescription());

        var transactionInDb = await origin.Transaction.AsNoTracking().FirstOrDefaultAsync(t => t.Name == request.Name && t.UserId == existingUser.Id);
        transactionInDb.Should().NotBeNull();
        transactionInDb!.BankId.Should().Be(150);
        transactionInDb.CardId.Should().Be(25);
        transactionInDb.Amount.Should().Be(-320.40m);

        var catalogBankInDb = await origin.Bank.AsNoTracking().FirstAsync(x => x.Id == 10);
        catalogBankInDb.Active.Should().BeTrue();
        catalogBankInDb.UpdatedAt.Should().Be(oldTimestamp);

        var catalogCardInDb = await origin.BankCard.AsNoTracking().FirstAsync(x => x.Id == 300);
        catalogCardInDb.Active.Should().BeTrue();
        catalogCardInDb.UpdatedAt.Should().Be(oldTimestamp);

        LogTestResult(nameof(PostPaymentTransaction_WhenUserBankIdDiffersFromCatalogBankId_CreatesTransactionAndPreservesCatalogTables), result, passed: true);
    }

    #endregion
}
