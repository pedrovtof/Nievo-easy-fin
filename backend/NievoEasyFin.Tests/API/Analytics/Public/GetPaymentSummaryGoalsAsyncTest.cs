using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NievoEasyFin.Application.Data.Entities;
using NievoEasyFin.Application.Extensions.Enum;
using NievoEasyFin.Application.Interfaces.Enum;
using NievoEasyFin.Application.Interfaces.Response;
using NievoEasyFin.Application.Models;
using NievoEasyFin.Application.Services.Base;
using NievoEasyFin.Tests.Build.Request;
using NievoEasyFin.Tests.Mocks.Database;
using NievoEasyFin.Tests.Mocks.Fakers;
using NSubstitute;
using Xunit.Abstractions;

namespace NievoEasyFin.Tests.API.Analytics.Public;

/// <summary>
/// Unit and integration tests for <c>GET /api/public/v1/payment/summary-goals</c>
/// covering 100% of FluentValidation rules, period and lookback boundaries, unexpected query filters,
/// active user verification without CoreReplica queries on 404, signed SQL aggregation,
/// conditional in-memory subcategory-to-goal resolution, cycle protection, active goal filtering,
/// status/situation filters, pagination by goals, and exact dynamic JSON schema serialization.
/// </summary>
public class GetPaymentSummaryGoalsAsyncTest : AnalyticsServiceTestBase
{
    private static readonly DateTime FixedUtcNow = new(2026, 6, 15, 12, 0, 0, DateTimeKind.Utc);

    public GetPaymentSummaryGoalsAsyncTest(ITestOutputHelper output) : base(output) { }

    private static ResponseApiError AssertBadRequestWithEnum(IActionResult result, EnumErrosApi expectedEnum)
    {
        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequest.StatusCode.Should().Be(StatusCodes.Status400BadRequest);

        var error = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        error.Error.Should().BeTrue();
        error.Errors.Should().Be(error.Messages.Count);
        error.Code.Should().Contain((int)expectedEnum);
        error.Messages.Should().Contain(expectedEnum.GetDescription());
        return error;
    }

    private static GoalEntity BuildGoal(
        int id,
        int userId,
        string name,
        int amount,
        bool isPercent,
        bool active = true)
    {
        var goal = GoalEntityFaker.Create().Generate();
        goal.Id = id;
        goal.UserId = userId;
        goal.Name = name;
        goal.Amount = amount;
        goal.IsPercent = isPercent;
        goal.Active = active;
        return goal;
    }

    private static CategoryEntity BuildCategory(
        int id,
        int userId,
        string name,
        int? goalId = null,
        int? parentCategory = null,
        bool active = true)
    {
        var category = CategoryEntityFaker.Create().Generate();
        category.Id = id;
        category.UserId = userId;
        category.Name = name;
        category.GoalId = goalId;
        category.ParentCategory = parentCategory;
        category.Active = active;
        return category;
    }

    private static TransactionEntity BuildTransaction(
        int userId,
        int? categoryId,
        DateTime payDate,
        decimal signedAmount,
        EnumTransactionSituation situation = EnumTransactionSituation.SAIDA,
        EnumTransactionStatus status = EnumTransactionStatus.EFETIVADO)
    {
        var tx = TransactionEntityFaker.Create().Generate();
        tx.UserId = userId;
        tx.CategorieId = categoryId;
        tx.PayDate = payDate;
        tx.Amount = signedAmount;
        tx.TransactionSituationId = (int)situation;
        tx.TransactionStatusId = (int)status;
        tx.TransactionTypeId = (int)EnumTransactionType.PIX;
        tx.SchedulerId = null;
        return tx;
    }

    private static GetPaymentSummaryGoalsRequestBuilder CreateDeterministicRequest()
        => new GetPaymentSummaryGoalsRequestBuilder().WithPeriodRange("2025-05", "2025-06");

    #region BadRequest Errors

