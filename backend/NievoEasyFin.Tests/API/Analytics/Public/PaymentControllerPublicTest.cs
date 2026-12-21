using System.IdentityModel.Tokens.Jwt;
using System.Reflection;
using System.Security.Claims;
using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NievoEasyFin.Analytics;
using NievoEasyFin.Analytics.Controllers.Public;
using NievoEasyFin.Application.Data.Context.Database;
using NievoEasyFin.Application.Data.Views;
using NievoEasyFin.Application.Interfaces.Enum;
using NievoEasyFin.Application.Interfaces.Request;
using NievoEasyFin.Application.Interfaces.Response;
using NievoEasyFin.Application.Interfaces.Services;
using NievoEasyFin.Application.Models;
using NievoEasyFin.Application.Services.Base;
using NievoEasyFin.Application.Services.Security;
using NievoEasyFin.Tests.Build.Request;
using NievoEasyFin.Tests.Mocks.Helpers;
using NSubstitute;
using Xunit.Abstractions;

namespace NievoEasyFin.Tests.API.Analytics.Public;

/// <summary>
/// Unit tests for <see cref="PaymentController"/> and read-replica-only DI wiring in <c>NievoEasyFin.Analytics</c>.
/// </summary>
public class PaymentControllerPublicTest
{
    private readonly IAnalyticsPaymentService _mockAnalyticsPaymentService;
    private readonly JsonWebTokenService _jwtService;
    private readonly PaymentController _controller;
    private readonly ITestOutputHelper _output;

