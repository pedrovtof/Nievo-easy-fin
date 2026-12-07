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
/// Service integration tests for <see cref="NievoEasyFin.Application.Services.Base.CoreUserService.PatchUserGoal"/>.
/// </summary>
public class PatchUserGoalAsyncTest : AccountsServiceTestBase
{
    public PatchUserGoalAsyncTest(ITestOutputHelper output) : base(output) { }

    #region BadRequest Errors

    [Fact(DisplayName = "PatchUserGoal When Email Is Empty Returns BadRequest")]
    public async Task PatchUserGoal_WhenEmailIsEmpty_ReturnsBadRequest()
    {
        var request = new PatchUserGoalRequestBuilder().WithEmail("");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchUserGoal(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHUSERGOALASYNC_CORESERVICE_400_EMPTY_EMAIL.GetDescription());
        LogTestResult(nameof(PatchUserGoal_WhenEmailIsEmpty_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PatchUserGoal When Email Is Invalid Returns BadRequest")]
    public async Task PatchUserGoal_WhenEmailIsInvalid_ReturnsBadRequest()
    {
        var request = new PatchUserGoalRequestBuilder().WithEmail("invalid-email");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchUserGoal(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHUSERGOALASYNC_CORESERVICE_400_INVALID_EMAIL.GetDescription());
        LogTestResult(nameof(PatchUserGoal_WhenEmailIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PatchUserGoal When Id Is Invalid Returns BadRequest")]
    public async Task PatchUserGoal_WhenIdIsInvalid_ReturnsBadRequest()
    {
        var request = new PatchUserGoalRequestBuilder().WithId(0);
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchUserGoal(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHUSERGOALASYNC_CORESERVICE_400_INVALID_ID.GetDescription());
        LogTestResult(nameof(PatchUserGoal_WhenIdIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PatchUserGoal When No Fields Provided Returns BadRequest")]
    public async Task PatchUserGoal_WhenNoFieldsProvided_ReturnsBadRequest()
    {
        var request = new PatchUserGoalRequestBuilder().WithNoFields();
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchUserGoal(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHUSERGOALASYNC_CORESERVICE_400_NO_FIELDS_TO_UPDATE.GetDescription());
        LogTestResult(nameof(PatchUserGoal_WhenNoFieldsProvided_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PatchUserGoal When Name Is Empty Returns BadRequest")]
    public async Task PatchUserGoal_WhenNameIsEmpty_ReturnsBadRequest()
    {
        var request = new PatchUserGoalRequestBuilder().WithNoFields().WithName("  ");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchUserGoal(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHUSERGOALASYNC_CORESERVICE_400_EMPTY_NAME.GetDescription());
        LogTestResult(nameof(PatchUserGoal_WhenNameIsEmpty_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PatchUserGoal When Name Length Is Invalid Returns BadRequest")]
    public async Task PatchUserGoal_WhenNameLengthIsInvalid_ReturnsBadRequest()
    {
        var request = new PatchUserGoalRequestBuilder().WithNoFields().WithName("A");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchUserGoal(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHUSERGOALASYNC_CORESERVICE_400_INVALID_NAME.GetDescription());
        LogTestResult(nameof(PatchUserGoal_WhenNameLengthIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PatchUserGoal When Description Exceeds 255 Characters Returns BadRequest")]
    public async Task PatchUserGoal_WhenDescriptionTooLong_ReturnsBadRequest()
    {
        var request = new PatchUserGoalRequestBuilder().WithNoFields().WithDescription(new string('D', 256));
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchUserGoal(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHUSERGOALASYNC_CORESERVICE_400_INVALID_DESCRIPTION.GetDescription());
        LogTestResult(nameof(PatchUserGoal_WhenDescriptionTooLong_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PatchUserGoal When Amount Is Zero Or Negative Returns BadRequest")]
    public async Task PatchUserGoal_WhenAmountIsInvalid_ReturnsBadRequest()
    {
        var request = new PatchUserGoalRequestBuilder().WithNoFields().WithAmount(0);
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchUserGoal(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHUSERGOALASYNC_CORESERVICE_400_INVALID_AMOUNT.GetDescription());
        LogTestResult(nameof(PatchUserGoal_WhenAmountIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PatchUserGoal When ExpireAt Is Today Or Past Returns BadRequest")]
    public async Task PatchUserGoal_WhenExpireAtIsInvalid_ReturnsBadRequest()
    {
        var request = new PatchUserGoalRequestBuilder().WithNoFields().WithExpireAt(DateTime.Today);
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchUserGoal(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHUSERGOALASYNC_CORESERVICE_400_INVALID_EXPIRE_AT.GetDescription());
        LogTestResult(nameof(PatchUserGoal_WhenExpireAtIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PatchUserGoal When IsPercent True And Effective Amount Over 100 Returns BadRequest")]
    public async Task PatchUserGoal_WhenIsPercentAndAmountExceeds100_ReturnsBadRequest()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var goal = GoalEntityFaker.Create().Generate();
        goal.UserId = user.Id;
        goal.Amount = 500;
        goal.IsPercent = false;
        goal.Active = true;
        origin.Goal.Add(goal);
        await origin.SaveChangesAsync();

        // Toggling IsPercent = true while existing Amount is 500 should fail
        var request = new PatchUserGoalRequestBuilder()
            .WithEmail(user.Email)
            .WithId(goal.Id)
            .WithNoFields()
            .WithIsPercent(true);
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchUserGoal(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHUSERGOALASYNC_CORESERVICE_400_INVALID_PERCENT_AMOUNT.GetDescription());
        LogTestResult(nameof(PatchUserGoal_WhenIsPercentAndAmountExceeds100_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PatchUserGoal When Name Conflicts With Another Active Goal Returns BadRequest")]
    public async Task PatchUserGoal_WhenDuplicateGoalName_ReturnsBadRequest()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var goal1 = GoalEntityFaker.Create().Generate();
        goal1.Id = 1;
        goal1.UserId = user.Id;
        goal1.Name = "Reserva";
        goal1.Active = true;

        var goal2 = GoalEntityFaker.Create().Generate();
        goal2.Id = 2;
        goal2.UserId = user.Id;
        goal2.Name = "Viagem";
        goal2.Active = true;

        origin.Goal.AddRange(goal1, goal2);
        await origin.SaveChangesAsync();

        var request = new PatchUserGoalRequestBuilder()
            .WithEmail(user.Email)
            .WithId(goal1.Id)
            .WithNoFields()
            .WithName("Viagem");
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchUserGoal(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHUSERGOALASYNC_CORESERVICE_400_GOAL_ALREADY_EXIST.GetDescription());
        LogTestResult(nameof(PatchUserGoal_WhenDuplicateGoalName_ReturnsBadRequest), result, passed: true);
    }

    #endregion

    #region NotFound Errors

    [Fact(DisplayName = "PatchUserGoal When User Not Found Returns NotFound")]
    public async Task PatchUserGoal_WhenUserNotFound_ReturnsNotFound()
    {
        var request = new PatchUserGoalRequestBuilder().WithEmail("missing@nievo.com");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchUserGoal(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHUSERGOALASYNC_CORESERVICE_404_USER_NOT_FOUND.GetDescription());
        LogTestResult(nameof(PatchUserGoal_WhenUserNotFound_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "PatchUserGoal When Goal Not Found Or Inactive Or Other User Returns NotFound")]
    public async Task PatchUserGoal_WhenGoalNotFoundOrInactive_ReturnsNotFound()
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

        var request = new PatchUserGoalRequestBuilder()
            .WithEmail(user.Email)
            .WithId(inactiveGoal.Id)
            .WithNoFields()
            .WithName("Nova Meta");
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchUserGoal(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHUSERGOALASYNC_CORESERVICE_404_GOAL_NOT_FOUND.GetDescription());
        LogTestResult(nameof(PatchUserGoal_WhenGoalNotFoundOrInactive_ReturnsNotFound), result, passed: true);
    }

    #endregion

    #region Success

    [Fact(DisplayName = "PatchUserGoal Partial Update Only Provided Field Preserves Remaining Fields And Active")]
    public async Task PatchUserGoal_PartialUpdate_PreservesOmittedFieldsAndReturnsOk()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var originalExpireAt = DateTime.Today.AddDays(-5); // Existing expired date must remain untouched when omitted
        var goal = GoalEntityFaker.Create().Generate();
        goal.UserId = user.Id;
        goal.Name = "Meta Original";
        goal.Description = "Descricao Original";
        goal.Amount = 1500;
        goal.IsPercent = false;
        goal.ExpireAt = originalExpireAt;
        goal.Active = true;
        origin.Goal.Add(goal);
        await origin.SaveChangesAsync();

        var request = new PatchUserGoalRequestBuilder()
            .WithEmail(user.Email)
            .WithId(goal.Id)
            .WithNoFields()
            .WithName("  Meta Atualizada  ");
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchUserGoal(request);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var apiSuccess = okResult.Value.Should().BeOfType<ResponseApiSucess>().Subject;
        var payload = apiSuccess.Data.Should().BeOfType<PatchUserGoalResponse>().Subject;
        payload.Code.Should().Be((int)EnumErrosApi.PATCHUSERGOALASYNC_CORESERVICE_200_UPDATED);
        payload.Message.Should().Be(EnumErrosApi.PATCHUSERGOALASYNC_CORESERVICE_200_UPDATED.GetDescription());

        var updated = await origin.Goal.AsNoTracking().FirstOrDefaultAsync(x => x.Id == goal.Id);
        updated.Should().NotBeNull();
        updated!.Name.Should().Be("Meta Atualizada");
        updated.Description.Should().Be("Descricao Original");
        updated.Amount.Should().Be(1500);
        updated.IsPercent.Should().BeFalse();
        updated.ExpireAt.Date.Should().Be(originalExpireAt.Date);
        updated.Active.Should().BeTrue();
        LogTestResult(nameof(PatchUserGoal_PartialUpdate_PreservesOmittedFieldsAndReturnsOk), result, passed: true);
    }

    [Fact(DisplayName = "PatchUserGoal Full Update With Same Name And Percent Mode Persists All Fields")]
    public async Task PatchUserGoal_FullUpdateSameNamePercent_UpdatesAllFieldsAndReturnsOk()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var goal = GoalEntityFaker.Create().Generate();
        goal.UserId = user.Id;
        goal.Name = "Poupanca";
        goal.Description = "Old";
        goal.Amount = 2000;
        goal.IsPercent = false;
        goal.Active = true;
        origin.Goal.Add(goal);
        await origin.SaveChangesAsync();

        var newExpireAt = DateTime.Today.AddMonths(12);
        var request = new PatchUserGoalRequestBuilder()
            .WithEmail(user.Email)
            .WithId(goal.Id)
            .WithName("Poupanca")
            .WithDescription("Economizar 25% da renda")
            .WithAmount(25)
            .WithIsPercent(true)
            .WithExpireAt(newExpireAt);
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchUserGoal(request);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var apiSuccess = okResult.Value.Should().BeOfType<ResponseApiSucess>().Subject;
        var payload = apiSuccess.Data.Should().BeOfType<PatchUserGoalResponse>().Subject;
        payload.Code.Should().Be((int)EnumErrosApi.PATCHUSERGOALASYNC_CORESERVICE_200_UPDATED);

        var updated = await origin.Goal.AsNoTracking().FirstOrDefaultAsync(x => x.Id == goal.Id);
        updated.Should().NotBeNull();
        updated!.Name.Should().Be("Poupanca");
        updated.Description.Should().Be("Economizar 25% da renda");
        updated.Amount.Should().Be(25);
        updated.IsPercent.Should().BeTrue();
        updated.ExpireAt.Date.Should().Be(newExpireAt.Date);
        updated.Active.Should().BeTrue();
        LogTestResult(nameof(PatchUserGoal_FullUpdateSameNamePercent_UpdatesAllFieldsAndReturnsOk), result, passed: true);
    }

    #endregion
}
