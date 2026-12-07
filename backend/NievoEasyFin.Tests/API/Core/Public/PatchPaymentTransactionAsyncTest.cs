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

    [Fact(DisplayName = "PatchPaymentTransaction When No Fields Provided Returns BadRequest")]
    public async Task PatchPaymentTransaction_WhenNoFieldsProvided_ReturnsBadRequest()
    {
        var request = new PatchPaymentTransactionRequestBuilder().WithNoFields();
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_NO_FIELDS_TO_UPDATE.GetDescription());
        LogTestResult(nameof(PatchPaymentTransaction_WhenNoFieldsProvided_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PatchPaymentTransaction When TransactionStatus Is Invalid Returns BadRequest")]
    public async Task PatchPaymentTransaction_WhenTransactionStatusIsInvalid_ReturnsBadRequest()
    {
        var request = new PatchPaymentTransactionRequestBuilder().WithNoFields().WithTransactionStatus(0);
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
        var request = new PatchPaymentTransactionRequestBuilder().WithNoFields().WithTransactionSituation(0);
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
        var request = new PatchPaymentTransactionRequestBuilder().WithNoFields().WithTransactionType(0);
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
        var request = new PatchPaymentTransactionRequestBuilder().WithNoFields().WithScheduler(-1);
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

    [Fact(DisplayName = "PatchPaymentTransaction When CategoryName Is Empty Returns BadRequest")]
    public async Task PatchPaymentTransaction_WhenCategoryNameIsEmpty_ReturnsBadRequest()
    {
        var request = new PatchPaymentTransactionRequestBuilder().WithNoFields().WithCategoryName("   ");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_EMPTY_CATEGORY.GetDescription());
        LogTestResult(nameof(PatchPaymentTransaction_WhenCategoryNameIsEmpty_ReturnsBadRequest), result, passed: true);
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
            .WithTransactionType(999);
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
            .WithTransactionStatus(999);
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
            .WithScheduler(999);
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
            .WithTransactionSituation(999);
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
        origin.Transaction.Add(tx);
        await origin.SaveChangesAsync();

        var request = new PatchPaymentTransactionRequestBuilder()
            .WithEmail(user.Email)
            .WithId(tx.Id)
            .WithNoFields()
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
            .WithTransactionSituation(entrada.Id);
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        result.Should().BeOfType<OkObjectResult>();
        var updated = await origin.Transaction.AsNoTracking().FirstOrDefaultAsync(x => x.Id == tx.Id);
        updated.Should().NotBeNull();
        updated!.TransactionSituationId.Should().Be(entrada.Id);
        updated.Amount.Should().Be(350.25m);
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
        LogTestResult(nameof(PatchPaymentTransaction_UpdateAmountOnSaida_AppliesNegativeSign), result, passed: true);
    }

    [Fact(DisplayName = "PatchPaymentTransaction Clearing Card And Scheduler With Zero Sets Null")]
    public async Task PatchPaymentTransaction_ClearCardAndSchedulerWithZero_SetsNull()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var tx = TransactionEntityFaker.Create().Generate();
        tx.UserId = user.Id;
        tx.CardId = 5;
        tx.SchedulerId = 3;
        origin.Transaction.Add(tx);
        await origin.SaveChangesAsync();

        var request = new PatchPaymentTransactionRequestBuilder()
            .WithEmail(user.Email)
            .WithId(tx.Id)
            .WithNoFields()
            .WithCard(0)
            .WithScheduler(0);
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchPaymentTransaction(request);

        result.Should().BeOfType<OkObjectResult>();
        var updated = await origin.Transaction.AsNoTracking().FirstOrDefaultAsync(x => x.Id == tx.Id);
        updated.Should().NotBeNull();
        updated!.CardId.Should().BeNull();
        updated.SchedulerId.Should().BeNull();
        LogTestResult(nameof(PatchPaymentTransaction_ClearCardAndSchedulerWithZero_SetsNull), result, passed: true);
    }

    [Fact(DisplayName = "PatchPaymentTransaction Full Update Resolves All References Including Card By UserBankCardId And Fallback CardId")]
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
        origin.UserBankCard.Add(userCard);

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
        tx.Amount = 50m;
        origin.Transaction.Add(tx);
        await origin.SaveChangesAsync();

        var newPayDate = new DateTime(2026, 11, 20, 14, 30, 0);
        // Pass card by CardId (77) to verify fallback lookup as well
        var request = new PatchPaymentTransactionRequestBuilder()
            .WithEmail(user.Email)
            .WithId(tx.Id)
            .WithName("  Cinema  ")
            .WithDescription("Ingresso IMAX")
            .WithTransactionStatus(txStatus.Id)
            .WithTransactionSituation(saida.Id)
            .WithTransactionType(txType.Id)
            .WithCategoryName("Lazer")
            .WithPayDate(newPayDate)
            .WithAmount(89.90m)
            .WithBank(userBank.BankId)
            .WithCard(userCard.CardId!.Value)
            .WithScheduler(scheduler.Id);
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

        // Also verify lookup by UserBankCard.Id directly (40)
        var cardByPrimaryIdRequest = new PatchPaymentTransactionRequestBuilder()
            .WithEmail(user.Email)
            .WithId(tx.Id)
            .WithNoFields()
            .WithCard(userCard.Id);
        var cardByPrimaryIdResult = await service.PatchPaymentTransaction(cardByPrimaryIdRequest);
        cardByPrimaryIdResult.Should().BeOfType<OkObjectResult>();

        LogTestResult(nameof(PatchPaymentTransaction_FullUpdate_ResolvesReferencesAndReturnsOk), result, passed: true);
    }

    #endregion
}
