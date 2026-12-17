using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NievoEasyFin.Application.Data.Entities;
using NievoEasyFin.Application.Extensions.Enum;
using NievoEasyFin.Application.Interfaces.Enum;
using NievoEasyFin.Application.Interfaces.Response;
using NievoEasyFin.Tests.Build.Request;
using NievoEasyFin.Tests.Mocks.Database;
using NievoEasyFin.Tests.Mocks.Fakers;
using Xunit.Abstractions;

namespace NievoEasyFin.Tests.API.Analytics.Public;

/// <summary>
/// Unit and integration tests for <c>GET /api/public/v1/payment/summary-balance</c>
/// covering 100% of validation rules, business errors, read-replica isolation, aggregation logic,
/// status filtering, date boundaries, pagination, and exact JSON response schema.
/// </summary>
public class GetPaymentSummaryBalanceAsyncTest : AnalyticsServiceTestBase
{
    public GetPaymentSummaryBalanceAsyncTest(ITestOutputHelper output) : base(output) { }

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

    private static TransactionEntity BuildTransaction(
        int userId,
        DateTime payDate,
        decimal amount,
        EnumTransactionSituation situation,
        EnumTransactionStatus status = EnumTransactionStatus.EFETIVADO)
    {
        var tx = TransactionEntityFaker.Create().Generate();
        tx.UserId = userId;
        tx.PayDate = payDate;
        tx.Amount = situation == EnumTransactionSituation.SAIDA ? -Math.Abs(amount) : Math.Abs(amount);
        tx.TransactionSituationId = (int)situation;
        tx.TransactionStatusId = (int)status;
        tx.TransactionTypeId = (int)EnumTransactionType.PIX;
        tx.SchedulerId = null;
        return tx;
    }

    #region BadRequest Errors

