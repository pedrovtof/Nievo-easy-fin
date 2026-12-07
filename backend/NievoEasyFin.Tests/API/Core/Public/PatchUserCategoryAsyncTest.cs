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
/// Service integration tests for <see cref="NievoEasyFin.Application.Services.Base.CoreUserService.PatchUserCategory"/>.
/// </summary>
public class PatchUserCategoryAsyncTest : AccountsServiceTestBase
{
    public PatchUserCategoryAsyncTest(ITestOutputHelper output) : base(output) { }

    #region BadRequest Errors

    [Fact(DisplayName = "PatchUserCategory When Email Is Empty Returns BadRequest")]
    public async Task PatchUserCategory_WhenEmailIsEmpty_ReturnsBadRequest()
    {
        var request = new PatchUserCategoryRequestBuilder().WithEmail("");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchUserCategory(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_400_EMPTY_EMAIL.GetDescription());
        LogTestResult(nameof(PatchUserCategory_WhenEmailIsEmpty_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PatchUserCategory When Email Is Invalid Returns BadRequest")]
    public async Task PatchUserCategory_WhenEmailIsInvalid_ReturnsBadRequest()
    {
        var request = new PatchUserCategoryRequestBuilder().WithEmail("invalid-email");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchUserCategory(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_400_INVALID_EMAIL.GetDescription());
        LogTestResult(nameof(PatchUserCategory_WhenEmailIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PatchUserCategory When Id Is Invalid Returns BadRequest")]
    public async Task PatchUserCategory_WhenIdIsInvalid_ReturnsBadRequest()
    {
        var request = new PatchUserCategoryRequestBuilder().WithId(0);
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchUserCategory(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_400_INVALID_ID.GetDescription());
        LogTestResult(nameof(PatchUserCategory_WhenIdIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PatchUserCategory When No Fields Provided Returns BadRequest")]
    public async Task PatchUserCategory_WhenNoFieldsProvided_ReturnsBadRequest()
    {
        var request = new PatchUserCategoryRequestBuilder().WithNoFields();
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchUserCategory(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_400_NO_FIELDS_TO_UPDATE.GetDescription());
        LogTestResult(nameof(PatchUserCategory_WhenNoFieldsProvided_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PatchUserCategory When Name Is Empty Returns BadRequest")]
    public async Task PatchUserCategory_WhenNameIsEmpty_ReturnsBadRequest()
    {
        var request = new PatchUserCategoryRequestBuilder().WithNoFields().WithName("   ");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchUserCategory(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_400_EMPTY_NAME.GetDescription());
        LogTestResult(nameof(PatchUserCategory_WhenNameIsEmpty_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PatchUserCategory When Name Length Is Invalid Returns BadRequest")]
    public async Task PatchUserCategory_WhenNameLengthIsInvalid_ReturnsBadRequest()
    {
        var request = new PatchUserCategoryRequestBuilder().WithNoFields().WithName("X");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchUserCategory(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_400_INVALID_NAME.GetDescription());
        LogTestResult(nameof(PatchUserCategory_WhenNameLengthIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PatchUserCategory When Description Exceeds 255 Characters Returns BadRequest")]
    public async Task PatchUserCategory_WhenDescriptionTooLong_ReturnsBadRequest()
    {
        var request = new PatchUserCategoryRequestBuilder().WithNoFields().WithDescription(new string('Z', 256));
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchUserCategory(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_400_INVALID_DESCRIPTION.GetDescription());
        LogTestResult(nameof(PatchUserCategory_WhenDescriptionTooLong_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PatchUserCategory When Goal Is Negative Returns BadRequest")]
    public async Task PatchUserCategory_WhenGoalIsNegative_ReturnsBadRequest()
    {
        var request = new PatchUserCategoryRequestBuilder().WithNoFields().WithGoal(-1);
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchUserCategory(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_400_INVALID_GOAL.GetDescription());
        LogTestResult(nameof(PatchUserCategory_WhenGoalIsNegative_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PatchUserCategory When ParentCategory Is Negative Returns BadRequest")]
    public async Task PatchUserCategory_WhenParentCategoryIsNegative_ReturnsBadRequest()
    {
        var request = new PatchUserCategoryRequestBuilder().WithNoFields().WithParentCategory(-2);
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchUserCategory(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_400_INVALID_PARENT_CATEGORY.GetDescription());
        LogTestResult(nameof(PatchUserCategory_WhenParentCategoryIsNegative_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PatchUserCategory When Both Goal And ParentCategory Positive Returns BadRequest")]
    public async Task PatchUserCategory_WhenBothGoalAndParentProvided_ReturnsBadRequest()
    {
        var request = new PatchUserCategoryRequestBuilder()
            .WithNoFields()
            .WithGoal(1)
            .WithParentCategory(2);
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchUserCategory(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_400_CATEGORY_ONLY_CAN_HAVE_ONE_GOAL_OR_PARENT.GetDescription());
        LogTestResult(nameof(PatchUserCategory_WhenBothGoalAndParentProvided_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PatchUserCategory When Clearing Goal Without Parent Leaves Neither Returns BadRequest")]
    public async Task PatchUserCategory_WhenClearingGoalLeavesXorInvalid_ReturnsBadRequest()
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

        var category = CategoryEntityFaker.Create().Generate();
        category.UserId = user.Id;
        category.GoalId = goal.Id;
        category.ParentCategory = null;
        category.Active = true;
        origin.Category.Add(category);
        await origin.SaveChangesAsync();

        var request = new PatchUserCategoryRequestBuilder()
            .WithEmail(user.Email)
            .WithId(category.Id)
            .WithNoFields()
            .WithGoal(0);
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchUserCategory(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_400_CATEGORY_ONLY_CAN_HAVE_ONE_GOAL_OR_PARENT.GetDescription());
        LogTestResult(nameof(PatchUserCategory_WhenClearingGoalLeavesXorInvalid_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PatchUserCategory When ParentCategory Equals Own Id Returns BadRequest")]
    public async Task PatchUserCategory_WhenSelfParentReference_ReturnsBadRequest()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var category = CategoryEntityFaker.Create().Generate();
        category.UserId = user.Id;
        category.GoalId = 1;
        category.ParentCategory = null;
        category.Active = true;
        origin.Category.Add(category);
        await origin.SaveChangesAsync();

        var request = new PatchUserCategoryRequestBuilder()
            .WithEmail(user.Email)
            .WithId(category.Id)
            .WithNoFields()
            .WithParentCategory(category.Id);
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchUserCategory(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_400_SELF_PARENT_NOT_ALLOWED.GetDescription());
        LogTestResult(nameof(PatchUserCategory_WhenSelfParentReference_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PatchUserCategory When ParentCategory Creates Ancestor Cycle Returns BadRequest")]
    public async Task PatchUserCategory_WhenCircularParentHierarchy_ReturnsBadRequest()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var catA = CategoryEntityFaker.Create().Generate();
        catA.Id = 10;
        catA.UserId = user.Id;
        catA.Name = "Root";
        catA.GoalId = 1;
        catA.ParentCategory = null;
        catA.Active = true;

        var catB = CategoryEntityFaker.Create().Generate();
        catB.Id = 11;
        catB.UserId = user.Id;
        catB.Name = "Child";
        catB.GoalId = null;
        catB.ParentCategory = catA.Id;
        catB.Active = true;

        var catC = CategoryEntityFaker.Create().Generate();
        catC.Id = 12;
        catC.UserId = user.Id;
        catC.Name = "GrandChild";
        catC.GoalId = null;
        catC.ParentCategory = catB.Id;
        catC.Active = true;

        origin.Category.AddRange(catA, catB, catC);
        await origin.SaveChangesAsync();

        // Attempting to set Root.ParentCategory = GrandChild creates cycle 10 -> 12 -> 11 -> 10
        var request = new PatchUserCategoryRequestBuilder()
            .WithEmail(user.Email)
            .WithId(catA.Id)
            .WithNoFields()
            .WithParentCategory(catC.Id);
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchUserCategory(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_400_CIRCULAR_PARENT_NOT_ALLOWED.GetDescription());
        LogTestResult(nameof(PatchUserCategory_WhenCircularParentHierarchy_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PatchUserCategory When Duplicate Category Name Exists For User Returns BadRequest")]
    public async Task PatchUserCategory_WhenDuplicateName_ReturnsBadRequest()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var cat1 = CategoryEntityFaker.Create().Generate();
        cat1.Id = 1;
        cat1.UserId = user.Id;
        cat1.Name = "Mercado";
        cat1.Active = true;

        var cat2 = CategoryEntityFaker.Create().Generate();
        cat2.Id = 2;
        cat2.UserId = user.Id;
        cat2.Name = "Transporte";
        cat2.Active = true;

        origin.Category.AddRange(cat1, cat2);
        await origin.SaveChangesAsync();

        var request = new PatchUserCategoryRequestBuilder()
            .WithEmail(user.Email)
            .WithId(cat1.Id)
            .WithNoFields()
            .WithName("Transporte");
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchUserCategory(request);

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_400_CATEGORY_ALREADY_EXIST.GetDescription());
        LogTestResult(nameof(PatchUserCategory_WhenDuplicateName_ReturnsBadRequest), result, passed: true);
    }

    #endregion

    #region NotFound Errors

    [Fact(DisplayName = "PatchUserCategory When User Not Found Returns NotFound")]
    public async Task PatchUserCategory_WhenUserNotFound_ReturnsNotFound()
    {
        var request = new PatchUserCategoryRequestBuilder().WithEmail("missing@nievo.com");
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchUserCategory(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_404_USER_NOT_FOUND.GetDescription());
        LogTestResult(nameof(PatchUserCategory_WhenUserNotFound_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "PatchUserCategory When Category Not Found Or Inactive Returns NotFound")]
    public async Task PatchUserCategory_WhenCategoryNotFound_ReturnsNotFound()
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

        var request = new PatchUserCategoryRequestBuilder()
            .WithEmail(user.Email)
            .WithId(inactiveCategory.Id)
            .WithNoFields()
            .WithName("Nova Categoria");
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchUserCategory(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_404_CATEGORY_NOT_FOUND.GetDescription());
        LogTestResult(nameof(PatchUserCategory_WhenCategoryNotFound_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "PatchUserCategory When Target Goal Not Found Or Owned By Another User Returns NotFound")]
    public async Task PatchUserCategory_WhenTargetGoalNotFound_ReturnsNotFound()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var category = CategoryEntityFaker.Create().Generate();
        category.UserId = user.Id;
        category.Active = true;
        origin.Category.Add(category);
        await origin.SaveChangesAsync();

        var request = new PatchUserCategoryRequestBuilder()
            .WithEmail(user.Email)
            .WithId(category.Id)
            .WithNoFields()
            .WithGoal(999);
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchUserCategory(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_404_GOAL_NOT_FOUND.GetDescription());
        LogTestResult(nameof(PatchUserCategory_WhenTargetGoalNotFound_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "PatchUserCategory When Target ParentCategory Not Found Returns NotFound")]
    public async Task PatchUserCategory_WhenTargetParentNotFound_ReturnsNotFound()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var category = CategoryEntityFaker.Create().Generate();
        category.UserId = user.Id;
        category.Active = true;
        origin.Category.Add(category);
        await origin.SaveChangesAsync();

        var request = new PatchUserCategoryRequestBuilder()
            .WithEmail(user.Email)
            .WithId(category.Id)
            .WithNoFields()
            .WithParentCategory(999);
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchUserCategory(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Messages.Should().Contain(EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_404_PARENT_CATEGORY_NOT_FOUND.GetDescription());
        LogTestResult(nameof(PatchUserCategory_WhenTargetParentNotFound_ReturnsNotFound), result, passed: true);
    }

    #endregion

    #region Success

    [Fact(DisplayName = "PatchUserCategory Switches From Goal To ParentCategory Preserving XOR And Active")]
    public async Task PatchUserCategory_SwitchGoalToParentCategory_UpdatesAndReturnsOk()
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

        var parentCat = CategoryEntityFaker.Create().Generate();
        parentCat.Id = 1;
        parentCat.UserId = user.Id;
        parentCat.Name = "Despesas Fixas";
        parentCat.GoalId = goal.Id;
        parentCat.ParentCategory = null;
        parentCat.Active = true;

        var targetCat = CategoryEntityFaker.Create().Generate();
        targetCat.Id = 2;
        targetCat.UserId = user.Id;
        targetCat.Name = "Internet";
        targetCat.Description = "Fibra";
        targetCat.GoalId = goal.Id;
        targetCat.ParentCategory = null;
        targetCat.Active = true;

        origin.Category.AddRange(parentCat, targetCat);
        await origin.SaveChangesAsync();

        var request = new PatchUserCategoryRequestBuilder()
            .WithEmail(user.Email)
            .WithId(targetCat.Id)
            .WithNoFields()
            .WithParentCategory(parentCat.Id)
            .WithDescription("Internet Residencial");
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchUserCategory(request);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var apiSuccess = okResult.Value.Should().BeOfType<ResponseApiSucess>().Subject;
        var payload = apiSuccess.Data.Should().BeOfType<PatchUserCategoryResponse>().Subject;
        payload.Code.Should().Be((int)EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_200_UPDATED);
        payload.Message.Should().Be(EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_200_UPDATED.GetDescription());

        var updated = await origin.Category.AsNoTracking().FirstOrDefaultAsync(x => x.Id == targetCat.Id);
        updated.Should().NotBeNull();
        updated!.Name.Should().Be("Internet");
        updated.Description.Should().Be("Internet Residencial");
        updated.GoalId.Should().BeNull();
        updated.ParentCategory.Should().Be(parentCat.Id);
        updated.Active.Should().BeTrue();
        LogTestResult(nameof(PatchUserCategory_SwitchGoalToParentCategory_UpdatesAndReturnsOk), result, passed: true);
    }

    [Fact(DisplayName = "PatchUserCategory Switches From ParentCategory To Goal Preserving XOR And Active")]
    public async Task PatchUserCategory_SwitchParentCategoryToGoal_UpdatesAndReturnsOk()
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

        var parentCat = CategoryEntityFaker.Create().Generate();
        parentCat.Id = 1;
        parentCat.UserId = user.Id;
        parentCat.Name = "Moradia";
        parentCat.GoalId = goal.Id;
        parentCat.ParentCategory = null;
        parentCat.Active = true;

        var childCat = CategoryEntityFaker.Create().Generate();
        childCat.Id = 2;
        childCat.UserId = user.Id;
        childCat.Name = "Energia";
        childCat.GoalId = null;
        childCat.ParentCategory = parentCat.Id;
        childCat.Active = true;

        origin.Category.AddRange(parentCat, childCat);
        await origin.SaveChangesAsync();

        var request = new PatchUserCategoryRequestBuilder()
            .WithEmail(user.Email)
            .WithId(childCat.Id)
            .WithNoFields()
            .WithName("  Energia Eletrica  ")
            .WithGoal(goal.Id)
            .WithParentCategory(0);
        var service = CreateUserService(origin, replica, authOrigin, authReplica);

        var result = await service.PatchUserCategory(request);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var apiSuccess = okResult.Value.Should().BeOfType<ResponseApiSucess>().Subject;
        var payload = apiSuccess.Data.Should().BeOfType<PatchUserCategoryResponse>().Subject;
        payload.Code.Should().Be((int)EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_200_UPDATED);

        var updated = await origin.Category.AsNoTracking().FirstOrDefaultAsync(x => x.Id == childCat.Id);
        updated.Should().NotBeNull();
        updated!.Name.Should().Be("Energia Eletrica");
        updated.GoalId.Should().Be(goal.Id);
        updated.ParentCategory.Should().BeNull();
        updated.Active.Should().BeTrue();
        LogTestResult(nameof(PatchUserCategory_SwitchParentCategoryToGoal_UpdatesAndReturnsOk), result, passed: true);
    }

    #endregion
}
