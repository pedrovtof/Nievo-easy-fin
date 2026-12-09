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
/// Service integration tests for <see cref="NievoEasyFin.Application.Services.Base.CoreUserService.DeleteUserGoal"/>.
/// </summary>
public class DeleteUserGoalAsyncTest : AccountsServiceTestBase
{
    public DeleteUserGoalAsyncTest(ITestOutputHelper output) : base(output) { }

    #region BadRequest Errors

    [Fact(DisplayName = "DeleteUserGoal When Email Is Empty Returns BadRequest")]
    public async Task DeleteUserGoal_WhenEmailIsEmpty_ReturnsBadRequest()
    {
        var request = new DeleteUserGoalRequestBuilder().WithEmail("");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.DeleteUserGoal(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.DELETEUSERGOALASYNC_CORESERVICE_400_EMPTY_EMAIL.GetDescription());
        LogTestResult(nameof(DeleteUserGoal_WhenEmailIsEmpty_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "DeleteUserGoal When Email Is Invalid Returns BadRequest")]
    public async Task DeleteUserGoal_WhenEmailIsInvalid_ReturnsBadRequest()
    {
        var request = new DeleteUserGoalRequestBuilder().WithEmail("invalid-email");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.DeleteUserGoal(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.DELETEUSERGOALASYNC_CORESERVICE_400_INVALID_EMAIL.GetDescription());
        LogTestResult(nameof(DeleteUserGoal_WhenEmailIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "DeleteUserGoal When Id Is Zero Or Negative Returns BadRequest")]
    public async Task DeleteUserGoal_WhenIdIsInvalid_ReturnsBadRequest()
    {
        var request = new DeleteUserGoalRequestBuilder().WithId(0);
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.DeleteUserGoal(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.DELETEUSERGOALASYNC_CORESERVICE_400_INVALID_ID.GetDescription());
        LogTestResult(nameof(DeleteUserGoal_WhenIdIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    #endregion

    #region NotFound Errors

    [Fact(DisplayName = "DeleteUserGoal When User Not Found Returns NotFound")]
    public async Task DeleteUserGoal_WhenUserNotFound_ReturnsNotFound()
    {
        var request = new DeleteUserGoalRequestBuilder().WithEmail("missing@nievo.com");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.DeleteUserGoal(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.DELETEUSERGOALASYNC_CORESERVICE_404_USER_NOT_FOUND.GetDescription());
        LogTestResult(nameof(DeleteUserGoal_WhenUserNotFound_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "DeleteUserGoal When Goal Does Not Exist Returns NotFound")]
    public async Task DeleteUserGoal_WhenGoalNotFound_ReturnsNotFound()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var request = new DeleteUserGoalRequestBuilder()
            .WithEmail(user.Email)
            .WithId(9999);
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.DeleteUserGoal(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.DELETEUSERGOALASYNC_CORESERVICE_404_GOAL_NOT_FOUND.GetDescription());
        LogTestResult(nameof(DeleteUserGoal_WhenGoalNotFound_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "DeleteUserGoal When Goal Is Already Inactive Returns NotFound")]
    public async Task DeleteUserGoal_WhenGoalIsInactive_ReturnsNotFound()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var inactiveGoal = GoalEntityFaker.Create().Generate();
        inactiveGoal.UserId = user.Id;
        inactiveGoal.Active = false;
        origin.Goal.Add(inactiveGoal);
        await origin.SaveChangesAsync();

        var request = new DeleteUserGoalRequestBuilder()
            .WithEmail(user.Email)
            .WithId(inactiveGoal.Id);
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.DeleteUserGoal(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.DELETEUSERGOALASYNC_CORESERVICE_404_GOAL_NOT_FOUND.GetDescription());
        LogTestResult(nameof(DeleteUserGoal_WhenGoalIsInactive_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "DeleteUserGoal When Goal Belongs To Another User Returns NotFound")]
    public async Task DeleteUserGoal_WhenGoalOwnedByAnotherUser_ReturnsNotFound()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var otherUserGoal = GoalEntityFaker.Create().Generate();
        otherUserGoal.UserId = user.Id + 77;
        otherUserGoal.Active = true;
        origin.Goal.Add(otherUserGoal);
        await origin.SaveChangesAsync();

        var request = new DeleteUserGoalRequestBuilder()
            .WithEmail(user.Email)
            .WithId(otherUserGoal.Id);
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.DeleteUserGoal(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.DELETEUSERGOALASYNC_CORESERVICE_404_GOAL_NOT_FOUND.GetDescription());
        LogTestResult(nameof(DeleteUserGoal_WhenGoalOwnedByAnotherUser_ReturnsNotFound), result, passed: true);
    }

    #endregion

    #region Success

    [Fact(DisplayName = "DeleteUserGoal Cascades MultiLevel Categories And Strictly Preserves Linked Transactions")]
    public async Task DeleteUserGoal_ValidRequest_CascadesCategorySubtreeAndPreservesTransactions()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        DateTime oldTimestamp = new(2025, 3, 20, 9, 0, 0);

        var targetGoal = GoalEntityFaker.Create().Generate();
        targetGoal.Id = 1;
        targetGoal.UserId = user.Id;
        targetGoal.Active = true;
        targetGoal.UpdatedAt = oldTimestamp;

        var otherGoal = GoalEntityFaker.Create().Generate();
        otherGoal.Id = 2;
        otherGoal.UserId = user.Id;
        otherGoal.Active = true;
        otherGoal.UpdatedAt = oldTimestamp;

        origin.Goal.AddRange(targetGoal, otherGoal);
        await origin.SaveChangesAsync();

        var rootCategory = CategoryEntityFaker.Create().Generate();
        rootCategory.Id = 10;
        rootCategory.UserId = user.Id;
        rootCategory.GoalId = targetGoal.Id;
        rootCategory.ParentCategory = null;
        rootCategory.Active = true;
        rootCategory.UpdatedAt = oldTimestamp;

        var otherGoalCategory = CategoryEntityFaker.Create().Generate();
        otherGoalCategory.Id = 11;
        otherGoalCategory.UserId = user.Id;
        otherGoalCategory.GoalId = otherGoal.Id;
        otherGoalCategory.ParentCategory = null;
        otherGoalCategory.Active = true;
        otherGoalCategory.UpdatedAt = oldTimestamp;

        origin.Category.AddRange(rootCategory, otherGoalCategory);
        await origin.SaveChangesAsync();

        var childCategory = CategoryEntityFaker.Create().Generate();
        childCategory.Id = 12;
        childCategory.UserId = user.Id;
        childCategory.GoalId = null;
        childCategory.ParentCategory = rootCategory.Id;
        childCategory.Active = true;
        childCategory.UpdatedAt = oldTimestamp;

        origin.Category.Add(childCategory);
        await origin.SaveChangesAsync();

        var grandchildCategory = CategoryEntityFaker.Create().Generate();
        grandchildCategory.Id = 13;
        grandchildCategory.UserId = user.Id;
        grandchildCategory.GoalId = null;
        grandchildCategory.ParentCategory = childCategory.Id;
        grandchildCategory.Active = true;
        grandchildCategory.UpdatedAt = oldTimestamp;

        origin.Category.Add(grandchildCategory);
        await origin.SaveChangesAsync();

        // Transactions linked to the inactivated categories MUST NOT be cancelled or altered
        var txRoot = TransactionEntityFaker.Create().Generate();
        txRoot.UserId = user.Id;
        txRoot.CategorieId = rootCategory.Id;
        txRoot.TransactionStatusId = (int)EnumTransactionStatus.EFETIVADO;
        txRoot.UpdatedAt = oldTimestamp;

        var txGrandchild = TransactionEntityFaker.Create().Generate();
        txGrandchild.UserId = user.Id;
        txGrandchild.CategorieId = grandchildCategory.Id;
        txGrandchild.TransactionStatusId = (int)EnumTransactionStatus.PENDENTE;
        txGrandchild.UpdatedAt = oldTimestamp;

        origin.Transaction.AddRange(txRoot, txGrandchild);
        await origin.SaveChangesAsync();

        var request = new DeleteUserGoalRequestBuilder()
            .WithEmail(user.Email)
            .WithId(targetGoal.Id);
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.DeleteUserGoal(request);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var apiSuccess = okResult.Value.Should().BeOfType<ResponseApiSucess>().Subject;
        var payload = apiSuccess.Data.Should().BeOfType<DeleteUserGoalResponse>().Subject;
        payload.Code.Should().Be((int)EnumErrosApi.DELETEUSERGOALASYNC_CORESERVICE_200_DELETED);
        payload.Message.Should().Be(EnumErrosApi.DELETEUSERGOALASYNC_CORESERVICE_200_DELETED.GetDescription());

        // Goal and full category subtree inactivated
        var targetGoalInDb = await origin.Goal.AsNoTracking().FirstAsync(x => x.Id == targetGoal.Id);
        targetGoalInDb.Active.Should().BeFalse();
        targetGoalInDb.UpdatedAt.Should().BeAfter(oldTimestamp);

        var rootInDb = await origin.Category.AsNoTracking().FirstAsync(x => x.Id == rootCategory.Id);
        rootInDb.Active.Should().BeFalse();
        rootInDb.UpdatedAt.Should().BeAfter(oldTimestamp);

        var childInDb = await origin.Category.AsNoTracking().FirstAsync(x => x.Id == childCategory.Id);
        childInDb.Active.Should().BeFalse();
        childInDb.UpdatedAt.Should().BeAfter(oldTimestamp);

        var grandchildInDb = await origin.Category.AsNoTracking().FirstAsync(x => x.Id == grandchildCategory.Id);
        grandchildInDb.Active.Should().BeFalse();
        grandchildInDb.UpdatedAt.Should().BeAfter(oldTimestamp);

        // Unrelated goal and category untouched
        (await origin.Goal.AsNoTracking().FirstAsync(x => x.Id == otherGoal.Id)).Active.Should().BeTrue();
        (await origin.Category.AsNoTracking().FirstAsync(x => x.Id == otherGoalCategory.Id)).Active.Should().BeTrue();

        // Transactions strictly preserved
        var txRootInDb = await origin.Transaction.AsNoTracking().FirstAsync(x => x.Id == txRoot.Id);
        txRootInDb.TransactionStatusId.Should().Be((int)EnumTransactionStatus.EFETIVADO);
        txRootInDb.UpdatedAt.Should().Be(oldTimestamp);

        var txGrandchildInDb = await origin.Transaction.AsNoTracking().FirstAsync(x => x.Id == txGrandchild.Id);
        txGrandchildInDb.TransactionStatusId.Should().Be((int)EnumTransactionStatus.PENDENTE);
        txGrandchildInDb.UpdatedAt.Should().Be(oldTimestamp);

        LogTestResult(nameof(DeleteUserGoal_ValidRequest_CascadesCategorySubtreeAndPreservesTransactions), result, passed: true);
    }

    [Fact(DisplayName = "DeleteUserGoal With No Linked Categories Inactivates Goal And Returns Ok")]
    public async Task DeleteUserGoal_WithoutCategories_InactivatesGoalAndReturnsOk()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var goal = GoalEntityFaker.Create().Generate();
        goal.UserId = user.Id;
        goal.Active = true;
        origin.Goal.Add(goal);
        await origin.SaveChangesAsync();

        var request = new DeleteUserGoalRequestBuilder()
            .WithEmail(user.Email)
            .WithId(goal.Id);
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.DeleteUserGoal(request);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var apiSuccess = okResult.Value.Should().BeOfType<ResponseApiSucess>().Subject;
        var payload = apiSuccess.Data.Should().BeOfType<DeleteUserGoalResponse>().Subject;
        payload.Code.Should().Be((int)EnumErrosApi.DELETEUSERGOALASYNC_CORESERVICE_200_DELETED);

        (await origin.Goal.AsNoTracking().FirstAsync(x => x.Id == goal.Id)).Active.Should().BeFalse();
        LogTestResult(nameof(DeleteUserGoal_WithoutCategories_InactivatesGoalAndReturnsOk), result, passed: true);
    }

    #endregion
}