    static PaymentControllerPublicTest()
    {
        TestEnvironment.Setup();
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="PaymentControllerPublicTest"/> class.
    /// </summary>
    /// <param name="output">xUnit output helper for structured payload logging.</param>
    public PaymentControllerPublicTest(ITestOutputHelper output)
    {
        _output = output;
        _mockAnalyticsPaymentService = Substitute.For<IAnalyticsPaymentService>();
        _jwtService = new JsonWebTokenService(null!);
        _controller = new PaymentController(_mockAnalyticsPaymentService, _jwtService);
    }

    private void LogTestResult(string scenario, IActionResult result, bool passed)
    {
        var objectResult = result as ObjectResult;
        var statusCode = objectResult?.StatusCode ?? (result as StatusCodeResult)?.StatusCode;
        var payloadJson = JsonSerializer.Serialize(
            objectResult?.Value,
            new JsonSerializerOptions { WriteIndented = true }
        );

        _output.WriteLine($"[{(passed ? "PASS" : "FAIL")}] {scenario}");
        _output.WriteLine($"StatusCode: {statusCode}");
        _output.WriteLine($"Content: {payloadJson}");
    }

    private void LogPayload(string scenario, object payload, bool passed)
    {
        var payloadJson = JsonSerializer.Serialize(
            payload,
            new JsonSerializerOptions { WriteIndented = true }
        );

        _output.WriteLine($"[{(passed ? "PASS" : "FAIL")}] {scenario}");
        _output.WriteLine($"Content: {payloadJson}");
    }

    private static string BuildBearerToken(string email)
    {
        var token = new JwtSecurityToken(claims: new[] { new Claim("email", email) });
        return $"Bearer {new JwtSecurityTokenHandler().WriteToken(token)}";
    }

    #region Controller Metadata

    [Fact(DisplayName = "Analytics PaymentController defines public route, summary-balance HttpGet, Authorize, and ProducesResponseType attributes")]
    public void PaymentController_Metadata_HasExpectedRouteAuthorizeAndProducesAttributes()
    {
        var controllerType = typeof(PaymentController);
        var apiControllerAttr = controllerType.GetCustomAttribute<ApiControllerAttribute>();
        var routeAttr = controllerType.GetCustomAttribute<RouteAttribute>();

        var actionMethod = controllerType.GetMethod(nameof(PaymentController.GetPaymentSummaryBalanceAsync));
        var httpGetAttr = actionMethod?.GetCustomAttribute<HttpGetAttribute>();
        var authorizeAttr = actionMethod?.GetCustomAttribute<AuthorizeAttribute>();
        var producesAttrs = actionMethod?.GetCustomAttributes<ProducesResponseTypeAttribute>().ToList() ?? new();

        apiControllerAttr.Should().NotBeNull();
        routeAttr.Should().NotBeNull();
        routeAttr!.Template.Should().Be("api/public/v1/payment");

        actionMethod.Should().NotBeNull();
        httpGetAttr.Should().NotBeNull();
        httpGetAttr!.Template.Should().Be("summary-balance");
        authorizeAttr.Should().NotBeNull();

        producesAttrs.Should().Contain(a => a.StatusCode == StatusCodes.Status200OK && a.Type == typeof(ResponseApiSucess));
        producesAttrs.Should().Contain(a => a.StatusCode == StatusCodes.Status400BadRequest && a.Type == typeof(ResponseApiError));
        producesAttrs.Should().Contain(a => a.StatusCode == StatusCodes.Status404NotFound && a.Type == typeof(ResponseApiError));

        LogPayload(nameof(PaymentController_Metadata_HasExpectedRouteAuthorizeAndProducesAttributes), new
        {
            controller = controllerType.FullName,
            route = routeAttr.Template,
            subRoute = httpGetAttr.Template,
            authorize = authorizeAttr is not null,
            produces = producesAttrs.Select(a => new { a.StatusCode, type = a.Type.Name })
        }, passed: true);
    }

    [Fact(DisplayName = "Analytics PaymentController defines summary-goals HttpGet, Authorize, and ProducesResponseType attributes")]
    public void PaymentController_SummaryGoalsMetadata_HasExpectedRouteAuthorizeAndProducesAttributes()
    {
        var controllerType = typeof(PaymentController);
        var apiControllerAttr = controllerType.GetCustomAttribute<ApiControllerAttribute>();
        var routeAttr = controllerType.GetCustomAttribute<RouteAttribute>();

        var actionMethod = controllerType.GetMethod(nameof(PaymentController.GetPaymentSummaryGoalsAsync));
        var httpGetAttr = actionMethod?.GetCustomAttribute<HttpGetAttribute>();
        var authorizeAttr = actionMethod?.GetCustomAttribute<AuthorizeAttribute>();
        var producesAttrs = actionMethod?.GetCustomAttributes<ProducesResponseTypeAttribute>().ToList() ?? new();

        apiControllerAttr.Should().NotBeNull();
        routeAttr.Should().NotBeNull();
        routeAttr!.Template.Should().Be("api/public/v1/payment");

        actionMethod.Should().NotBeNull();
        httpGetAttr.Should().NotBeNull();
        httpGetAttr!.Template.Should().Be("summary-goals");
        authorizeAttr.Should().NotBeNull();

        producesAttrs.Should().Contain(a => a.StatusCode == StatusCodes.Status200OK && a.Type == typeof(ResponseApiSucess));
        producesAttrs.Should().Contain(a => a.StatusCode == StatusCodes.Status400BadRequest && a.Type == typeof(ResponseApiError));
        producesAttrs.Should().Contain(a => a.StatusCode == StatusCodes.Status404NotFound && a.Type == typeof(ResponseApiError));

        LogPayload(nameof(PaymentController_SummaryGoalsMetadata_HasExpectedRouteAuthorizeAndProducesAttributes), new
        {
            controller = controllerType.FullName,
            route = routeAttr.Template,
            subRoute = httpGetAttr.Template,
            authorize = authorizeAttr is not null,
            produces = producesAttrs.Select(a => new { a.StatusCode, type = a.Type.Name })
        }, passed: true);
    }

    #endregion

    #region Controller Delegation

    [Fact(DisplayName = "GetPaymentSummaryBalanceAsync extracts JWT email claim, allows standard filters, and delegates to IAnalyticsPaymentService")]
    public async Task GetPaymentSummaryBalanceAsync_ValidRequest_ExtractsJwtEmailAndDelegatesToService()
    {
        var dailySummary = new GetPaymentSummaryBalanceResponse(
            new DateTime(2025, 5, 1),
            new DateTime(2025, 6, 30),
            new[]
            {
                new PaymentSummaryBalancePeriodView("2025-06-30", 150.00m, 50.00m, 1)
            }
        );
        var payload = new ResponsePaginationBase<GetPaymentSummaryBalanceResponse>(
            1,
            10,
            1,
            new List<GetPaymentSummaryBalanceResponse> { dailySummary }
        );
        var expected = new OkObjectResult(new ResponseApiSucess(
            payload,
            EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_200_SUCCESS
        ));
        _mockAnalyticsPaymentService.GetPaymentSummaryBalanceAsync(Arg.Any<GetPaymentSummaryBalanceRequest>())
            .Returns(Task.FromResult<IActionResult>(expected));

        var httpContext = new DefaultHttpContext();
        httpContext.Request.QueryString = new QueryString("?page=1&page_size=10&from_date=2025-05-01&to_date=2025-06-30");
        _controller.ControllerContext = new ControllerContext { HttpContext = httpContext };

        var request = new GetPaymentSummaryBalanceRequestBuilder().WithEmptyEmail();
        var bearer = BuildBearerToken("analytics.user@nievo.com");

        var result = await _controller.GetPaymentSummaryBalanceAsync(bearer, request);

        result.Should().BeSameAs(expected);
        dailySummary.FromPeriod.Should().Be("2025-05-01");
        dailySummary.ToPeriod.Should().Be("2025-06-30");
        dailySummary.Details.Single().Keys.Should().Equal("2025-06-30");
        request.GetEmail().Should().Be("analytics.user@nievo.com");
        request.GetUnexpectedQueryParameters().Should().BeEmpty();
        await _mockAnalyticsPaymentService.Received(1).GetPaymentSummaryBalanceAsync(request);

        LogTestResult(nameof(GetPaymentSummaryBalanceAsync_ValidRequest_ExtractsJwtEmailAndDelegatesToService), result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryBalanceAsync accepts allowed query parameter names case-insensitively")]
    public async Task GetPaymentSummaryBalanceAsync_CaseInsensitiveAllowedQueryKeys_LeavesUnexpectedFiltersEmpty()
    {
        var expected = new OkObjectResult(new ResponseApiSucess(
            new ResponsePaginationBase<GetPaymentSummaryBalanceResponse>(1, 10, 0, new List<GetPaymentSummaryBalanceResponse>()),
            EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_200_SUCCESS
        ));
        _mockAnalyticsPaymentService.GetPaymentSummaryBalanceAsync(Arg.Any<GetPaymentSummaryBalanceRequest>())
            .Returns(Task.FromResult<IActionResult>(expected));

        var httpContext = new DefaultHttpContext();
        httpContext.Request.QueryString = new QueryString("?PAGE=1&Page_Size=10&From_Date=2025-05-01&TO_DATE=2025-06-30");
        _controller.ControllerContext = new ControllerContext { HttpContext = httpContext };

        var request = new GetPaymentSummaryBalanceRequestBuilder().WithEmptyEmail();
        var bearer = BuildBearerToken("case.user@nievo.com");

        var result = await _controller.GetPaymentSummaryBalanceAsync(bearer, request);

        result.Should().BeSameAs(expected);
        request.GetUnexpectedQueryParameters().Should().BeEmpty();
        await _mockAnalyticsPaymentService.Received(1).GetPaymentSummaryBalanceAsync(request);

        LogTestResult(nameof(GetPaymentSummaryBalanceAsync_CaseInsensitiveAllowedQueryKeys_LeavesUnexpectedFiltersEmpty), result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryBalanceAsync captures unexpected query parameters and forwards BadRequest from service")]
    public async Task GetPaymentSummaryBalanceAsync_UnexpectedQueryParameters_CapturesKeysAndForwardsBadRequest()
    {
        var expected = new BadRequestObjectResult(new ResponseApiError(
            EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_UNEXPECTED_QUERY_FILTER
        ));
        _mockAnalyticsPaymentService.GetPaymentSummaryBalanceAsync(Arg.Any<GetPaymentSummaryBalanceRequest>())
            .Returns(Task.FromResult<IActionResult>(expected));

        var httpContext = new DefaultHttpContext();
        httpContext.Request.QueryString = new QueryString("?page=1&page_size=10&from_date=2025-05-01&to_date=2025-06-30&category=3&status=1");
        _controller.ControllerContext = new ControllerContext { HttpContext = httpContext };

        var request = new GetPaymentSummaryBalanceRequestBuilder().WithEmptyEmail();
        var bearer = BuildBearerToken("filter.user@nievo.com");

        var result = await _controller.GetPaymentSummaryBalanceAsync(bearer, request);

        result.Should().BeSameAs(expected);
        request.GetEmail().Should().Be("filter.user@nievo.com");
        request.GetUnexpectedQueryParameters().Should().Equal("category", "status");
        await _mockAnalyticsPaymentService.Received(1).GetPaymentSummaryBalanceAsync(request);

        LogTestResult(nameof(GetPaymentSummaryBalanceAsync_UnexpectedQueryParameters_CapturesKeysAndForwardsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryBalanceAsync forwards NotFound result from IAnalyticsPaymentService")]
    public async Task GetPaymentSummaryBalanceAsync_UserNotFound_ForwardsNotFound()
    {
        var expected = new NotFoundObjectResult(new ResponseApiError(
            EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_404_USER_NOT_FOUND
        ));
        _mockAnalyticsPaymentService.GetPaymentSummaryBalanceAsync(Arg.Any<GetPaymentSummaryBalanceRequest>())
            .Returns(Task.FromResult<IActionResult>(expected));

        var request = new GetPaymentSummaryBalanceRequestBuilder();
        var bearer = BuildBearerToken("missing.user@nievo.com");

        var result = await _controller.GetPaymentSummaryBalanceAsync(bearer, request);

        result.Should().BeSameAs(expected);
        request.GetEmail().Should().Be("missing.user@nievo.com");
        await _mockAnalyticsPaymentService.Received(1).GetPaymentSummaryBalanceAsync(request);

        LogTestResult(nameof(GetPaymentSummaryBalanceAsync_UserNotFound_ForwardsNotFound), result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryGoalsAsync extracts JWT email claim, allows standard filters, and delegates to IAnalyticsPaymentService")]
    public async Task GetPaymentSummaryGoalsAsync_ValidRequest_ExtractsJwtEmailAndDelegatesToService()
    {
        var goalDetail = new PaymentSummaryGoalsDetailItemResponse(
            "Moradia",
            true,
            30,
            new Dictionary<string, object>
            {
                ["2025-06"] = new List<PaymentSummaryGoalsCategoryItemResponse>
                {
                    new(-1500m, "Aluguel")
                }
            }
        );
        var goalsSummary = new GetPaymentSummaryGoalsResponse(
            new DateTime(2025, 5, 1),
            new DateTime(2025, 6, 1),
            new List<PaymentSummaryGoalsDetailItemResponse> { goalDetail }
        );
        var payload = new ResponsePaginationBase<GetPaymentSummaryGoalsResponse>(
            1,
            10,
            1,
            new List<GetPaymentSummaryGoalsResponse> { goalsSummary }
        );
        var expected = new OkObjectResult(new ResponseApiSucess(
            payload,
            EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_200_SUCCESS
        ));
        _mockAnalyticsPaymentService.GetPaymentSummaryGoalsAsync(Arg.Any<GetPaymentSummaryGoalsRequest>())
            .Returns(Task.FromResult<IActionResult>(expected));

        var httpContext = new DefaultHttpContext();
        httpContext.Request.QueryString = new QueryString(
            "?page=1&page_size=10&transaction_status_id=1&transaction_situation_id=2&start_period=2025-05&end_period=2025-06"
        );
        _controller.ControllerContext = new ControllerContext { HttpContext = httpContext };

        var request = new GetPaymentSummaryGoalsRequestBuilder()
            .WithEmptyEmail()
            .WithTransactionStatusId(EnumTransactionStatus.EFETIVADO)
            .WithTransactionSituationId(EnumTransactionSituation.SAIDA)
            .WithPeriodRange("2025-05", "2025-06");
        var bearer = BuildBearerToken("goals.user@nievo.com");

        var result = await _controller.GetPaymentSummaryGoalsAsync(bearer, request);

        result.Should().BeSameAs(expected);
        goalsSummary.FromPeriod.Should().Be("2025-05");
        goalsSummary.ToPeriod.Should().Be("2025-06");
        request.GetEmail().Should().Be("goals.user@nievo.com");
        request.GetUnexpectedQueryParameters().Should().BeEmpty();
        await _mockAnalyticsPaymentService.Received(1).GetPaymentSummaryGoalsAsync(request);

        LogTestResult(nameof(GetPaymentSummaryGoalsAsync_ValidRequest_ExtractsJwtEmailAndDelegatesToService), result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryGoalsAsync accepts allowed query parameter names case-insensitively")]
    public async Task GetPaymentSummaryGoalsAsync_CaseInsensitiveAllowedQueryKeys_LeavesUnexpectedFiltersEmpty()
    {
        var expected = new OkObjectResult(new ResponseApiSucess(
            new ResponsePaginationBase<GetPaymentSummaryGoalsResponse>(1, 10, 0, new List<GetPaymentSummaryGoalsResponse>()),
            EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_200_SUCCESS
        ));
        _mockAnalyticsPaymentService.GetPaymentSummaryGoalsAsync(Arg.Any<GetPaymentSummaryGoalsRequest>())
            .Returns(Task.FromResult<IActionResult>(expected));

        var httpContext = new DefaultHttpContext();
        httpContext.Request.QueryString = new QueryString(
            "?PAGE=1&Page_Size=10&Transaction_Status_Id=1&TRANSACTION_SITUATION_ID=2&Start_Period=2025-05&END_PERIOD=2025-06"
        );
        _controller.ControllerContext = new ControllerContext { HttpContext = httpContext };

        var request = new GetPaymentSummaryGoalsRequestBuilder().WithEmptyEmail();
        var bearer = BuildBearerToken("goals.case@nievo.com");

        var result = await _controller.GetPaymentSummaryGoalsAsync(bearer, request);

        result.Should().BeSameAs(expected);
        request.GetUnexpectedQueryParameters().Should().BeEmpty();
        await _mockAnalyticsPaymentService.Received(1).GetPaymentSummaryGoalsAsync(request);

        LogTestResult(nameof(GetPaymentSummaryGoalsAsync_CaseInsensitiveAllowedQueryKeys_LeavesUnexpectedFiltersEmpty), result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryGoalsAsync captures unexpected query parameters and forwards BadRequest from service")]
    public async Task GetPaymentSummaryGoalsAsync_UnexpectedQueryParameters_CapturesKeysAndForwardsBadRequest()
    {
        var expected = new BadRequestObjectResult(new ResponseApiError(
            EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_UNEXPECTED_QUERY_FILTER
        ));
        _mockAnalyticsPaymentService.GetPaymentSummaryGoalsAsync(Arg.Any<GetPaymentSummaryGoalsRequest>())
            .Returns(Task.FromResult<IActionResult>(expected));

        var httpContext = new DefaultHttpContext();
        httpContext.Request.QueryString = new QueryString(
            "?page=1&page_size=10&start_period=2025-05&end_period=2025-06&goal_id=4&category=Alimentacao"
        );
        _controller.ControllerContext = new ControllerContext { HttpContext = httpContext };

        var request = new GetPaymentSummaryGoalsRequestBuilder().WithEmptyEmail();
        var bearer = BuildBearerToken("goals.filter@nievo.com");

        var result = await _controller.GetPaymentSummaryGoalsAsync(bearer, request);

        result.Should().BeSameAs(expected);
        request.GetEmail().Should().Be("goals.filter@nievo.com");
        request.GetUnexpectedQueryParameters().Should().Equal("goal_id", "category");
        await _mockAnalyticsPaymentService.Received(1).GetPaymentSummaryGoalsAsync(request);

        LogTestResult(nameof(GetPaymentSummaryGoalsAsync_UnexpectedQueryParameters_CapturesKeysAndForwardsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "GetPaymentSummaryGoalsAsync forwards NotFound result from IAnalyticsPaymentService")]
    public async Task GetPaymentSummaryGoalsAsync_UserNotFound_ForwardsNotFound()
    {
        var expected = new NotFoundObjectResult(new ResponseApiError(
            EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_404_USER_NOT_FOUND
        ));
        _mockAnalyticsPaymentService.GetPaymentSummaryGoalsAsync(Arg.Any<GetPaymentSummaryGoalsRequest>())
            .Returns(Task.FromResult<IActionResult>(expected));

        var request = new GetPaymentSummaryGoalsRequestBuilder();
        var bearer = BuildBearerToken("missing.goals@nievo.com");

        var result = await _controller.GetPaymentSummaryGoalsAsync(bearer, request);

        result.Should().BeSameAs(expected);
        request.GetEmail().Should().Be("missing.goals@nievo.com");
        await _mockAnalyticsPaymentService.Received(1).GetPaymentSummaryGoalsAsync(request);

        LogTestResult(nameof(GetPaymentSummaryGoalsAsync_UserNotFound_ForwardsNotFound), result, passed: true);
    }

    #endregion

    #region Startup Replica-Only DI Verification

    [Fact(DisplayName = "Analytics Startup registers AuthReplica, CoreReplica, read-only Models, and IAnalyticsPaymentService without AuthOrigin or CoreOrigin")]
    public void Startup_ConfigureServices_RegistersReplicaContextsAndAnalyticsPaymentServicesWithoutOriginContexts()
    {
        var configuration = new ConfigurationBuilder().Build();
        var services = new ServiceCollection();
        var startup = new Startup(configuration, configureGlobalValidatorOptions: false);

        startup.ConfigureServices(services);

        // Replica contexts MUST be registered
        services.Should().Contain(s => s.ServiceType == typeof(AuthReplica) && s.Lifetime == ServiceLifetime.Scoped);
        services.Should().Contain(s => s.ServiceType == typeof(CoreReplica) && s.Lifetime == ServiceLifetime.Scoped);

        // Origin contexts MUST NOT be registered in Analytics API
        services.Should().NotContain(s => s.ServiceType == typeof(AuthOrigin));
        services.Should().NotContain(s => s.ServiceType == typeof(CoreOrigin));

        // Analytics read-only models MUST be registered as Scoped and depend exclusively on Replica contexts
        var userModelDescriptor = services.FirstOrDefault(s => s.ServiceType == typeof(AnalyticsUserModel));
        userModelDescriptor.Should().NotBeNull();
        userModelDescriptor!.Lifetime.Should().Be(ServiceLifetime.Scoped);

        var transactionModelDescriptor = services.FirstOrDefault(s => s.ServiceType == typeof(AnalyticsTransactionModel));
        transactionModelDescriptor.Should().NotBeNull();
        transactionModelDescriptor!.Lifetime.Should().Be(ServiceLifetime.Scoped);

        typeof(AnalyticsUserModel).GetConstructors()
            .Single().GetParameters().Select(p => p.ParameterType)
            .Should().Equal(typeof(AuthReplica));

        typeof(AnalyticsTransactionModel).GetConstructors()
            .Single().GetParameters().Select(p => p.ParameterType)
            .Should().Equal(typeof(CoreReplica));

        // Analytics payment service MUST be registered as Scoped with a single public constructor using replica models
        var paymentServiceDescriptor = services.FirstOrDefault(s => s.ServiceType == typeof(IAnalyticsPaymentService));
        paymentServiceDescriptor.Should().NotBeNull();
        paymentServiceDescriptor!.ImplementationType.Should().Be(typeof(AnalyticsPaymentService));
        paymentServiceDescriptor.Lifetime.Should().Be(ServiceLifetime.Scoped);

        typeof(AnalyticsPaymentService).GetConstructors()
            .Single().GetParameters().Select(p => p.ParameterType)
            .Should().Equal(typeof(AnalyticsUserModel), typeof(AnalyticsTransactionModel));

        LogPayload(nameof(Startup_ConfigureServices_RegistersReplicaContextsAndAnalyticsPaymentServicesWithoutOriginContexts), new
        {
            authReplicaRegistered = true,
            coreReplicaRegistered = true,
            authOriginRegistered = services.Any(s => s.ServiceType == typeof(AuthOrigin)),
            coreOriginRegistered = services.Any(s => s.ServiceType == typeof(CoreOrigin)),
            analyticsUserModelRegistered = true,
            analyticsTransactionModelRegistered = true,
            analyticsPaymentService = paymentServiceDescriptor.ImplementationType!.Name
        }, passed: true);
    }

    #endregion
}
