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
/// Service integration tests for <see cref="NievoEasyFin.Application.Services.Base.PaymentService.DeletePaymentTransaction"/>.
/// </summary>
public class DeletePaymentTransactionAsyncTest : AccountsServiceTestBase
{
    public DeletePaymentTransactionAsyncTest(ITestOutputHelper output) : base(output) { }

    #region BadRequest Errors

    [Fact(DisplayName = "DeletePaymentTransaction When Email Is Empty Returns BadRequest")]
    public async Task DeletePaymentTransaction_WhenEmailIsEmpty_ReturnsBadRequest()
    {
        var request = new DeletePaymentTransactionRequestBuilder().WithEmail("");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.DeletePaymentTransaction(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_400_EMPTY_EMAIL.GetDescription());
        response.Errors.Should().Be(1);
        response.Code.Should().Equal((int)EnumErrosApi.DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_400_EMPTY_EMAIL);
        LogTestResult(nameof(DeletePaymentTransaction_WhenEmailIsEmpty_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "DeletePaymentTransaction When Email Is Invalid Returns BadRequest")]
    public async Task DeletePaymentTransaction_WhenEmailIsInvalid_ReturnsBadRequest()
    {
        var request = new DeletePaymentTransactionRequestBuilder().WithEmail("invalid-email");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.DeletePaymentTransaction(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_EMAIL.GetDescription());
        response.Errors.Should().Be(1);
        response.Code.Should().Equal((int)EnumErrosApi.DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_EMAIL);
        LogTestResult(nameof(DeletePaymentTransaction_WhenEmailIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "DeletePaymentTransaction When Id Is Empty Guid Returns BadRequest")]
    public async Task DeletePaymentTransaction_WhenIdIsEmpty_ReturnsBadRequest()
    {
        var request = new DeletePaymentTransactionRequestBuilder().WithId(Guid.Empty);
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.DeletePaymentTransaction(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_ID.GetDescription());
        response.Errors.Should().Be(1);
        response.Code.Should().Equal((int)EnumErrosApi.DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_400_INVALID_ID);
        LogTestResult(nameof(DeletePaymentTransaction_WhenIdIsEmpty_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "DeletePaymentTransaction When Transaction Is Already Cancelled Returns BadRequest")]
    public async Task DeletePaymentTransaction_WhenAlreadyCancelled_ReturnsBadRequest()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        DateTime oldTimestamp = new(2025, 5, 1, 14, 0, 0);

        var tx = TransactionEntityFaker.Create().Generate();
        tx.UserId = user.Id;
        tx.TransactionStatusId = (int)EnumTransactionStatus.CANCELADO;
        tx.UpdatedAt = oldTimestamp;
        origin.Transaction.Add(tx);
        await origin.SaveChangesAsync();

        var request = new DeletePaymentTransactionRequestBuilder()
            .WithEmail(user.Email)
            .WithId(tx.Id);
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.DeletePaymentTransaction(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_400_ALREADY_CANCELLED.GetDescription());
        response.Errors.Should().Be(1);
        response.Code.Should().Equal((int)EnumErrosApi.DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_400_ALREADY_CANCELLED);

        var unchanged = await origin.Transaction.AsNoTracking().FirstAsync(x => x.Id == tx.Id);
        unchanged.TransactionStatusId.Should().Be((int)EnumTransactionStatus.CANCELADO);
        unchanged.UpdatedAt.Should().Be(oldTimestamp);
        LogTestResult(nameof(DeletePaymentTransaction_WhenAlreadyCancelled_ReturnsBadRequest), result, passed: true);
    }

    #endregion

    #region NotFound Errors

    [Fact(DisplayName = "DeletePaymentTransaction When User Not Found Returns NotFound")]
    public async Task DeletePaymentTransaction_WhenUserNotFound_ReturnsNotFound()
    {
        var request = new DeletePaymentTransactionRequestBuilder().WithEmail("missing@nievo.com");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.DeletePaymentTransaction(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_NOT_FOUND.GetDescription());
        response.Errors.Should().Be(1);
        response.Code.Should().Equal((int)EnumErrosApi.DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_NOT_FOUND);
        LogTestResult(nameof(DeletePaymentTransaction_WhenUserNotFound_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "DeletePaymentTransaction When Transaction Does Not Exist Returns NotFound")]
    public async Task DeletePaymentTransaction_WhenTransactionNotFound_ReturnsNotFound()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var request = new DeletePaymentTransactionRequestBuilder()
            .WithEmail(user.Email)
            .WithId(Guid.NewGuid());
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.DeletePaymentTransaction(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_404_TRANSACTION_NOT_FOUND.GetDescription());
        response.Errors.Should().Be(1);
        response.Code.Should().Equal((int)EnumErrosApi.DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_404_TRANSACTION_NOT_FOUND);
        LogTestResult(nameof(DeletePaymentTransaction_WhenTransactionNotFound_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "DeletePaymentTransaction When Transaction Belongs To Another User Returns NotFound")]
    public async Task DeletePaymentTransaction_WhenTransactionOwnedByAnotherUser_ReturnsNotFound()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var otherUserTx = TransactionEntityFaker.Create().Generate();
        otherUserTx.UserId = user.Id + 55;
        otherUserTx.TransactionStatusId = (int)EnumTransactionStatus.EFETIVADO;
        origin.Transaction.Add(otherUserTx);
        await origin.SaveChangesAsync();

        var request = new DeletePaymentTransactionRequestBuilder()
            .WithEmail(user.Email)
            .WithId(otherUserTx.Id);
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.DeletePaymentTransaction(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_404_TRANSACTION_NOT_FOUND.GetDescription());
        response.Errors.Should().Be(1);
        response.Code.Should().Equal((int)EnumErrosApi.DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_404_TRANSACTION_NOT_FOUND);
        LogTestResult(nameof(DeletePaymentTransaction_WhenTransactionOwnedByAnotherUser_ReturnsNotFound), result, passed: true);
    }

    #endregion

    #region Success

    [Fact(DisplayName = "DeletePaymentTransaction Sets Status To Cancelado Updates Timestamp And Preserves Other Transactions")]
    public async Task DeletePaymentTransaction_ValidRequest_SetsStatusCanceladoAndReturnsOk()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        DateTime oldTimestamp = new(2025, 6, 10, 11, 0, 0);

        var targetTx = TransactionEntityFaker.Create().Generate();
        targetTx.UserId = user.Id;
        targetTx.Name = "Compra Mensal";
        targetTx.Amount = -250.00m;
        targetTx.TransactionStatusId = (int)EnumTransactionStatus.EFETIVADO;
        targetTx.UpdatedAt = oldTimestamp;

        var otherTx = TransactionEntityFaker.Create().Generate();
        otherTx.UserId = user.Id;
        otherTx.TransactionStatusId = (int)EnumTransactionStatus.PENDENTE;
        otherTx.UpdatedAt = oldTimestamp;

        origin.Transaction.AddRange(targetTx, otherTx);
        await origin.SaveChangesAsync();

        var request = new DeletePaymentTransactionRequestBuilder()
            .WithEmail(user.Email)
            .WithId(targetTx.Id);
        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var result = await service.DeletePaymentTransaction(request);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var apiSuccess = okResult.Value.Should().BeOfType<ResponseApiSucess>().Subject;
        apiSuccess.Code.Should().Equal((int)EnumErrosApi.DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_200_DELETED);
        var payload = apiSuccess.Data.Should().BeOfType<DeletePaymentTransactionResponse>().Subject;
        payload.Code.Should().Be((int)EnumErrosApi.DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_200_DELETED);
        payload.Message.Should().Be(EnumErrosApi.DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_200_DELETED.GetDescription());

        var updatedTx = await origin.Transaction.AsNoTracking().FirstAsync(x => x.Id == targetTx.Id);
        updatedTx.TransactionStatusId.Should().Be((int)EnumTransactionStatus.CANCELADO);
        updatedTx.Name.Should().Be("Compra Mensal");
        updatedTx.Amount.Should().Be(-250.00m);
        updatedTx.UpdatedAt.Should().BeAfter(oldTimestamp);

        var untouchedTx = await origin.Transaction.AsNoTracking().FirstAsync(x => x.Id == otherTx.Id);
        untouchedTx.TransactionStatusId.Should().Be((int)EnumTransactionStatus.PENDENTE);
        untouchedTx.UpdatedAt.Should().Be(oldTimestamp);

        LogTestResult(nameof(DeletePaymentTransaction_ValidRequest_SetsStatusCanceladoAndReturnsOk), result, passed: true);
    }

    [Fact(DisplayName = "DeletePaymentTransaction Keeps Cancelled Transaction Visible In GetPaymentTransaction")]
    public async Task DeletePaymentTransaction_AfterCancellation_StillReturnedByGetPaymentTransaction()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var cancelledStatus = TransactionStatusEntityFaker.Create().Generate();
        cancelledStatus.Id = (int)EnumTransactionStatus.CANCELADO;
        cancelledStatus.Name = EnumTransactionStatus.CANCELADO.GetDescription();
        cancelledStatus.Active = true;
        origin.TransactionStatus.Add(cancelledStatus);

        var tx = TransactionEntityFaker.Create().Generate();
        tx.UserId = user.Id;
        tx.Name = "Transacao Cancelada Visivel";
        tx.TransactionStatusId = (int)EnumTransactionStatus.PENDENTE;
        origin.Transaction.Add(tx);
        await origin.SaveChangesAsync();

        var service = CreatePaymentService(origin, replica, authOrigin, authReplica);

        var deleteRequest = new DeletePaymentTransactionRequestBuilder()
            .WithEmail(user.Email)
            .WithId(tx.Id);
        var deleteResult = await service.DeletePaymentTransaction(deleteRequest);
        deleteResult.Should().BeOfType<OkObjectResult>();

        await SyncCoreToAttachedDatabasesAsync(origin);

        var getRequest = new GetPaymentTransactionRequestBuilder()
            .WithEmail(user.Email)
            .WithPage(1)
            .WithPageSize(10);
        var getResult = await service.GetPaymentTransaction(getRequest);

        var okGet = getResult.Should().BeOfType<OkObjectResult>().Subject;
        var successGet = okGet.Value.Should().BeOfType<ResponseApiSucess>().Subject;
        successGet.Code.Should().Equal((int)EnumErrosApi.GETPAYMENTTRANSACTION_CORESERVICE_200_SUCCESS);
        var pagination = successGet.Data.Should().BeOfType<ResponsePaginationBase<GetPaymentTransactionAsyncResponse>>().Subject;
        pagination.Items.Should().ContainSingle(item => item.Id == tx.Id && item.Status == EnumTransactionStatus.CANCELADO.GetDescription());

        LogTestResult(nameof(DeletePaymentTransaction_AfterCancellation_StillReturnedByGetPaymentTransaction), deleteResult, passed: true);
    }

    #endregion
}