    [Fact(DisplayName = "GetPaymentSummaryGoalsAsync When Email Is Empty Returns 400 BadRequest")]
    public async Task GetPaymentSummaryGoalsAsync_WhenEmailIsEmpty_ReturnsBadRequest()
    {
        var (_, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (_, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateAnalyticsPaymentService(authReplica, coreReplica, () => FixedUtcNow);
        var request = CreateDeterministicRequest().WithEmptyEmail();

        var result = await service.GetPaymentSummaryGoalsAsync(request);

        AssertBadRequestWithEnum(result, EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_EMPTY_EMAIL);
        LogTestResult(nameof(GetPaymentSummaryGoalsAsync_WhenEmailIsEmpty_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryGoalsAsync When Email Is Invalid Returns 400 BadRequest")]
    public async Task GetPaymentSummaryGoalsAsync_WhenEmailIsInvalid_ReturnsBadRequest()
    {
        var (_, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (_, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateAnalyticsPaymentService(authReplica, coreReplica, () => FixedUtcNow);
        var request = CreateDeterministicRequest().WithInvalidEmail();

        var result = await service.GetPaymentSummaryGoalsAsync(request);

        AssertBadRequestWithEnum(result, EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_EMAIL);
        LogTestResult(nameof(GetPaymentSummaryGoalsAsync_WhenEmailIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryGoalsAsync When Page Is Less Or Equal To Zero Returns 400 BadRequest")]
    public async Task GetPaymentSummaryGoalsAsync_WhenPageIsInvalid_ReturnsBadRequest()
    {
        var (_, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (_, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateAnalyticsPaymentService(authReplica, coreReplica, () => FixedUtcNow);
        var request = CreateDeterministicRequest().WithInvalidPage();

        var result = await service.GetPaymentSummaryGoalsAsync(request);

        AssertBadRequestWithEnum(result, EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_PAGE);
        LogTestResult(nameof(GetPaymentSummaryGoalsAsync_WhenPageIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryGoalsAsync When PageSize Is Less Or Equal To Zero Returns 400 BadRequest")]
    public async Task GetPaymentSummaryGoalsAsync_WhenPageSizeIsZeroOrNegative_ReturnsBadRequest()
    {
        var (_, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (_, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateAnalyticsPaymentService(authReplica, coreReplica, () => FixedUtcNow);
        var request = CreateDeterministicRequest().WithInvalidPageSize();

        var result = await service.GetPaymentSummaryGoalsAsync(request);

        AssertBadRequestWithEnum(result, EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_PAGE_SIZE);
        LogTestResult(nameof(GetPaymentSummaryGoalsAsync_WhenPageSizeIsZeroOrNegative_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryGoalsAsync When PageSize Exceeds 50 Returns 400 BadRequest")]
    public async Task GetPaymentSummaryGoalsAsync_WhenPageSizeExceeds50_ReturnsBadRequest()
    {
        var (_, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (_, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateAnalyticsPaymentService(authReplica, coreReplica, () => FixedUtcNow);
        var request = CreateDeterministicRequest().WithPageSizeExceedingLimit();

        var result = await service.GetPaymentSummaryGoalsAsync(request);

        AssertBadRequestWithEnum(result, EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_PAGE_SIZE);
        LogTestResult(nameof(GetPaymentSummaryGoalsAsync_WhenPageSizeExceeds50_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryGoalsAsync When TransactionStatusId Is Invalid Enum Value Returns 400 BadRequest")]
    public async Task GetPaymentSummaryGoalsAsync_WhenTransactionStatusIdIsInvalid_ReturnsBadRequest()
    {
        var (_, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (_, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateAnalyticsPaymentService(authReplica, coreReplica, () => FixedUtcNow);
        var request = CreateDeterministicRequest().WithInvalidTransactionStatusId();

        var result = await service.GetPaymentSummaryGoalsAsync(request);

        AssertBadRequestWithEnum(result, EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_TRANSACTION_STATUS_ID);
        LogTestResult(nameof(GetPaymentSummaryGoalsAsync_WhenTransactionStatusIdIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryGoalsAsync When TransactionSituationId Is Invalid Enum Value Returns 400 BadRequest")]
    public async Task GetPaymentSummaryGoalsAsync_WhenTransactionSituationIdIsInvalid_ReturnsBadRequest()
    {
        var (_, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (_, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateAnalyticsPaymentService(authReplica, coreReplica, () => FixedUtcNow);
        var request = CreateDeterministicRequest().WithInvalidTransactionSituationId();

        var result = await service.GetPaymentSummaryGoalsAsync(request);

        AssertBadRequestWithEnum(result, EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_TRANSACTION_SITUATION_ID);
        LogTestResult(nameof(GetPaymentSummaryGoalsAsync_WhenTransactionSituationIdIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryGoalsAsync When StartPeriod Is Empty Returns 400 BadRequest")]
    public async Task GetPaymentSummaryGoalsAsync_WhenStartPeriodIsEmpty_ReturnsBadRequest()
    {
        var (_, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (_, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateAnalyticsPaymentService(authReplica, coreReplica, () => FixedUtcNow);
        var request = CreateDeterministicRequest().WithEmptyStartPeriod();

        var result = await service.GetPaymentSummaryGoalsAsync(request);

        AssertBadRequestWithEnum(result, EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_EMPTY_START_PERIOD);
        LogTestResult(nameof(GetPaymentSummaryGoalsAsync_WhenStartPeriodIsEmpty_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryGoalsAsync When StartPeriod Has Invalid Format Returns 400 BadRequest")]
    public async Task GetPaymentSummaryGoalsAsync_WhenStartPeriodHasInvalidFormat_ReturnsBadRequest()
    {
        var (_, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (_, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateAnalyticsPaymentService(authReplica, coreReplica, () => FixedUtcNow);

        var invalidMonthRequest = CreateDeterministicRequest().WithInvalidStartPeriod("2025-13");
        var invalidMonthResult = await service.GetPaymentSummaryGoalsAsync(invalidMonthRequest);
        AssertBadRequestWithEnum(invalidMonthResult, EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_START_PERIOD_FORMAT);

        var fullDateRequest = CreateDeterministicRequest().WithInvalidStartPeriod("2025-05-01");
        var fullDateResult = await service.GetPaymentSummaryGoalsAsync(fullDateRequest);
        AssertBadRequestWithEnum(fullDateResult, EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_START_PERIOD_FORMAT);

        var zeroYearRequest = CreateDeterministicRequest().WithInvalidStartPeriod("0000-05");
        var zeroYearResult = await service.GetPaymentSummaryGoalsAsync(zeroYearRequest);
        AssertBadRequestWithEnum(zeroYearResult, EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_START_PERIOD_FORMAT);

        LogTestResult(nameof(GetPaymentSummaryGoalsAsync_WhenStartPeriodHasInvalidFormat_ReturnsBadRequest), invalidMonthResult, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryGoalsAsync When EndPeriod Is Empty Returns 400 BadRequest")]
    public async Task GetPaymentSummaryGoalsAsync_WhenEndPeriodIsEmpty_ReturnsBadRequest()
    {
        var (_, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (_, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateAnalyticsPaymentService(authReplica, coreReplica, () => FixedUtcNow);
        var request = CreateDeterministicRequest().WithEmptyEndPeriod();

        var result = await service.GetPaymentSummaryGoalsAsync(request);

        AssertBadRequestWithEnum(result, EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_EMPTY_END_PERIOD);
        LogTestResult(nameof(GetPaymentSummaryGoalsAsync_WhenEndPeriodIsEmpty_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryGoalsAsync When EndPeriod Has Invalid Format Returns 400 BadRequest")]
    public async Task GetPaymentSummaryGoalsAsync_WhenEndPeriodHasInvalidFormat_ReturnsBadRequest()
    {
        var (_, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (_, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateAnalyticsPaymentService(authReplica, coreReplica, () => FixedUtcNow);

        var slashFormatRequest = CreateDeterministicRequest().WithInvalidEndPeriod("2025/06");
        var slashFormatResult = await service.GetPaymentSummaryGoalsAsync(slashFormatRequest);
        AssertBadRequestWithEnum(slashFormatResult, EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_END_PERIOD_FORMAT);

        var zeroYearRequest = CreateDeterministicRequest().WithInvalidEndPeriod("0000-06");
        var zeroYearResult = await service.GetPaymentSummaryGoalsAsync(zeroYearRequest);
        AssertBadRequestWithEnum(zeroYearResult, EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_END_PERIOD_FORMAT);

        LogTestResult(nameof(GetPaymentSummaryGoalsAsync_WhenEndPeriodHasInvalidFormat_ReturnsBadRequest), slashFormatResult, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryGoalsAsync When Unexpected Query Filter Is Provided Returns 400 BadRequest")]
    public async Task GetPaymentSummaryGoalsAsync_WhenUnexpectedQueryFilterProvided_ReturnsBadRequest()
    {
        var (_, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (_, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateAnalyticsPaymentService(authReplica, coreReplica, () => FixedUtcNow);
        var request = CreateDeterministicRequest().WithUnexpectedQueryParameters("goal_id", "from_date");

        var result = await service.GetPaymentSummaryGoalsAsync(request);

        AssertBadRequestWithEnum(result, EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_UNEXPECTED_QUERY_FILTER);
        LogTestResult(nameof(GetPaymentSummaryGoalsAsync_WhenUnexpectedQueryFilterProvided_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryGoalsAsync When StartPeriod Is Greater Than EndPeriod Returns 400 BadRequest")]
    public async Task GetPaymentSummaryGoalsAsync_WhenStartPeriodGreaterThanEndPeriod_ReturnsBadRequest()
    {
        var (_, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (_, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateAnalyticsPaymentService(authReplica, coreReplica, () => FixedUtcNow);
        var request = CreateDeterministicRequest().WithPeriodRange("2025-07", "2025-06");

        var result = await service.GetPaymentSummaryGoalsAsync(request);

        AssertBadRequestWithEnum(result, EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_PERIOD_RANGE);
        LogTestResult(nameof(GetPaymentSummaryGoalsAsync_WhenStartPeriodGreaterThanEndPeriod_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryGoalsAsync When Period Exceeds 12 Grouped Months Returns 400 BadRequest")]
    public async Task GetPaymentSummaryGoalsAsync_WhenPeriodExceeds12GroupedMonths_ReturnsBadRequest()
    {
        var (_, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (_, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateAnalyticsPaymentService(authReplica, coreReplica, () => FixedUtcNow);
        var request = CreateDeterministicRequest().WithPeriodRange("2025-01", "2026-01");

        var result = await service.GetPaymentSummaryGoalsAsync(request);

        AssertBadRequestWithEnum(result, EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_PERIOD_EXCEEDS_MAX_MONTHS);
        LogTestResult(nameof(GetPaymentSummaryGoalsAsync_WhenPeriodExceeds12GroupedMonths_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryGoalsAsync When StartPeriod Exceeds 2-Year Lookback Returns 400 BadRequest")]
    public async Task GetPaymentSummaryGoalsAsync_WhenStartPeriodExceeds2YearLookback_ReturnsBadRequest()
    {
        var (_, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (_, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateAnalyticsPaymentService(authReplica, coreReplica, () => FixedUtcNow);
        var request = CreateDeterministicRequest().WithPeriodRange("2024-05", "2024-06");

        var result = await service.GetPaymentSummaryGoalsAsync(request);

        AssertBadRequestWithEnum(result, EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_PERIOD_EXCEEDS_MAX_LOOKBACK);
        LogTestResult(nameof(GetPaymentSummaryGoalsAsync_WhenStartPeriodExceeds2YearLookback_ReturnsBadRequest), result, passed: true);
    }

    #endregion

    #region NotFound Errors

    [Fact(DisplayName = "GetPaymentSummaryGoalsAsync When User Does Not Exist Returns 404 NotFound Without Querying CoreReplica")]
    public async Task GetPaymentSummaryGoalsAsync_WhenUserDoesNotExist_ReturnsNotFoundWithoutQueryingCoreReplica()
    {
        var (_, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (_, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var spyTransactionModel = Substitute.ForPartsOf<AnalyticsTransactionModel>(coreReplica);
        var service = new AnalyticsPaymentService(
            new AnalyticsUserModel(authReplica),
            spyTransactionModel,
            () => FixedUtcNow
        );
        var request = CreateDeterministicRequest().WithEmail("ghost.goals@nievo.com");

        var result = await service.GetPaymentSummaryGoalsAsync(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFound.StatusCode.Should().Be(StatusCodes.Status404NotFound);
        var error = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        error.Error.Should().BeTrue();
        error.Errors.Should().Be(1);
        error.Code.Should().Equal((int)EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_404_USER_NOT_FOUND);
        error.Messages.Should().Equal(EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_404_USER_NOT_FOUND.GetDescription());

        await spyTransactionModel.DidNotReceive().GetPaymentSummaryGoalsTransactionsAsync(
            Arg.Any<int>(),
            Arg.Any<DateTime>(),
            Arg.Any<DateTime>(),
            Arg.Any<EnumTransactionStatus?>(),
            Arg.Any<EnumTransactionSituation?>()
        );
        await spyTransactionModel.DidNotReceive().GetUserCategoryGoalHierarchyAsync(Arg.Any<int>());

        LogTestResult(nameof(GetPaymentSummaryGoalsAsync_WhenUserDoesNotExist_ReturnsNotFoundWithoutQueryingCoreReplica), result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryGoalsAsync When User Is Inactive Returns 404 NotFound Without Querying CoreReplica")]
    public async Task GetPaymentSummaryGoalsAsync_WhenUserIsInactive_ReturnsNotFoundWithoutQueryingCoreReplica()
    {
        var (coreOrigin, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var inactiveUser = UserEntityFaker.Create().Generate();
        inactiveUser.Id = 77;
        inactiveUser.StatusId = (int)EnumUserStatus.INACTIVE;
        authOrigin.Users.Add(inactiveUser);
        await authOrigin.SaveChangesAsync();

        var goal = BuildGoal(1, inactiveUser.Id, "Essenciais", 50, isPercent: true);
        var category = BuildCategory(1, inactiveUser.Id, "Mercado", goalId: goal.Id);
        coreOrigin.Goal.Add(goal);
        coreOrigin.Category.Add(category);
        coreOrigin.Transaction.Add(BuildTransaction(inactiveUser.Id, category.Id, new DateTime(2025, 6, 10), -250m));
        await coreOrigin.SaveChangesAsync();
        await SyncAnalyticsGoalsAndTransactionsAsync(coreOrigin);

        var spyTransactionModel = Substitute.ForPartsOf<AnalyticsTransactionModel>(coreReplica);
        var service = new AnalyticsPaymentService(
            new AnalyticsUserModel(authReplica),
            spyTransactionModel,
            () => FixedUtcNow
        );
        var request = CreateDeterministicRequest().WithEmail(inactiveUser.Email!);

        var result = await service.GetPaymentSummaryGoalsAsync(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFound.StatusCode.Should().Be(StatusCodes.Status404NotFound);
        var error = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        error.Code.Should().Equal((int)EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_404_USER_NOT_FOUND);
        error.Messages.Should().Equal(EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_404_USER_NOT_FOUND.GetDescription());

        await spyTransactionModel.DidNotReceive().GetPaymentSummaryGoalsTransactionsAsync(
            Arg.Any<int>(),
            Arg.Any<DateTime>(),
            Arg.Any<DateTime>(),
            Arg.Any<EnumTransactionStatus?>(),
            Arg.Any<EnumTransactionSituation?>()
        );
        await spyTransactionModel.DidNotReceive().GetUserCategoryGoalHierarchyAsync(Arg.Any<int>());

        LogTestResult(nameof(GetPaymentSummaryGoalsAsync_WhenUserIsInactive_ReturnsNotFoundWithoutQueryingCoreReplica), result, passed: true);
    }

    #endregion

    #region Success

    [Fact(DisplayName = "GetPaymentSummaryGoalsAsync When Active User Has No Transactions In Period Returns 200 Empty Pagination")]
    public async Task GetPaymentSummaryGoalsAsync_WhenNoTransactionsInPeriod_ReturnsEmptyOk()
    {
        var (_, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        user.StatusId = (int)EnumUserStatus.ACTIVE;
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var service = CreateAnalyticsPaymentService(authReplica, coreReplica, () => FixedUtcNow);
        var request = CreateDeterministicRequest().WithEmail(user.Email!);

        var result = await service.GetPaymentSummaryGoalsAsync(request);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.StatusCode.Should().Be(StatusCodes.Status200OK);
        var envelope = ok.Value.Should().BeOfType<ResponseApiSucess>().Subject;
        envelope.Success.Should().BeTrue();
        envelope.Code.Should().Equal((int)EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_200_SUCCESS);

        var paginated = envelope.Data.Should().BeOfType<ResponsePaginationBase<GetPaymentSummaryGoalsResponse>>().Subject;
        paginated.Page.Should().Be(1);
        paginated.PageSize.Should().Be(10);
        paginated.Records.Should().Be(0);
        paginated.Items.Should().BeEmpty();

        LogTestResult(nameof(GetPaymentSummaryGoalsAsync_WhenNoTransactionsInPeriod_ReturnsEmptyOk), result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryGoalsAsync Aggregates Root Categories With Signed Amounts, Enforces Boundaries And Tenant Isolation, And Skips Hierarchy Lookup")]
    public async Task GetPaymentSummaryGoalsAsync_RootCategoriesOnly_PreservesSignedSumsAndSkipsHierarchyLookup()
    {
        var (coreOrigin, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var targetUser = UserEntityFaker.Create().Generate();
        targetUser.Id = 101;
        targetUser.Email = "target.goals@nievo.com";
        targetUser.StatusId = (int)EnumUserStatus.ACTIVE;

        var otherUser = UserEntityFaker.Create().Generate();
        otherUser.Id = 202;
        otherUser.Email = "other.goals@nievo.com";
        otherUser.StatusId = (int)EnumUserStatus.ACTIVE;

        authOrigin.Users.AddRange(targetUser, otherUser);
        await authOrigin.SaveChangesAsync();

        var goalSavings = BuildGoal(1, targetUser.Id, "Investimentos", 2500, isPercent: false);
        var goalLiving = BuildGoal(2, targetUser.Id, "Despesas Fixas", 50, isPercent: true);
        var otherGoal = BuildGoal(3, otherUser.Id, "Meta Outro Usuario", 1000, isPercent: false);

        var catInvest = BuildCategory(10, targetUser.Id, "Aportes", goalId: goalSavings.Id);
        var catRent = BuildCategory(11, targetUser.Id, "Aluguel", goalId: goalLiving.Id);
        var otherCat = BuildCategory(12, otherUser.Id, "Outro", goalId: otherGoal.Id);

        coreOrigin.Goal.AddRange(goalSavings, goalLiving, otherGoal);
        coreOrigin.Category.AddRange(catInvest, catRent, otherCat);

        coreOrigin.Transaction.AddRange(
            // Positive + negative signed sum on Aportes in 2025-06 -> +350.25
            BuildTransaction(targetUser.Id, catInvest.Id, new DateTime(2025, 6, 5, 10, 0, 0), 500.50m, EnumTransactionSituation.ENTRADA),
            BuildTransaction(targetUser.Id, catInvest.Id, new DateTime(2025, 6, 30, 23, 59, 59), -150.25m, EnumTransactionSituation.SAIDA),
            // Negative signed sum on Aluguel in 2025-05 exact start boundary -> -1200.00
            BuildTransaction(targetUser.Id, catRent.Id, new DateTime(2025, 5, 1, 0, 0, 0), -1200.00m, EnumTransactionSituation.SAIDA),
            // Out of range (must be excluded)
            BuildTransaction(targetUser.Id, catRent.Id, new DateTime(2025, 4, 30, 23, 59, 59), -999.00m, EnumTransactionSituation.SAIDA),
            BuildTransaction(targetUser.Id, catRent.Id, new DateTime(2025, 7, 1, 0, 0, 0), -888.00m, EnumTransactionSituation.SAIDA),
            // Transaction with null category (excluded by INNER JOIN)
            BuildTransaction(targetUser.Id, null, new DateTime(2025, 6, 15, 12, 0, 0), -50.00m, EnumTransactionSituation.SAIDA),
            // Other user's transaction (must be excluded)
            BuildTransaction(otherUser.Id, otherCat.Id, new DateTime(2025, 6, 15, 12, 0, 0), -5000.00m, EnumTransactionSituation.SAIDA)
        );
        await coreOrigin.SaveChangesAsync();
        await SyncAnalyticsGoalsAndTransactionsAsync(coreOrigin);

        var spyTransactionModel = Substitute.ForPartsOf<AnalyticsTransactionModel>(coreReplica);
        var service = new AnalyticsPaymentService(
            new AnalyticsUserModel(authReplica),
            spyTransactionModel,
            () => FixedUtcNow
        );
        var request = CreateDeterministicRequest()
            .WithEmail(targetUser.Email!)
            .WithPeriodRange("2025-05", "2025-06");

        var result = await service.GetPaymentSummaryGoalsAsync(request);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var envelope = ok.Value.Should().BeOfType<ResponseApiSucess>().Subject;
        envelope.Code.Should().Equal((int)EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_200_SUCCESS);

        var paginated = envelope.Data.Should().BeOfType<ResponsePaginationBase<GetPaymentSummaryGoalsResponse>>().Subject;
        paginated.Records.Should().Be(2);
        paginated.Items.Should().HaveCount(1);

        var summary = paginated.Items.Single();
        summary.FromPeriod.Should().Be("2025-05");
        summary.ToPeriod.Should().Be("2025-06");
        summary.Details.Should().HaveCount(2);

        // Ordered alphabetically: Despesas Fixas, Investimentos
        summary.Details[0].GoalName.Should().Be("Despesas Fixas");
        summary.Details[0].IsPercent.Should().BeTrue();
        summary.Details[0].GoalAmount.Should().Be(50);
        summary.Details[0].Periods.Keys.Should().Equal("2025-05");
        var mayItems = summary.Details[0].Periods["2025-05"].Should().BeOfType<List<PaymentSummaryGoalsCategoryItemResponse>>().Subject;
        mayItems.Should().ContainSingle();
        mayItems[0].CategoryName.Should().Be("Aluguel");
        mayItems[0].TransactionAmountSum.Should().Be(-1200.00m);

        summary.Details[1].GoalName.Should().Be("Investimentos");
        summary.Details[1].IsPercent.Should().BeFalse();
        summary.Details[1].GoalAmount.Should().Be(2500);
        summary.Details[1].Periods.Keys.Should().Equal("2025-06");
        var junItems = summary.Details[1].Periods["2025-06"].Should().BeOfType<List<PaymentSummaryGoalsCategoryItemResponse>>().Subject;
        junItems.Should().ContainSingle();
        junItems[0].CategoryName.Should().Be("Aportes");
        junItems[0].TransactionAmountSum.Should().Be(350.25m);

        // Query 2 MUST NOT run when no subcategory rows exist
        await spyTransactionModel.DidNotReceive().GetUserCategoryGoalHierarchyAsync(Arg.Any<int>());

        LogTestResult(nameof(GetPaymentSummaryGoalsAsync_RootCategoriesOnly_PreservesSignedSumsAndSkipsHierarchyLookup), result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryGoalsAsync Resolves Single-Level And Multi-Level Subcategories To Active Root Goal In Memory Without Root Transactions")]
    public async Task GetPaymentSummaryGoalsAsync_SubcategoriesWithoutRootTransactions_ResolvesActiveGoalInMemory()
    {
        var (coreOrigin, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        user.Id = 301;
        user.StatusId = (int)EnumUserStatus.ACTIVE;
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var goal = BuildGoal(1, user.Id, "Alimentacao", 30, isPercent: true);

        // Root category has NO direct transactions
        var rootCategory = BuildCategory(10, user.Id, "Comida", goalId: goal.Id, parentCategory: null);
        // 1-level subcategory
        var level1Sub = BuildCategory(11, user.Id, "Supermercado", goalId: null, parentCategory: rootCategory.Id);
        // 2-level intermediate subcategory (also without transactions)
        var level2Sub = BuildCategory(12, user.Id, "Refeicoes Fora", goalId: null, parentCategory: rootCategory.Id);
        // 3-level deep subcategory (has transactions)
        var level3Sub = BuildCategory(13, user.Id, "Cafeteria", goalId: null, parentCategory: level2Sub.Id);

        coreOrigin.Goal.Add(goal);
        coreOrigin.Category.AddRange(rootCategory, level1Sub, level2Sub, level3Sub);
        coreOrigin.Transaction.AddRange(
            BuildTransaction(user.Id, level1Sub.Id, new DateTime(2025, 6, 10), -120.40m),
            BuildTransaction(user.Id, level1Sub.Id, new DateTime(2025, 6, 20), -79.60m),
            BuildTransaction(user.Id, level3Sub.Id, new DateTime(2025, 6, 15), -35.50m),
            BuildTransaction(user.Id, level3Sub.Id, new DateTime(2025, 5, 18), -15.00m)
        );
        await coreOrigin.SaveChangesAsync();
        await SyncAnalyticsGoalsAndTransactionsAsync(coreOrigin);

        var spyTransactionModel = Substitute.ForPartsOf<AnalyticsTransactionModel>(coreReplica);
        var service = new AnalyticsPaymentService(
            new AnalyticsUserModel(authReplica),
            spyTransactionModel,
            () => FixedUtcNow
        );
        var request = CreateDeterministicRequest()
            .WithEmail(user.Email!)
            .WithPeriodRange("2025-05", "2025-06");

        var result = await service.GetPaymentSummaryGoalsAsync(request);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var paginated = ok.Value.Should().BeOfType<ResponseApiSucess>().Subject
            .Data.Should().BeOfType<ResponsePaginationBase<GetPaymentSummaryGoalsResponse>>().Subject;

        paginated.Records.Should().Be(1);
        var detail = paginated.Items.Single().Details.Single();
        detail.GoalName.Should().Be("Alimentacao");
        detail.IsPercent.Should().BeTrue();
        detail.GoalAmount.Should().Be(30);
        detail.Periods.Keys.Should().Equal("2025-06", "2025-05");

        var juneCats = detail.Periods["2025-06"].Should().BeOfType<List<PaymentSummaryGoalsCategoryItemResponse>>().Subject;
        juneCats.Should().HaveCount(2);
        juneCats[0].CategoryName.Should().Be("Cafeteria");
        juneCats[0].TransactionAmountSum.Should().Be(-35.50m);
        juneCats[1].CategoryName.Should().Be("Supermercado");
        juneCats[1].TransactionAmountSum.Should().Be(-200.00m);

        var mayCats = detail.Periods["2025-05"].Should().BeOfType<List<PaymentSummaryGoalsCategoryItemResponse>>().Subject;
        mayCats.Should().ContainSingle();
        mayCats[0].CategoryName.Should().Be("Cafeteria");
        mayCats[0].TransactionAmountSum.Should().Be(-15.00m);

        // Query 2 MUST execute exactly once on demand
        await spyTransactionModel.Received(1).GetUserCategoryGoalHierarchyAsync(user.Id);

        LogTestResult(nameof(GetPaymentSummaryGoalsAsync_SubcategoriesWithoutRootTransactions_ResolvesActiveGoalInMemory), result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryGoalsAsync Protects Against ParentCategory Cycles Without Infinite Loop")]
    public async Task GetPaymentSummaryGoalsAsync_ParentCategoryCycle_DoesNotInfiniteLoopAndDiscardsCyclicRows()
    {
        var (coreOrigin, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        user.Id = 401;
        user.StatusId = (int)EnumUserStatus.ACTIVE;
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var validGoal = BuildGoal(1, user.Id, "Transporte", 15, isPercent: true);
        var validRoot = BuildCategory(10, user.Id, "Combustivel", goalId: validGoal.Id);

        // Self cycle: 20 -> 20
        var selfCycle = BuildCategory(20, user.Id, "AutoCiclo", goalId: null, parentCategory: 20);
        // Two-node cycle: 21 -> 22 -> 21
        var cycleA = BuildCategory(21, user.Id, "CicloA", goalId: null, parentCategory: 22);
        var cycleB = BuildCategory(22, user.Id, "CicloB", goalId: null, parentCategory: 21);

        coreOrigin.Goal.Add(validGoal);
        coreOrigin.Category.AddRange(validRoot, selfCycle, cycleA, cycleB);
        coreOrigin.Transaction.AddRange(
            BuildTransaction(user.Id, validRoot.Id, new DateTime(2025, 6, 5), -300m),
            BuildTransaction(user.Id, selfCycle.Id, new DateTime(2025, 6, 6), -100m),
            BuildTransaction(user.Id, cycleA.Id, new DateTime(2025, 6, 7), -200m)
        );
        await coreOrigin.SaveChangesAsync();
        await SyncAnalyticsGoalsAndTransactionsAsync(coreOrigin);

        var service = CreateAnalyticsPaymentService(authReplica, coreReplica, () => FixedUtcNow);
        var request = CreateDeterministicRequest()
            .WithEmail(user.Email!)
            .WithPeriodRange("2025-05", "2025-06");

        var result = await service.GetPaymentSummaryGoalsAsync(request);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var paginated = ok.Value.Should().BeOfType<ResponseApiSucess>().Subject
            .Data.Should().BeOfType<ResponsePaginationBase<GetPaymentSummaryGoalsResponse>>().Subject;

        paginated.Records.Should().Be(1);
        var detail = paginated.Items.Single().Details.Single();
        detail.GoalName.Should().Be("Transporte");
        var juneCats = detail.Periods["2025-06"].Should().BeOfType<List<PaymentSummaryGoalsCategoryItemResponse>>().Subject;
        juneCats.Should().ContainSingle().Which.CategoryName.Should().Be("Combustivel");

        LogTestResult(nameof(GetPaymentSummaryGoalsAsync_ParentCategoryCycle_DoesNotInfiniteLoopAndDiscardsCyclicRows), result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryGoalsAsync Excludes Inactive Goals For Both Root Categories And Subcategories")]
    public async Task GetPaymentSummaryGoalsAsync_InactiveGoals_ExcludedForRootAndSubcategories()
    {
        var (coreOrigin, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        user.Id = 501;
        user.StatusId = (int)EnumUserStatus.ACTIVE;
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var inactiveGoal = BuildGoal(1, user.Id, "Meta Inativa", 40, isPercent: true, active: false);
        var rootOnInactive = BuildCategory(10, user.Id, "Raiz Inativa", goalId: inactiveGoal.Id, parentCategory: null);
        var subOnInactive = BuildCategory(11, user.Id, "Sub Inativa", goalId: null, parentCategory: rootOnInactive.Id);

        coreOrigin.Goal.Add(inactiveGoal);
        coreOrigin.Category.AddRange(rootOnInactive, subOnInactive);
        coreOrigin.Transaction.AddRange(
            BuildTransaction(user.Id, rootOnInactive.Id, new DateTime(2025, 6, 10), -500m),
            BuildTransaction(user.Id, subOnInactive.Id, new DateTime(2025, 6, 12), -150m)
        );
        await coreOrigin.SaveChangesAsync();
        await SyncAnalyticsGoalsAndTransactionsAsync(coreOrigin);

        var service = CreateAnalyticsPaymentService(authReplica, coreReplica, () => FixedUtcNow);
        var request = CreateDeterministicRequest()
            .WithEmail(user.Email!)
            .WithPeriodRange("2025-05", "2025-06");

        var result = await service.GetPaymentSummaryGoalsAsync(request);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var paginated = ok.Value.Should().BeOfType<ResponseApiSucess>().Subject
            .Data.Should().BeOfType<ResponsePaginationBase<GetPaymentSummaryGoalsResponse>>().Subject;

        paginated.Records.Should().Be(0);
        paginated.Items.Should().BeEmpty();

        LogTestResult(nameof(GetPaymentSummaryGoalsAsync_InactiveGoals_ExcludedForRootAndSubcategories), result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryGoalsAsync Serializes Multiple Categories Per Month And Dynamic YYYY-MM Keys At Goal Detail Level")]
    public async Task GetPaymentSummaryGoalsAsync_MultipleCategoriesUnderSameGoalAndMonth_SerializesExactDynamicJsonSchema()
    {
        var (coreOrigin, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        user.Id = 601;
        user.StatusId = (int)EnumUserStatus.ACTIVE;
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var goal = BuildGoal(1, user.Id, "Lazer", 30, isPercent: true);
        var rootCat = BuildCategory(10, user.Id, "Viagens", goalId: goal.Id);
        var subCat = BuildCategory(11, user.Id, "Cinema", goalId: null, parentCategory: rootCat.Id);

        coreOrigin.Goal.Add(goal);
        coreOrigin.Category.AddRange(rootCat, subCat);
        coreOrigin.Transaction.AddRange(
            BuildTransaction(user.Id, rootCat.Id, new DateTime(2025, 6, 10), -400m),
            BuildTransaction(user.Id, subCat.Id, new DateTime(2025, 6, 12), -60m),
            BuildTransaction(user.Id, subCat.Id, new DateTime(2025, 5, 22), -45m)
        );
        await coreOrigin.SaveChangesAsync();
        await SyncAnalyticsGoalsAndTransactionsAsync(coreOrigin);

        var service = CreateAnalyticsPaymentService(authReplica, coreReplica, () => FixedUtcNow);
        var request = CreateDeterministicRequest()
            .WithEmail(user.Email!)
            .WithPeriodRange("2025-05", "2025-06");

        var result = await service.GetPaymentSummaryGoalsAsync(request);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var envelope = ok.Value.Should().BeOfType<ResponseApiSucess>().Subject;

        // Validate real wire JSON serialization produced by System.Text.Json with [JsonExtensionData]
        var json = JsonSerializer.Serialize(envelope);
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        root.GetProperty("success").GetBoolean().Should().BeTrue();
        root.GetProperty("code").EnumerateArray().Select(c => c.GetInt32())
            .Should().Equal((int)EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_200_SUCCESS);

        var dataNode = root.GetProperty("data");
        dataNode.GetProperty("page").GetInt32().Should().Be(1);
        dataNode.GetProperty("page_size").GetInt32().Should().Be(10);
        dataNode.GetProperty("records").GetInt32().Should().Be(1);

        var itemNode = dataNode.GetProperty("items")[0];
        itemNode.GetProperty("from_period").GetString().Should().Be("2025-05");
        itemNode.GetProperty("to_period").GetString().Should().Be("2025-06");

        var detailNode = itemNode.GetProperty("details")[0];
        detailNode.EnumerateObject().Select(p => p.Name)
            .Should().Equal("goal_name", "is_percent", "goal_amount", "2025-06", "2025-05");
        detailNode.GetProperty("goal_name").GetString().Should().Be("Lazer");
        detailNode.GetProperty("is_percent").GetBoolean().Should().BeTrue();
        detailNode.GetProperty("goal_amount").GetInt32().Should().Be(30);

        var juneArray = detailNode.GetProperty("2025-06");
        juneArray.GetArrayLength().Should().Be(2);
        juneArray[0].GetProperty("category_name").GetString().Should().Be("Cinema");
        juneArray[0].GetProperty("transaction_amount_sum").GetDecimal().Should().Be(-60m);
        juneArray[1].GetProperty("category_name").GetString().Should().Be("Viagens");
        juneArray[1].GetProperty("transaction_amount_sum").GetDecimal().Should().Be(-400m);

        var mayArray = detailNode.GetProperty("2025-05");
        mayArray.GetArrayLength().Should().Be(1);
        mayArray[0].GetProperty("category_name").GetString().Should().Be("Cinema");
        mayArray[0].GetProperty("transaction_amount_sum").GetDecimal().Should().Be(-45m);

        LogTestResult(nameof(GetPaymentSummaryGoalsAsync_MultipleCategoriesUnderSameGoalAndMonth_SerializesExactDynamicJsonSchema), result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryGoalsAsync Applies Default Status Exclusion And Explicit Status/Situation Filters Correctly")]
    public async Task GetPaymentSummaryGoalsAsync_DefaultAndExplicitStatusAndSituationFilters_ReturnsExpectedSums()
    {
        var (coreOrigin, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        user.Id = 701;
        user.StatusId = (int)EnumUserStatus.ACTIVE;
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var goal = BuildGoal(1, user.Id, "Operacional", 2000, isPercent: false);
        var category = BuildCategory(10, user.Id, "Geral", goalId: goal.Id);

        coreOrigin.Goal.Add(goal);
        coreOrigin.Category.Add(category);
        coreOrigin.Transaction.AddRange(
            BuildTransaction(user.Id, category.Id, new DateTime(2025, 6, 1), -100m, EnumTransactionSituation.SAIDA, EnumTransactionStatus.EFETIVADO),
            BuildTransaction(user.Id, category.Id, new DateTime(2025, 6, 2), -50m, EnumTransactionSituation.SAIDA, EnumTransactionStatus.PENDENTE),
            BuildTransaction(user.Id, category.Id, new DateTime(2025, 6, 3), 300m, EnumTransactionSituation.ENTRADA, EnumTransactionStatus.AGENDADO),
            BuildTransaction(user.Id, category.Id, new DateTime(2025, 6, 4), -25m, EnumTransactionSituation.SAIDA, EnumTransactionStatus.ATRASADO),
            BuildTransaction(user.Id, category.Id, new DateTime(2025, 6, 5), -999m, EnumTransactionSituation.SAIDA, EnumTransactionStatus.CANCELADO),
            BuildTransaction(user.Id, category.Id, new DateTime(2025, 6, 6), -888m, EnumTransactionSituation.SAIDA, EnumTransactionStatus.ESTORNADO)
        );
        await coreOrigin.SaveChangesAsync();
        await SyncAnalyticsGoalsAndTransactionsAsync(coreOrigin);

        var service = CreateAnalyticsPaymentService(authReplica, coreReplica, () => FixedUtcNow);

        // 1) Default (null status, null situation): excludes CANCELADO & ESTORNADO => -100 - 50 + 300 - 25 = +125
        var defaultResult = await service.GetPaymentSummaryGoalsAsync(
            CreateDeterministicRequest().WithEmail(user.Email!).WithPeriodRange("2025-06", "2025-06"));
        var defaultSum = ExtractSingleCategorySum(defaultResult, "2025-06");
        defaultSum.Should().Be(125m);

        // 2) Explicit CANCELADO status => -999
        var cancelledResult = await service.GetPaymentSummaryGoalsAsync(
            CreateDeterministicRequest()
                .WithEmail(user.Email!)
                .WithTransactionStatusId(EnumTransactionStatus.CANCELADO)
                .WithPeriodRange("2025-06", "2025-06"));
        ExtractSingleCategorySum(cancelledResult, "2025-06").Should().Be(-999m);

        // 3) Explicit EFETIVADO + SAIDA => -100
        var efetivadoSaidaResult = await service.GetPaymentSummaryGoalsAsync(
            CreateDeterministicRequest()
                .WithEmail(user.Email!)
                .WithTransactionStatusId(EnumTransactionStatus.EFETIVADO)
                .WithTransactionSituationId(EnumTransactionSituation.SAIDA)
                .WithPeriodRange("2025-06", "2025-06"));
        ExtractSingleCategorySum(efetivadoSaidaResult, "2025-06").Should().Be(-100m);

        // 4) Explicit ENTRADA with default status exclusion => +300
        var entradaResult = await service.GetPaymentSummaryGoalsAsync(
            CreateDeterministicRequest()
                .WithEmail(user.Email!)
                .WithTransactionSituationId(EnumTransactionSituation.ENTRADA)
                .WithPeriodRange("2025-06", "2025-06"));
        ExtractSingleCategorySum(entradaResult, "2025-06").Should().Be(300m);

        LogTestResult(nameof(GetPaymentSummaryGoalsAsync_DefaultAndExplicitStatusAndSituationFilters_ReturnsExpectedSums), defaultResult, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryGoalsAsync Accepts Exact 12-Month And Exact 2-Year Lookback Boundaries")]
    public async Task GetPaymentSummaryGoalsAsync_Exact12MonthsAnd2YearLookbackBoundaries_ReturnsOk()
    {
        var (coreOrigin, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        user.Id = 801;
        user.StatusId = (int)EnumUserStatus.ACTIVE;
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var goal = BuildGoal(1, user.Id, "Reserva", 20, isPercent: true);
        var category = BuildCategory(10, user.Id, "Poupanca", goalId: goal.Id);
        coreOrigin.Goal.Add(goal);
        coreOrigin.Category.Add(category);
        coreOrigin.Transaction.AddRange(
            BuildTransaction(user.Id, category.Id, new DateTime(2024, 6, 1, 0, 0, 0), 100m, EnumTransactionSituation.ENTRADA),
            BuildTransaction(user.Id, category.Id, new DateTime(2025, 5, 31, 23, 59, 59), 200m, EnumTransactionSituation.ENTRADA),
            BuildTransaction(user.Id, category.Id, new DateTime(2025, 12, 15, 10, 0, 0), 300m, EnumTransactionSituation.ENTRADA)
        );
        await coreOrigin.SaveChangesAsync();
        await SyncAnalyticsGoalsAndTransactionsAsync(coreOrigin);

        var service = CreateAnalyticsPaymentService(authReplica, coreReplica, () => FixedUtcNow);

        // Exact 2-year lookback (2024-06 relative to 2026-06) + exact 12 grouped months (2024-06..2025-05)
        var lookback12Req = CreateDeterministicRequest()
            .WithEmail(user.Email!)
            .WithPeriodRange("2024-06", "2025-05");
        var lookback12Result = await service.GetPaymentSummaryGoalsAsync(lookback12Req);
        var lookback12Data = lookback12Result.Should().BeOfType<OkObjectResult>().Subject
            .Value.Should().BeOfType<ResponseApiSucess>().Subject
            .Data.Should().BeOfType<ResponsePaginationBase<GetPaymentSummaryGoalsResponse>>().Subject;
        lookback12Data.Records.Should().Be(1);
        lookback12Data.Items.Single().FromPeriod.Should().Be("2024-06");
        lookback12Data.Items.Single().ToPeriod.Should().Be("2025-05");
        lookback12Data.Items.Single().Details.Single().Periods.Keys.Should().Equal("2025-05", "2024-06");

        // Calendar-year 12 grouped months (2025-01..2025-12)
        var fullYearReq = CreateDeterministicRequest()
            .WithEmail(user.Email!)
            .WithPeriodRange("2025-01", "2025-12");
        var fullYearResult = await service.GetPaymentSummaryGoalsAsync(fullYearReq);
        var fullYearData = fullYearResult.Should().BeOfType<OkObjectResult>().Subject
            .Value.Should().BeOfType<ResponseApiSucess>().Subject
            .Data.Should().BeOfType<ResponsePaginationBase<GetPaymentSummaryGoalsResponse>>().Subject;
        fullYearData.Records.Should().Be(1);
        fullYearData.Items.Single().Details.Single().Periods.Keys.Should().Equal("2025-12", "2025-05");

        LogTestResult(nameof(GetPaymentSummaryGoalsAsync_Exact12MonthsAnd2YearLookbackBoundaries_ReturnsOk), lookback12Result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryGoalsAsync Paginates By Active Goals Deterministically With Descending Months And Handles Beyond-Last Page")]
    public async Task GetPaymentSummaryGoalsAsync_PaginationByGoals_ReturnsDeterministicPagesAndHandlesOutOfRangePage()
    {
        var (coreOrigin, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        user.Id = 901;
        user.StatusId = (int)EnumUserStatus.ACTIVE;
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var goalZ = BuildGoal(1, user.Id, "Zebra", 10, isPercent: true);
        var goalA = BuildGoal(2, user.Id, "alimentacao", 30, isPercent: true);
        var goalM = BuildGoal(3, user.Id, "Moradia", 40, isPercent: true);

        var catZ = BuildCategory(10, user.Id, "Extras", goalId: goalZ.Id);
        var catA = BuildCategory(11, user.Id, "Mercado", goalId: goalA.Id);
        var catM = BuildCategory(12, user.Id, "Aluguel", goalId: goalM.Id);

        coreOrigin.Goal.AddRange(goalZ, goalA, goalM);
        coreOrigin.Category.AddRange(catZ, catA, catM);
        coreOrigin.Transaction.AddRange(
            BuildTransaction(user.Id, catZ.Id, new DateTime(2025, 6, 10), -50m),
            BuildTransaction(user.Id, catA.Id, new DateTime(2025, 5, 10), -100m),
            BuildTransaction(user.Id, catA.Id, new DateTime(2025, 6, 10), -200m),
            BuildTransaction(user.Id, catM.Id, new DateTime(2025, 6, 15), -1500m)
        );
        await coreOrigin.SaveChangesAsync();
        await SyncAnalyticsGoalsAndTransactionsAsync(coreOrigin);

        var service = CreateAnalyticsPaymentService(authReplica, coreReplica, () => FixedUtcNow);

        // Page 1 (page_size=2): ["alimentacao", "Moradia"], records=3
        var page1Result = await service.GetPaymentSummaryGoalsAsync(
            CreateDeterministicRequest().WithEmail(user.Email!).WithPage(1).WithPageSize(2).WithPeriodRange("2025-05", "2025-06"));
        var page1Data = page1Result.Should().BeOfType<OkObjectResult>().Subject
            .Value.Should().BeOfType<ResponseApiSucess>().Subject
            .Data.Should().BeOfType<ResponsePaginationBase<GetPaymentSummaryGoalsResponse>>().Subject;
        page1Data.Page.Should().Be(1);
        page1Data.PageSize.Should().Be(2);
        page1Data.Records.Should().Be(3);
        page1Data.Items.Single().Details.Select(d => d.GoalName).Should().Equal("alimentacao", "Moradia");
        page1Data.Items.Single().Details[0].Periods.Keys.Should().Equal("2025-06", "2025-05");

        // Page 2 (page_size=2): ["Zebra"], records=3
        var page2Result = await service.GetPaymentSummaryGoalsAsync(
            CreateDeterministicRequest().WithEmail(user.Email!).WithPage(2).WithPageSize(2).WithPeriodRange("2025-05", "2025-06"));
        var page2Data = page2Result.Should().BeOfType<OkObjectResult>().Subject
            .Value.Should().BeOfType<ResponseApiSucess>().Subject
            .Data.Should().BeOfType<ResponsePaginationBase<GetPaymentSummaryGoalsResponse>>().Subject;
        page2Data.Page.Should().Be(2);
        page2Data.PageSize.Should().Be(2);
        page2Data.Records.Should().Be(3);
        page2Data.Items.Single().Details.Select(d => d.GoalName).Should().Equal("Zebra");

        // Page 3 (beyond last page): records=3, items=[]
        var page3Result = await service.GetPaymentSummaryGoalsAsync(
            CreateDeterministicRequest().WithEmail(user.Email!).WithPage(3).WithPageSize(2).WithPeriodRange("2025-05", "2025-06"));
        var page3Data = page3Result.Should().BeOfType<OkObjectResult>().Subject
            .Value.Should().BeOfType<ResponseApiSucess>().Subject
            .Data.Should().BeOfType<ResponsePaginationBase<GetPaymentSummaryGoalsResponse>>().Subject;
        page3Data.Page.Should().Be(3);
        page3Data.PageSize.Should().Be(2);
        page3Data.Records.Should().Be(3);
        page3Data.Items.Should().BeEmpty();

        LogTestResult(nameof(GetPaymentSummaryGoalsAsync_PaginationByGoals_ReturnsDeterministicPagesAndHandlesOutOfRangePage), page1Result, passed: true);
    }

    private static decimal ExtractSingleCategorySum(IActionResult result, string periodKey)
    {
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var paginated = ok.Value.Should().BeOfType<ResponseApiSucess>().Subject
            .Data.Should().BeOfType<ResponsePaginationBase<GetPaymentSummaryGoalsResponse>>().Subject;
        var items = paginated.Items.Single().Details.Single().Periods[periodKey]
            .Should().BeOfType<List<PaymentSummaryGoalsCategoryItemResponse>>().Subject;
        return items.Single().TransactionAmountSum;
    }

    #endregion
}
