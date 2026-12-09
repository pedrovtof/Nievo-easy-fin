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
/// Service integration tests for <see cref="NievoEasyFin.Application.Services.Base.CoreUserService.DeleteUserCategory"/>.
/// </summary>
public class DeleteUserCategoryAsyncTest : AccountsServiceTestBase
{
    public DeleteUserCategoryAsyncTest(ITestOutputHelper output) : base(output) { }

    #region BadRequest Errors

    [Fact(DisplayName = "DeleteUserCategory When Email Is Empty Returns BadRequest")]
    public async Task DeleteUserCategory_WhenEmailIsEmpty_ReturnsBadRequest()
    {
        var request = new DeleteUserCategoryRequestBuilder().WithEmail("");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.DeleteUserCategory(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.DELETEUSERCATEGORYASYNC_CORESERVICE_400_EMPTY_EMAIL.GetDescription());
        LogTestResult(nameof(DeleteUserCategory_WhenEmailIsEmpty_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "DeleteUserCategory When Email Is Invalid Returns BadRequest")]
    public async Task DeleteUserCategory_WhenEmailIsInvalid_ReturnsBadRequest()
    {
        var request = new DeleteUserCategoryRequestBuilder().WithEmail("invalid-email");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.DeleteUserCategory(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.DELETEUSERCATEGORYASYNC_CORESERVICE_400_INVALID_EMAIL.GetDescription());
        LogTestResult(nameof(DeleteUserCategory_WhenEmailIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "DeleteUserCategory When Id Is Zero Or Negative Returns BadRequest")]
    public async Task DeleteUserCategory_WhenIdIsInvalid_ReturnsBadRequest()
    {
        var request = new DeleteUserCategoryRequestBuilder().WithId(0);
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.DeleteUserCategory(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.DELETEUSERCATEGORYASYNC_CORESERVICE_400_INVALID_ID.GetDescription());
        LogTestResult(nameof(DeleteUserCategory_WhenIdIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    #endregion

    #region NotFound Errors

    [Fact(DisplayName = "DeleteUserCategory When User Not Found Returns NotFound")]
    public async Task DeleteUserCategory_WhenUserNotFound_ReturnsNotFound()
    {
        var request = new DeleteUserCategoryRequestBuilder().WithEmail("missing@nievo.com");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.DeleteUserCategory(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.DELETEUSERCATEGORYASYNC_CORESERVICE_404_USER_NOT_FOUND.GetDescription());
        LogTestResult(nameof(DeleteUserCategory_WhenUserNotFound_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "DeleteUserCategory When Category Does Not Exist Returns NotFound")]
    public async Task DeleteUserCategory_WhenCategoryNotFound_ReturnsNotFound()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var request = new DeleteUserCategoryRequestBuilder()
            .WithEmail(user.Email)
            .WithId(9999);
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.DeleteUserCategory(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.DELETEUSERCATEGORYASYNC_CORESERVICE_404_CATEGORY_NOT_FOUND.GetDescription());
        LogTestResult(nameof(DeleteUserCategory_WhenCategoryNotFound_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "DeleteUserCategory When Category Is Already Inactive Returns NotFound")]
    public async Task DeleteUserCategory_WhenCategoryIsInactive_ReturnsNotFound()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var inactiveCategory = CategoryEntityFaker.Create().Generate();
        inactiveCategory.UserId = user.Id;
        inactiveCategory.Active = false;
        origin.Category.Add(inactiveCategory);
        await origin.SaveChangesAsync();

        var request = new DeleteUserCategoryRequestBuilder()
            .WithEmail(user.Email)
            .WithId(inactiveCategory.Id);
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.DeleteUserCategory(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.DELETEUSERCATEGORYASYNC_CORESERVICE_404_CATEGORY_NOT_FOUND.GetDescription());
        LogTestResult(nameof(DeleteUserCategory_WhenCategoryIsInactive_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "DeleteUserCategory When Category Belongs To Another User Returns NotFound")]
    public async Task DeleteUserCategory_WhenCategoryOwnedByAnotherUser_ReturnsNotFound()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var otherUserCategory = CategoryEntityFaker.Create().Generate();
        otherUserCategory.UserId = user.Id + 88;
        otherUserCategory.Active = true;
        origin.Category.Add(otherUserCategory);
        await origin.SaveChangesAsync();

        var request = new DeleteUserCategoryRequestBuilder()
            .WithEmail(user.Email)
            .WithId(otherUserCategory.Id);
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.DeleteUserCategory(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.DELETEUSERCATEGORYASYNC_CORESERVICE_404_CATEGORY_NOT_FOUND.GetDescription());
        LogTestResult(nameof(DeleteUserCategory_WhenCategoryOwnedByAnotherUser_ReturnsNotFound), result, passed: true);
    }

    #endregion

    #region Success

    [Fact(DisplayName = "DeleteUserCategory Cascades Recursive Subtree While Preserving Parent Sibling And Transactions")]
    public async Task DeleteUserCategory_ValidRequest_CascadesSubtreeAndPreservesTransactions()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        DateTime oldTimestamp = new(2025, 4, 1, 8, 30, 0);

        var goal = GoalEntityFaker.Create().Generate();
        goal.UserId = user.Id;
        goal.Active = true;
        origin.Goal.Add(goal);
        await origin.SaveChangesAsync();

        var parentCategory = CategoryEntityFaker.Create().Generate();
        parentCategory.Id = 10;
        parentCategory.UserId = user.Id;
        parentCategory.GoalId = goal.Id;
        parentCategory.ParentCategory = null;
        parentCategory.Active = true;
        parentCategory.UpdatedAt = oldTimestamp;
        origin.Category.Add(parentCategory);
        await origin.SaveChangesAsync();

        var targetCategory = CategoryEntityFaker.Create().Generate();
        targetCategory.Id = 11;
        targetCategory.UserId = user.Id;
        targetCategory.GoalId = null;
        targetCategory.ParentCategory = parentCategory.Id;
        targetCategory.Active = true;
        targetCategory.UpdatedAt = oldTimestamp;

        var siblingCategory = CategoryEntityFaker.Create().Generate();
        siblingCategory.Id = 12;
        siblingCategory.UserId = user.Id;
        siblingCategory.GoalId = null;
        siblingCategory.ParentCategory = parentCategory.Id;
        siblingCategory.Active = true;
        siblingCategory.UpdatedAt = oldTimestamp;

        origin.Category.AddRange(targetCategory, siblingCategory);
        await origin.SaveChangesAsync();

        var childA = CategoryEntityFaker.Create().Generate();
        childA.Id = 13;
        childA.UserId = user.Id;
        childA.GoalId = null;
        childA.ParentCategory = targetCategory.Id;
        childA.Active = true;
        childA.UpdatedAt = oldTimestamp;

        var childB = CategoryEntityFaker.Create().Generate();
        childB.Id = 14;
        childB.UserId = user.Id;
        childB.GoalId = null;
        childB.ParentCategory = targetCategory.Id;
        childB.Active = true;
        childB.UpdatedAt = oldTimestamp;

        origin.Category.AddRange(childA, childB);
        await origin.SaveChangesAsync();

        var grandchildA1 = CategoryEntityFaker.Create().Generate();
        grandchildA1.Id = 15;
        grandchildA1.UserId = user.Id;
        grandchildA1.GoalId = null;
        grandchildA1.ParentCategory = childA.Id;
        grandchildA1.Active = true;
        grandchildA1.UpdatedAt = oldTimestamp;

        var otherUserChild = CategoryEntityFaker.Create().Generate();
        otherUserChild.Id = 16;
        otherUserChild.UserId = user.Id + 300;
        otherUserChild.GoalId = null;
        otherUserChild.ParentCategory = targetCategory.Id;
        otherUserChild.Active = true;
        otherUserChild.UpdatedAt = oldTimestamp;

        origin.Category.AddRange(grandchildA1, otherUserChild);
        await origin.SaveChangesAsync();

        // Transactions linked to the removed categories MUST NOT be cancelled or modified
        var txTarget = TransactionEntityFaker.Create().Generate();
        txTarget.UserId = user.Id;
        txTarget.CategorieId = targetCategory.Id;
        txTarget.TransactionStatusId = (int)EnumTransactionStatus.EFETIVADO;
        txTarget.UpdatedAt = oldTimestamp;

        var txGrandchild = TransactionEntityFaker.Create().Generate();
        txGrandchild.UserId = user.Id;
        txGrandchild.CategorieId = grandchildA1.Id;
        txGrandchild.TransactionStatusId = (int)EnumTransactionStatus.AGENDADO;
        txGrandchild.UpdatedAt = oldTimestamp;

        origin.Transaction.AddRange(txTarget, txGrandchild);
        await origin.SaveChangesAsync();

        var request = new DeleteUserCategoryRequestBuilder()
            .WithEmail(user.Email)
            .WithId(targetCategory.Id);
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.DeleteUserCategory(request);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var apiSuccess = okResult.Value.Should().BeOfType<ResponseApiSucess>().Subject;
        var payload = apiSuccess.Data.Should().BeOfType<DeleteUserCategoryResponse>().Subject;
        payload.Code.Should().Be((int)EnumErrosApi.DELETEUSERCATEGORYASYNC_CORESERVICE_200_DELETED);
        payload.Message.Should().Be(EnumErrosApi.DELETEUSERCATEGORYASYNC_CORESERVICE_200_DELETED.GetDescription());

        // Target and all active descendants inactivated
        var targetInDb = await origin.Category.AsNoTracking().FirstAsync(x => x.Id == targetCategory.Id);
        targetInDb.Active.Should().BeFalse();
        targetInDb.UpdatedAt.Should().BeAfter(oldTimestamp);

        var childAInDb = await origin.Category.AsNoTracking().FirstAsync(x => x.Id == childA.Id);
        childAInDb.Active.Should().BeFalse();
        childAInDb.UpdatedAt.Should().BeAfter(oldTimestamp);

        var childBInDb = await origin.Category.AsNoTracking().FirstAsync(x => x.Id == childB.Id);
        childBInDb.Active.Should().BeFalse();
        childBInDb.UpdatedAt.Should().BeAfter(oldTimestamp);

        var grandchildInDb = await origin.Category.AsNoTracking().FirstAsync(x => x.Id == grandchildA1.Id);
        grandchildInDb.Active.Should().BeFalse();
        grandchildInDb.UpdatedAt.Should().BeAfter(oldTimestamp);

        // Parent, sibling, goal, and other user records remain active
        (await origin.Goal.AsNoTracking().FirstAsync(x => x.Id == goal.Id)).Active.Should().BeTrue();
        (await origin.Category.AsNoTracking().FirstAsync(x => x.Id == parentCategory.Id)).Active.Should().BeTrue();
        (await origin.Category.AsNoTracking().FirstAsync(x => x.Id == siblingCategory.Id)).Active.Should().BeTrue();
        (await origin.Category.AsNoTracking().FirstAsync(x => x.Id == otherUserChild.Id)).Active.Should().BeTrue();

        // Transactions strictly preserved
        var txTargetInDb = await origin.Transaction.AsNoTracking().FirstAsync(x => x.Id == txTarget.Id);
        txTargetInDb.TransactionStatusId.Should().Be((int)EnumTransactionStatus.EFETIVADO);
        txTargetInDb.UpdatedAt.Should().Be(oldTimestamp);

        var txGrandchildInDb = await origin.Transaction.AsNoTracking().FirstAsync(x => x.Id == txGrandchild.Id);
        txGrandchildInDb.TransactionStatusId.Should().Be((int)EnumTransactionStatus.AGENDADO);
        txGrandchildInDb.UpdatedAt.Should().Be(oldTimestamp);

        LogTestResult(nameof(DeleteUserCategory_ValidRequest_CascadesSubtreeAndPreservesTransactions), result, passed: true);
    }

    [Fact(DisplayName = "DeleteUserCategory For Leaf Category Inactivates Only Target Category And Returns Ok")]
    public async Task DeleteUserCategory_LeafCategory_InactivatesTargetAndReturnsOk()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var leafCategory = CategoryEntityFaker.Create().Generate();
        leafCategory.UserId = user.Id;
        leafCategory.Active = true;
        origin.Category.Add(leafCategory);
        await origin.SaveChangesAsync();

        var request = new DeleteUserCategoryRequestBuilder()
            .WithEmail(user.Email)
            .WithId(leafCategory.Id);
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.DeleteUserCategory(request);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var apiSuccess = okResult.Value.Should().BeOfType<ResponseApiSucess>().Subject;
        var payload = apiSuccess.Data.Should().BeOfType<DeleteUserCategoryResponse>().Subject;
        payload.Code.Should().Be((int)EnumErrosApi.DELETEUSERCATEGORYASYNC_CORESERVICE_200_DELETED);

        (await origin.Category.AsNoTracking().FirstAsync(x => x.Id == leafCategory.Id)).Active.Should().BeFalse();
        LogTestResult(nameof(DeleteUserCategory_LeafCategory_InactivatesTargetAndReturnsOk), result, passed: true);
    }

    #endregion
}