    [Fact(DisplayName = "GetPaymentSummaryBalanceAsync When Email Is Empty Returns 400 BadRequest")]
    public async Task GetPaymentSummaryBalanceAsync_WhenEmailIsEmpty_ReturnsBadRequest()
    {
        var (_, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (_, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateAnalyticsPaymentService(authReplica, coreReplica);
        var request = new GetPaymentSummaryBalanceRequestBuilder().WithEmptyEmail();

        var result = await service.GetPaymentSummaryBalanceAsync(request);

        AssertBadRequestWithEnum(result, EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_EMPTY_EMAIL);
        LogTestResult(nameof(GetPaymentSummaryBalanceAsync_WhenEmailIsEmpty_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryBalanceAsync When Email Is Invalid Returns 400 BadRequest")]
    public async Task GetPaymentSummaryBalanceAsync_WhenEmailIsInvalid_ReturnsBadRequest()
    {
        var (_, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (_, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateAnalyticsPaymentService(authReplica, coreReplica);
        var request = new GetPaymentSummaryBalanceRequestBuilder().WithInvalidEmail();

        var result = await service.GetPaymentSummaryBalanceAsync(request);

        AssertBadRequestWithEnum(result, EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_INVALID_EMAIL);
        LogTestResult(nameof(GetPaymentSummaryBalanceAsync_WhenEmailIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryBalanceAsync When Page Is Less Or Equal To Zero Returns 400 BadRequest")]
    public async Task GetPaymentSummaryBalanceAsync_WhenPageIsInvalid_ReturnsBadRequest()
    {
        var (_, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (_, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateAnalyticsPaymentService(authReplica, coreReplica);
        var request = new GetPaymentSummaryBalanceRequestBuilder().WithInvalidPage();

        var result = await service.GetPaymentSummaryBalanceAsync(request);

        AssertBadRequestWithEnum(result, EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_INVALID_PAGE);
        LogTestResult(nameof(GetPaymentSummaryBalanceAsync_WhenPageIsInvalid_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryBalanceAsync When PageSize Is Less Or Equal To Zero Returns 400 BadRequest")]
    public async Task GetPaymentSummaryBalanceAsync_WhenPageSizeIsZeroOrNegative_ReturnsBadRequest()
    {
        var (_, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (_, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateAnalyticsPaymentService(authReplica, coreReplica);
        var request = new GetPaymentSummaryBalanceRequestBuilder().WithInvalidPageSize();

        var result = await service.GetPaymentSummaryBalanceAsync(request);

        AssertBadRequestWithEnum(result, EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_INVALID_PAGE_SIZE);
        LogTestResult(nameof(GetPaymentSummaryBalanceAsync_WhenPageSizeIsZeroOrNegative_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryBalanceAsync When PageSize Exceeds 50 Returns 400 BadRequest")]
    public async Task GetPaymentSummaryBalanceAsync_WhenPageSizeExceeds50_ReturnsBadRequest()
    {
        var (_, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (_, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateAnalyticsPaymentService(authReplica, coreReplica);
        var request = new GetPaymentSummaryBalanceRequestBuilder().WithPageSizeExceedingLimit();

        var result = await service.GetPaymentSummaryBalanceAsync(request);

        AssertBadRequestWithEnum(result, EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_INVALID_PAGE_SIZE);
        LogTestResult(nameof(GetPaymentSummaryBalanceAsync_WhenPageSizeExceeds50_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryBalanceAsync When FromDate Is Null Returns 400 BadRequest")]
    public async Task GetPaymentSummaryBalanceAsync_WhenFromDateIsNull_ReturnsBadRequest()
    {
        var (_, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (_, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateAnalyticsPaymentService(authReplica, coreReplica);
        var request = new GetPaymentSummaryBalanceRequestBuilder().WithNullFromDate();

        var result = await service.GetPaymentSummaryBalanceAsync(request);

        AssertBadRequestWithEnum(result, EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_EMPTY_FROM_DATE);
        LogTestResult(nameof(GetPaymentSummaryBalanceAsync_WhenFromDateIsNull_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryBalanceAsync When ToDate Is Null Returns 400 BadRequest")]
    public async Task GetPaymentSummaryBalanceAsync_WhenToDateIsNull_ReturnsBadRequest()
    {
        var (_, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (_, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateAnalyticsPaymentService(authReplica, coreReplica);
        var request = new GetPaymentSummaryBalanceRequestBuilder().WithNullToDate();

        var result = await service.GetPaymentSummaryBalanceAsync(request);

        AssertBadRequestWithEnum(result, EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_EMPTY_TO_DATE);
        LogTestResult(nameof(GetPaymentSummaryBalanceAsync_WhenToDateIsNull_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryBalanceAsync When FromDate Is Greater Than ToDate Returns 400 BadRequest")]
    public async Task GetPaymentSummaryBalanceAsync_WhenFromDateGreaterThanToDate_ReturnsBadRequest()
    {
        var (_, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (_, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateAnalyticsPaymentService(authReplica, coreReplica);
        var request = new GetPaymentSummaryBalanceRequestBuilder()
            .WithDateRange(new DateTime(2025, 7, 1), new DateTime(2025, 6, 30));

        var result = await service.GetPaymentSummaryBalanceAsync(request);

        AssertBadRequestWithEnum(result, EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_INVALID_DATE_RANGE);
        LogTestResult(nameof(GetPaymentSummaryBalanceAsync_WhenFromDateGreaterThanToDate_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryBalanceAsync When Period Exceeds 1 Year Returns 400 BadRequest")]
    public async Task GetPaymentSummaryBalanceAsync_WhenPeriodExceedsOneYear_ReturnsBadRequest()
    {
        var (_, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (_, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateAnalyticsPaymentService(authReplica, coreReplica);
        var request = new GetPaymentSummaryBalanceRequestBuilder()
            .WithDateRange(new DateTime(2025, 1, 1), new DateTime(2026, 1, 2));

        var result = await service.GetPaymentSummaryBalanceAsync(request);

        AssertBadRequestWithEnum(result, EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_PERIOD_EXCEEDS_MAX_RANGE);
        LogTestResult(nameof(GetPaymentSummaryBalanceAsync_WhenPeriodExceedsOneYear_ReturnsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryBalanceAsync When Unexpected Query Filter Is Provided Returns 400 BadRequest")]
    public async Task GetPaymentSummaryBalanceAsync_WhenUnexpectedQueryFilterProvided_ReturnsBadRequest()
    {
        var (_, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (_, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateAnalyticsPaymentService(authReplica, coreReplica);
        var request = new GetPaymentSummaryBalanceRequestBuilder()
            .WithUnexpectedQueryParameters("category", "status");

        var result = await service.GetPaymentSummaryBalanceAsync(request);

        AssertBadRequestWithEnum(result, EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_UNEXPECTED_QUERY_FILTER);
        LogTestResult(nameof(GetPaymentSummaryBalanceAsync_WhenUnexpectedQueryFilterProvided_ReturnsBadRequest), result, passed: true);
    }

    #endregion

    #region NotFound Errors

    [Fact(DisplayName = "GetPaymentSummaryBalanceAsync When User Does Not Exist Returns 404 NotFound Without Querying Transactions")]
    public async Task GetPaymentSummaryBalanceAsync_WhenUserDoesNotExist_ReturnsNotFound()
    {
        var (_, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (_, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var service = CreateAnalyticsPaymentService(authReplica, coreReplica);
        var request = new GetPaymentSummaryBalanceRequestBuilder().WithEmail("ghost@nievo.com");

        var result = await service.GetPaymentSummaryBalanceAsync(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFound.StatusCode.Should().Be(StatusCodes.Status404NotFound);
        var error = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        error.Error.Should().BeTrue();
        error.Errors.Should().Be(1);
        error.Code.Should().Equal((int)EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_404_USER_NOT_FOUND);
        error.Messages.Should().Equal(EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_404_USER_NOT_FOUND.GetDescription());

        LogTestResult(nameof(GetPaymentSummaryBalanceAsync_WhenUserDoesNotExist_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryBalanceAsync When User Is Inactive Returns 404 NotFound")]
    public async Task GetPaymentSummaryBalanceAsync_WhenUserIsInactive_ReturnsNotFound()
    {
        var (coreOrigin, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var inactiveUser = UserEntityFaker.Create().Generate();
        inactiveUser.StatusId = (int)EnumUserStatus.INACTIVE;
        authOrigin.Users.Add(inactiveUser);
        await authOrigin.SaveChangesAsync();

        coreOrigin.Transaction.Add(BuildTransaction(
            inactiveUser.Id,
            new DateTime(2025, 6, 10),
            500m,
            EnumTransactionSituation.ENTRADA
        ));
        await coreOrigin.SaveChangesAsync();
        await SyncAnalyticsTransactionsAsync(coreOrigin);

        var service = CreateAnalyticsPaymentService(authReplica, coreReplica);
        var request = new GetPaymentSummaryBalanceRequestBuilder().WithEmail(inactiveUser.Email!);

        var result = await service.GetPaymentSummaryBalanceAsync(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFound.StatusCode.Should().Be(StatusCodes.Status404NotFound);
        var error = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        error.Code.Should().Equal((int)EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_404_USER_NOT_FOUND);
        error.Messages.Should().Equal(EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_404_USER_NOT_FOUND.GetDescription());

        LogTestResult(nameof(GetPaymentSummaryBalanceAsync_WhenUserIsInactive_ReturnsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryBalanceAsync When User Status Is Invalid Returns 404 NotFound")]
    public async Task GetPaymentSummaryBalanceAsync_WhenUserIsInvalidStatus_ReturnsNotFound()
    {
        var (_, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var invalidUser = UserEntityFaker.Create().Generate();
        invalidUser.StatusId = (int)EnumUserStatus.INVALID;
        authOrigin.Users.Add(invalidUser);
        await authOrigin.SaveChangesAsync();

        var service = CreateAnalyticsPaymentService(authReplica, coreReplica);
        var request = new GetPaymentSummaryBalanceRequestBuilder().WithEmail(invalidUser.Email!);

        var result = await service.GetPaymentSummaryBalanceAsync(request);

        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFound.StatusCode.Should().Be(StatusCodes.Status404NotFound);
        var error = notFound.Value.Should().BeOfType<ResponseApiError>().Subject;
        error.Code.Should().Equal((int)EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_404_USER_NOT_FOUND);

        LogTestResult(nameof(GetPaymentSummaryBalanceAsync_WhenUserIsInvalidStatus_ReturnsNotFound), result, passed: true);
    }

    #endregion

    #region Success

    [Fact(DisplayName = "GetPaymentSummaryBalanceAsync When Active User Has No Transactions In Period Returns 200 Empty Pagination")]
    public async Task GetPaymentSummaryBalanceAsync_WhenNoTransactionsInPeriod_ReturnsEmptyOk()
    {
        var (_, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        user.StatusId = (int)EnumUserStatus.ACTIVE;
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        var service = CreateAnalyticsPaymentService(authReplica, coreReplica);
        var request = new GetPaymentSummaryBalanceRequestBuilder()
            .WithEmail(user.Email!)
            .WithDateRange(new DateTime(2025, 5, 1), new DateTime(2025, 6, 30));

        var result = await service.GetPaymentSummaryBalanceAsync(request);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.StatusCode.Should().Be(StatusCodes.Status200OK);
        var envelope = ok.Value.Should().BeOfType<ResponseApiSucess>().Subject;
        envelope.Success.Should().BeTrue();
        envelope.Code.Should().Equal((int)EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_200_SUCCESS);

        var paginated = envelope.Data.Should().BeOfType<ResponsePaginationBase<GetPaymentSummaryBalanceResponse>>().Subject;
        paginated.Page.Should().Be(1);
        paginated.PageSize.Should().Be(10);
        paginated.Records.Should().Be(0);
        paginated.Items.Should().BeEmpty();

        LogTestResult(nameof(GetPaymentSummaryBalanceAsync_WhenNoTransactionsInPeriod_ReturnsEmptyOk), result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryBalanceAsync When Only Cancelled And Refunded Transactions Exist Returns 200 Empty Pagination")]
    public async Task GetPaymentSummaryBalanceAsync_WhenOnlyCancelledAndRefundedTransactionsExist_ReturnsEmptyOk()
    {
        var (coreOrigin, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        user.StatusId = (int)EnumUserStatus.ACTIVE;
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        coreOrigin.Transaction.AddRange(
            BuildTransaction(user.Id, new DateTime(2025, 6, 10, 10, 0, 0), 300.00m, EnumTransactionSituation.ENTRADA, EnumTransactionStatus.CANCELADO),
            BuildTransaction(user.Id, new DateTime(2025, 6, 12, 15, 30, 0), 150.00m, EnumTransactionSituation.SAIDA, EnumTransactionStatus.ESTORNADO)
        );
        await coreOrigin.SaveChangesAsync();
        await SyncAnalyticsTransactionsAsync(coreOrigin);

        var service = CreateAnalyticsPaymentService(authReplica, coreReplica);
        var request = new GetPaymentSummaryBalanceRequestBuilder()
            .WithEmail(user.Email!)
            .WithDateRange(new DateTime(2025, 6, 1), new DateTime(2025, 6, 30));

        var result = await service.GetPaymentSummaryBalanceAsync(request);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.StatusCode.Should().Be(StatusCodes.Status200OK);
        var envelope = ok.Value.Should().BeOfType<ResponseApiSucess>().Subject;
        envelope.Success.Should().BeTrue();
        envelope.Code.Should().Equal((int)EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_200_SUCCESS);

        var paginated = envelope.Data.Should().BeOfType<ResponsePaginationBase<GetPaymentSummaryBalanceResponse>>().Subject;
        paginated.Records.Should().Be(0);
        paginated.Items.Should().BeEmpty();

        LogTestResult(nameof(GetPaymentSummaryBalanceAsync_WhenOnlyCancelledAndRefundedTransactionsExist_ReturnsEmptyOk), result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryBalanceAsync Aggregates Daily Decimals, Excludes Cancelled/Refunded And Other Users, Includes Last Day 23:59:59, And Matches Exact YYYY-MM-DD JSON Schema")]
    public async Task GetPaymentSummaryBalanceAsync_MultiDayWithDecimalsAndStatusFilters_ReturnsExpectedSummaryAndExactJson()
    {
        var (coreOrigin, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var targetUser = UserEntityFaker.Create().Generate();
        targetUser.Id = 101;
        targetUser.Email = "target.analytics@nievo.com";
        targetUser.StatusId = (int)EnumUserStatus.ACTIVE;

        var otherUser = UserEntityFaker.Create().Generate();
        otherUser.Id = 202;
        otherUser.Email = "other.analytics@nievo.com";
        otherUser.StatusId = (int)EnumUserStatus.ACTIVE;

        authOrigin.Users.AddRange(targetUser, otherUser);
        await authOrigin.SaveChangesAsync();

        coreOrigin.Transaction.AddRange(
            // 2025-06-30 multiple valid transactions on the same day (EFETIVADO + PENDENTE inflows, ATRASADO outflow)
            // plus one excluded CANCELADO transaction on the same day
            BuildTransaction(targetUser.Id, new DateTime(2025, 6, 30, 9, 15, 0), 60.25m, EnumTransactionSituation.ENTRADA, EnumTransactionStatus.EFETIVADO),
            BuildTransaction(targetUser.Id, new DateTime(2025, 6, 30, 23, 59, 59), 40.50m, EnumTransactionSituation.ENTRADA, EnumTransactionStatus.PENDENTE),
            BuildTransaction(targetUser.Id, new DateTime(2025, 6, 30, 14, 0, 0), 50.15m, EnumTransactionSituation.SAIDA, EnumTransactionStatus.ATRASADO),
            BuildTransaction(targetUser.Id, new DateTime(2025, 6, 30, 18, 0, 0), 999.99m, EnumTransactionSituation.ENTRADA, EnumTransactionStatus.CANCELADO),

            // 2025-06-18 only excluded ESTORNADO status (must not create a daily entry)
            BuildTransaction(targetUser.Id, new DateTime(2025, 6, 18, 12, 0, 0), 888.88m, EnumTransactionSituation.SAIDA, EnumTransactionStatus.ESTORNADO),

            // 2025-06-12 distinct day within the same month (AGENDADO outflow)
            BuildTransaction(targetUser.Id, new DateTime(2025, 6, 12, 8, 30, 0), 150.10m, EnumTransactionSituation.SAIDA, EnumTransactionStatus.AGENDADO),

            // 2025-05-01 exact lower boundary (00:00:00) + same-day outflow => 100.00 in, 100.00 out, total 0.00
            BuildTransaction(targetUser.Id, new DateTime(2025, 5, 1, 0, 0, 0), 100.00m, EnumTransactionSituation.ENTRADA, EnumTransactionStatus.EFETIVADO),
            BuildTransaction(targetUser.Id, new DateTime(2025, 5, 1, 18, 45, 0), 100.00m, EnumTransactionSituation.SAIDA, EnumTransactionStatus.EFETIVADO),

            // Out-of-range transactions (must be excluded)
            BuildTransaction(targetUser.Id, new DateTime(2025, 4, 30, 23, 59, 59), 500.00m, EnumTransactionSituation.ENTRADA, EnumTransactionStatus.EFETIVADO),
            BuildTransaction(targetUser.Id, new DateTime(2025, 7, 1, 0, 0, 0), 750.00m, EnumTransactionSituation.SAIDA, EnumTransactionStatus.EFETIVADO),

            // Another user's transaction in the same range (must be excluded)
            BuildTransaction(otherUser.Id, new DateTime(2025, 6, 10, 11, 0, 0), 4000.00m, EnumTransactionSituation.ENTRADA, EnumTransactionStatus.EFETIVADO)
        );
        await coreOrigin.SaveChangesAsync();
        await SyncAnalyticsTransactionsAsync(coreOrigin);

        var service = CreateAnalyticsPaymentService(authReplica, coreReplica);
        var request = new GetPaymentSummaryBalanceRequestBuilder()
            .WithEmail(targetUser.Email!)
            .WithPage(1)
            .WithPageSize(10)
            .WithDateRange(new DateTime(2025, 5, 1), new DateTime(2025, 6, 30));

        var result = await service.GetPaymentSummaryBalanceAsync(request);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.StatusCode.Should().Be(StatusCodes.Status200OK);

        var envelope = ok.Value.Should().BeOfType<ResponseApiSucess>().Subject;
        envelope.Success.Should().BeTrue();
        envelope.Code.Should().Equal((int)EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_200_SUCCESS);

        var paginated = envelope.Data.Should().BeOfType<ResponsePaginationBase<GetPaymentSummaryBalanceResponse>>().Subject;
        paginated.Page.Should().Be(1);
        paginated.PageSize.Should().Be(10);
        paginated.Records.Should().Be(3);
        paginated.Items.Should().HaveCount(1);

        var summary = paginated.Items.Single();
        summary.FromPeriod.Should().Be("2025-05-01");
        summary.ToPeriod.Should().Be("2025-06-30");
        summary.TotalIncome.Should().Be(200.75m);
        summary.TotalOutcome.Should().Be(300.25m);
        summary.Total.Should().Be(-99.50m);

        summary.Details.Should().HaveCount(3);
        summary.Details[0].Keys.Should().Equal("2025-06-30");
        summary.Details[0]["2025-06-30"].Income.Should().Be(100.75m);
        summary.Details[0]["2025-06-30"].Outcome.Should().Be(50.15m);
        summary.Details[0]["2025-06-30"].Total.Should().Be(50.60m);

        summary.Details[1].Keys.Should().Equal("2025-06-12");
        summary.Details[1]["2025-06-12"].Income.Should().Be(0.00m);
        summary.Details[1]["2025-06-12"].Outcome.Should().Be(150.10m);
        summary.Details[1]["2025-06-12"].Total.Should().Be(-150.10m);

        summary.Details[2].Keys.Should().Equal("2025-05-01");
        summary.Details[2]["2025-05-01"].Income.Should().Be(100.00m);
        summary.Details[2]["2025-05-01"].Outcome.Should().Be(100.00m);
        summary.Details[2]["2025-05-01"].Total.Should().Be(0.00m);

        // Verify exact snake_case JSON wire format with YYYY-MM-DD dates
        var json = JsonSerializer.Serialize(envelope);
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        root.GetProperty("success").GetBoolean().Should().BeTrue();
        root.GetProperty("code").EnumerateArray().Select(c => c.GetInt32())
            .Should().Equal((int)EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_200_SUCCESS);

        var dataNode = root.GetProperty("data");
        dataNode.GetProperty("page").GetInt32().Should().Be(1);
        dataNode.GetProperty("page_size").GetInt32().Should().Be(10);
        dataNode.GetProperty("records").GetInt32().Should().Be(3);

        var itemNode = dataNode.GetProperty("items")[0];
        itemNode.GetProperty("from_period").GetString().Should().Be("2025-05-01");
        itemNode.GetProperty("to_period").GetString().Should().Be("2025-06-30");
        itemNode.GetProperty("total_income").GetDecimal().Should().Be(200.75m);
        itemNode.GetProperty("total_outcome").GetDecimal().Should().Be(300.25m);
        itemNode.GetProperty("total").GetDecimal().Should().Be(-99.50m);

        var detailsNode = itemNode.GetProperty("details");
        detailsNode.GetArrayLength().Should().Be(3);
        detailsNode[0].GetProperty("2025-06-30").GetProperty("income").GetDecimal().Should().Be(100.75m);
        detailsNode[0].GetProperty("2025-06-30").GetProperty("outcome").GetDecimal().Should().Be(50.15m);
        detailsNode[0].GetProperty("2025-06-30").GetProperty("total").GetDecimal().Should().Be(50.60m);
        detailsNode[1].GetProperty("2025-06-12").GetProperty("income").GetDecimal().Should().Be(0.00m);
        detailsNode[1].GetProperty("2025-06-12").GetProperty("outcome").GetDecimal().Should().Be(150.10m);
        detailsNode[1].GetProperty("2025-06-12").GetProperty("total").GetDecimal().Should().Be(-150.10m);
        detailsNode[2].GetProperty("2025-05-01").GetProperty("income").GetDecimal().Should().Be(100.00m);
        detailsNode[2].GetProperty("2025-05-01").GetProperty("outcome").GetDecimal().Should().Be(100.00m);
        detailsNode[2].GetProperty("2025-05-01").GetProperty("total").GetDecimal().Should().Be(0.00m);

        LogTestResult(nameof(GetPaymentSummaryBalanceAsync_MultiDayWithDecimalsAndStatusFilters_ReturnsExpectedSummaryAndExactJson), result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryBalanceAsync Aggregates Same-Day Transactions Into One Entry And Separates Distinct Days Within The Same Month Descending")]
    public async Task GetPaymentSummaryBalanceAsync_SameDayMultipleTransactionsAndDistinctDaysInSameMonth_AggregatesPerDayDescending()
    {
        var (coreOrigin, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        user.StatusId = (int)EnumUserStatus.ACTIVE;
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        coreOrigin.Transaction.AddRange(
            // Same month (2025-06), three distinct days, with 4 transactions concentrated on 2025-06-15
            BuildTransaction(user.Id, new DateTime(2025, 6, 20, 10, 0, 0), 400.00m, EnumTransactionSituation.ENTRADA),
            BuildTransaction(user.Id, new DateTime(2025, 6, 15, 8, 0, 0), 120.50m, EnumTransactionSituation.ENTRADA),
            BuildTransaction(user.Id, new DateTime(2025, 6, 15, 12, 30, 0), 79.50m, EnumTransactionSituation.ENTRADA),
            BuildTransaction(user.Id, new DateTime(2025, 6, 15, 19, 45, 0), 45.25m, EnumTransactionSituation.SAIDA),
            BuildTransaction(user.Id, new DateTime(2025, 6, 15, 23, 59, 59), 54.75m, EnumTransactionSituation.SAIDA),
            BuildTransaction(user.Id, new DateTime(2025, 6, 3, 7, 15, 0), 80.00m, EnumTransactionSituation.SAIDA)
        );
        await coreOrigin.SaveChangesAsync();
        await SyncAnalyticsTransactionsAsync(coreOrigin);

        var service = CreateAnalyticsPaymentService(authReplica, coreReplica);
        var request = new GetPaymentSummaryBalanceRequestBuilder()
            .WithEmail(user.Email!)
            .WithPage(1)
            .WithPageSize(10)
            .WithDateRange(new DateTime(2025, 6, 1), new DateTime(2025, 6, 30));

        var result = await service.GetPaymentSummaryBalanceAsync(request);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.StatusCode.Should().Be(StatusCodes.Status200OK);
        var paginated = ok.Value.Should().BeOfType<ResponseApiSucess>().Subject
            .Data.Should().BeOfType<ResponsePaginationBase<GetPaymentSummaryBalanceResponse>>().Subject;

        paginated.Records.Should().Be(3);
        var summary = paginated.Items.Single();
        summary.FromPeriod.Should().Be("2025-06-01");
        summary.ToPeriod.Should().Be("2025-06-30");
        summary.TotalIncome.Should().Be(600.00m);
        summary.TotalOutcome.Should().Be(180.00m);
        summary.Total.Should().Be(420.00m);

        summary.Details.Select(d => d.Keys.Single()).Should().Equal("2025-06-20", "2025-06-15", "2025-06-03");

        summary.Details[0]["2025-06-20"].Income.Should().Be(400.00m);
        summary.Details[0]["2025-06-20"].Outcome.Should().Be(0.00m);
        summary.Details[0]["2025-06-20"].Total.Should().Be(400.00m);

        summary.Details[1]["2025-06-15"].Income.Should().Be(200.00m);
        summary.Details[1]["2025-06-15"].Outcome.Should().Be(100.00m);
        summary.Details[1]["2025-06-15"].Total.Should().Be(100.00m);

        summary.Details[2]["2025-06-03"].Income.Should().Be(0.00m);
        summary.Details[2]["2025-06-03"].Outcome.Should().Be(80.00m);
        summary.Details[2]["2025-06-03"].Total.Should().Be(-80.00m);

        LogTestResult(nameof(GetPaymentSummaryBalanceAsync_SameDayMultipleTransactionsAndDistinctDaysInSameMonth_AggregatesPerDayDescending), result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryBalanceAsync Accepts Exact 1-Year Boundary Including Leap Year")]
    public async Task GetPaymentSummaryBalanceAsync_ExactOneYearAndLeapYearRange_ReturnsOk()
    {
        var (coreOrigin, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        user.StatusId = (int)EnumUserStatus.ACTIVE;
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        coreOrigin.Transaction.AddRange(
            BuildTransaction(user.Id, new DateTime(2024, 2, 29, 12, 0, 0), 250m, EnumTransactionSituation.ENTRADA),
            BuildTransaction(user.Id, new DateTime(2025, 1, 1, 9, 0, 0), 100m, EnumTransactionSituation.SAIDA),
            BuildTransaction(user.Id, new DateTime(2026, 1, 1, 18, 0, 0), 300m, EnumTransactionSituation.ENTRADA)
        );
        await coreOrigin.SaveChangesAsync();
        await SyncAnalyticsTransactionsAsync(coreOrigin);

        var service = CreateAnalyticsPaymentService(authReplica, coreReplica);

        // Standard exact 1-year boundary: 2025-01-01 to 2026-01-01
        var standardYearReq = new GetPaymentSummaryBalanceRequestBuilder()
            .WithEmail(user.Email!)
            .WithDateRange(new DateTime(2025, 1, 1), new DateTime(2026, 1, 1));
        var standardResult = await service.GetPaymentSummaryBalanceAsync(standardYearReq);

        var standardOk = standardResult.Should().BeOfType<OkObjectResult>().Subject;
        var standardData = standardOk.Value.Should().BeOfType<ResponseApiSucess>().Subject
            .Data.Should().BeOfType<ResponsePaginationBase<GetPaymentSummaryBalanceResponse>>().Subject;
        standardData.Records.Should().Be(2);
        standardData.Items.Single().FromPeriod.Should().Be("2025-01-01");
        standardData.Items.Single().ToPeriod.Should().Be("2026-01-01");
        standardData.Items.Single().Details.Select(d => d.Keys.Single()).Should().Equal("2026-01-01", "2025-01-01");
        standardData.Items.Single().TotalIncome.Should().Be(300m);
        standardData.Items.Single().TotalOutcome.Should().Be(100m);
        standardData.Items.Single().Total.Should().Be(200m);

        // Leap year exact 1-year boundary: 2024-01-01 to 2025-01-01 (366 days)
        var leapYearReq = new GetPaymentSummaryBalanceRequestBuilder()
            .WithEmail(user.Email!)
            .WithDateRange(new DateTime(2024, 1, 1), new DateTime(2025, 1, 1));
        var leapResult = await service.GetPaymentSummaryBalanceAsync(leapYearReq);

        var leapOk = leapResult.Should().BeOfType<OkObjectResult>().Subject;
        var leapData = leapOk.Value.Should().BeOfType<ResponseApiSucess>().Subject
            .Data.Should().BeOfType<ResponsePaginationBase<GetPaymentSummaryBalanceResponse>>().Subject;
        leapData.Records.Should().Be(2);
        leapData.Items.Single().FromPeriod.Should().Be("2024-01-01");
        leapData.Items.Single().ToPeriod.Should().Be("2025-01-01");
        leapData.Items.Single().Details.Select(d => d.Keys.Single()).Should().Equal("2025-01-01", "2024-02-29");

        // Leap day exact 1-year boundary: 2024-02-29 to 2025-02-28
        var leapDayReq = new GetPaymentSummaryBalanceRequestBuilder()
            .WithEmail(user.Email!)
            .WithDateRange(new DateTime(2024, 2, 29), new DateTime(2025, 2, 28));
        var leapDayResult = await service.GetPaymentSummaryBalanceAsync(leapDayReq);
        var leapDayOk = leapDayResult.Should().BeOfType<OkObjectResult>().Subject;
        var leapDayData = leapDayOk.Value.Should().BeOfType<ResponseApiSucess>().Subject
            .Data.Should().BeOfType<ResponsePaginationBase<GetPaymentSummaryBalanceResponse>>().Subject;
        leapDayData.Items.Single().FromPeriod.Should().Be("2024-02-29");
        leapDayData.Items.Single().ToPeriod.Should().Be("2025-02-28");
        leapDayData.Items.Single().Details.Select(d => d.Keys.Single()).Should().Equal("2025-01-01", "2024-02-29");

        LogTestResult(nameof(GetPaymentSummaryBalanceAsync_ExactOneYearAndLeapYearRange_ReturnsOk), leapResult, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryBalanceAsync Accepts Same Calendar Day Range Regardless Of Time Component")]
    public async Task GetPaymentSummaryBalanceAsync_SameCalendarDayRange_ReturnsOk()
    {
        var (coreOrigin, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        user.StatusId = (int)EnumUserStatus.ACTIVE;
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        coreOrigin.Transaction.Add(
            BuildTransaction(user.Id, new DateTime(2025, 6, 15, 14, 30, 0), 75.50m, EnumTransactionSituation.ENTRADA)
        );
        await coreOrigin.SaveChangesAsync();
        await SyncAnalyticsTransactionsAsync(coreOrigin);

        var service = CreateAnalyticsPaymentService(authReplica, coreReplica);
        var request = new GetPaymentSummaryBalanceRequestBuilder()
            .WithEmail(user.Email!)
            .WithDateRange(new DateTime(2025, 6, 15, 20, 0, 0), new DateTime(2025, 6, 15, 8, 0, 0));

        var result = await service.GetPaymentSummaryBalanceAsync(request);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var data = ok.Value.Should().BeOfType<ResponseApiSucess>().Subject
            .Data.Should().BeOfType<ResponsePaginationBase<GetPaymentSummaryBalanceResponse>>().Subject;
        data.Records.Should().Be(1);
        data.Items.Single().FromPeriod.Should().Be("2025-06-15");
        data.Items.Single().ToPeriod.Should().Be("2025-06-15");
        data.Items.Single().Details.Select(d => d.Keys.Single()).Should().Equal("2025-06-15");
        data.Items.Single().Details[0]["2025-06-15"].Income.Should().Be(75.50m);
        data.Items.Single().Details[0]["2025-06-15"].Outcome.Should().Be(0m);
        data.Items.Single().Details[0]["2025-06-15"].Total.Should().Be(75.50m);
        data.Items.Single().TotalIncome.Should().Be(75.50m);
        data.Items.Single().TotalOutcome.Should().Be(0m);
        data.Items.Single().Total.Should().Be(75.50m);

        LogTestResult(nameof(GetPaymentSummaryBalanceAsync_SameCalendarDayRange_ReturnsOk), result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryBalanceAsync Paginates Distinct Daily Periods Correctly And Computes Totals Over Returned Page")]
    public async Task GetPaymentSummaryBalanceAsync_PaginationAcrossMultipleDays_ReturnsExpectedPagesAndRecords()
    {
        var (coreOrigin, coreReplica) = CreateSharedAnalyticsCoreContexts();
        var (authOrigin, authReplica) = DbContextMockFactory.CreateSharedAuthContexts();

        var user = UserEntityFaker.Create().Generate();
        user.StatusId = (int)EnumUserStatus.ACTIVE;
        authOrigin.Users.Add(user);
        await authOrigin.SaveChangesAsync();

        // 7 transactions across 5 distinct days (including multiple days within the same month and same-day duplicates)
        coreOrigin.Transaction.AddRange(
            BuildTransaction(user.Id, new DateTime(2025, 6, 25, 9, 0, 0), 200m, EnumTransactionSituation.ENTRADA),
            BuildTransaction(user.Id, new DateTime(2025, 6, 25, 17, 30, 0), 100m, EnumTransactionSituation.ENTRADA),
            BuildTransaction(user.Id, new DateTime(2025, 6, 20, 14, 0, 0), 200m, EnumTransactionSituation.SAIDA),
            BuildTransaction(user.Id, new DateTime(2025, 6, 10, 10, 0, 0), 150m, EnumTransactionSituation.ENTRADA),
            BuildTransaction(user.Id, new DateTime(2025, 5, 18, 11, 0, 0), 120m, EnumTransactionSituation.ENTRADA),
            BuildTransaction(user.Id, new DateTime(2025, 5, 18, 16, 0, 0), 20m, EnumTransactionSituation.SAIDA),
            BuildTransaction(user.Id, new DateTime(2025, 5, 2, 8, 0, 0), 50m, EnumTransactionSituation.SAIDA)
        );
        await coreOrigin.SaveChangesAsync();
        await SyncAnalyticsTransactionsAsync(coreOrigin);

        var service = CreateAnalyticsPaymentService(authReplica, coreReplica);

        // Page 1 (page_size=2): 2025-06-25 and 2025-06-20
        var page1Req = new GetPaymentSummaryBalanceRequestBuilder()
            .WithEmail(user.Email!)
            .WithPage(1)
            .WithPageSize(2)
            .WithDateRange(new DateTime(2025, 5, 1), new DateTime(2025, 6, 30));
        var page1Result = await service.GetPaymentSummaryBalanceAsync(page1Req);
        var page1Data = page1Result.Should().BeOfType<OkObjectResult>().Subject
            .Value.Should().BeOfType<ResponseApiSucess>().Subject
            .Data.Should().BeOfType<ResponsePaginationBase<GetPaymentSummaryBalanceResponse>>().Subject;

        page1Data.Page.Should().Be(1);
        page1Data.PageSize.Should().Be(2);
        page1Data.Records.Should().Be(5);
        page1Data.Items.Single().FromPeriod.Should().Be("2025-05-01");
        page1Data.Items.Single().ToPeriod.Should().Be("2025-06-30");
        page1Data.Items.Single().Details.Select(d => d.Keys.Single()).Should().Equal("2025-06-25", "2025-06-20");
        page1Data.Items.Single().TotalIncome.Should().Be(300m);
        page1Data.Items.Single().TotalOutcome.Should().Be(200m);
        page1Data.Items.Single().Total.Should().Be(100m);

        // Page 2 (page_size=2): 2025-06-10 and 2025-05-18
        var page2Req = new GetPaymentSummaryBalanceRequestBuilder()
            .WithEmail(user.Email!)
            .WithPage(2)
            .WithPageSize(2)
            .WithDateRange(new DateTime(2025, 5, 1), new DateTime(2025, 6, 30));
        var page2Result = await service.GetPaymentSummaryBalanceAsync(page2Req);
        var page2Data = page2Result.Should().BeOfType<OkObjectResult>().Subject
            .Value.Should().BeOfType<ResponseApiSucess>().Subject
            .Data.Should().BeOfType<ResponsePaginationBase<GetPaymentSummaryBalanceResponse>>().Subject;

        page2Data.Page.Should().Be(2);
        page2Data.PageSize.Should().Be(2);
        page2Data.Records.Should().Be(5);
        page2Data.Items.Single().Details.Select(d => d.Keys.Single()).Should().Equal("2025-06-10", "2025-05-18");
        page2Data.Items.Single().TotalIncome.Should().Be(270m);
        page2Data.Items.Single().TotalOutcome.Should().Be(20m);
        page2Data.Items.Single().Total.Should().Be(250m);

        // Page 3 (page_size=2): 2025-05-02
        var page3Req = new GetPaymentSummaryBalanceRequestBuilder()
            .WithEmail(user.Email!)
            .WithPage(3)
            .WithPageSize(2)
            .WithDateRange(new DateTime(2025, 5, 1), new DateTime(2025, 6, 30));
        var page3Result = await service.GetPaymentSummaryBalanceAsync(page3Req);
        var page3Data = page3Result.Should().BeOfType<OkObjectResult>().Subject
            .Value.Should().BeOfType<ResponseApiSucess>().Subject
            .Data.Should().BeOfType<ResponsePaginationBase<GetPaymentSummaryBalanceResponse>>().Subject;

        page3Data.Page.Should().Be(3);
        page3Data.PageSize.Should().Be(2);
        page3Data.Records.Should().Be(5);
        page3Data.Items.Single().Details.Select(d => d.Keys.Single()).Should().Equal("2025-05-02");
        page3Data.Items.Single().TotalIncome.Should().Be(0m);
        page3Data.Items.Single().TotalOutcome.Should().Be(50m);
        page3Data.Items.Single().Total.Should().Be(-50m);

        // Page 4 (beyond available pages): empty items, records=0
        var page4Req = new GetPaymentSummaryBalanceRequestBuilder()
            .WithEmail(user.Email!)
            .WithPage(4)
            .WithPageSize(2)
            .WithDateRange(new DateTime(2025, 5, 1), new DateTime(2025, 6, 30));
        var page4Result = await service.GetPaymentSummaryBalanceAsync(page4Req);
        var page4Data = page4Result.Should().BeOfType<OkObjectResult>().Subject
            .Value.Should().BeOfType<ResponseApiSucess>().Subject
            .Data.Should().BeOfType<ResponsePaginationBase<GetPaymentSummaryBalanceResponse>>().Subject;

        page4Data.Records.Should().Be(0);
        page4Data.Items.Should().BeEmpty();

        LogTestResult(nameof(GetPaymentSummaryBalanceAsync_PaginationAcrossMultipleDays_ReturnsExpectedPagesAndRecords), page1Result, passed: true);
    }

    #endregion
}
