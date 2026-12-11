using System.Reflection;
using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NievoEasyFin.Analytics;
using NievoEasyFin.Analytics.Controllers.Admin;
using NievoEasyFin.Application.Configuration;
using NievoEasyFin.Application.Extensions.Enum;
using NievoEasyFin.Application.Interfaces.Enum;
using NievoEasyFin.Application.Interfaces.Response;
using NievoEasyFin.Application.Interfaces.Services;
using NievoEasyFin.Application.Services.Base;
using NievoEasyFin.Application.Services.Security;
using NievoEasyFin.Tests.Mocks.Helpers;
using NSubstitute;
using Xunit.Abstractions;

namespace NievoEasyFin.Tests.API.Analytics.Admin;

/// <summary>
/// Unit and integration tests for <see cref="HealthCheckController"/> and <see cref="AnalyticsHealthCheckService"/>
/// in <c>NievoEasyFin.Analytics</c>.
/// </summary>
public class HealthCheckControllerAnalyticsTest
{
    private readonly ITestOutputHelper _output;

    static HealthCheckControllerAnalyticsTest()
    {
        TestEnvironment.Setup();
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="HealthCheckControllerAnalyticsTest"/> class.
    /// </summary>
    /// <param name="output">xUnit test output helper for structured response logging.</param>
    public HealthCheckControllerAnalyticsTest(ITestOutputHelper output)
    {
        _output = output;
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

    #region Controller Unit Tests

    [Fact(DisplayName = "Analytics HealthCheckController delegates HealthCheckAsync to IAnalyticsHealthCheckService")]
    public async Task HealthCheckAsync_ValidRequest_CallsServiceAndReturnsResult()
    {
        var mockService = Substitute.For<IAnalyticsHealthCheckService>();
        var expected = new OkObjectResult(new ResponseApiSucess(
            new GetAnalyticsHealthCheckResponse("Alive"),
            EnumErrosApi.HEALTHCHECK_ANALYTICSSERVICE_200_ALIVE
        ));
        mockService.HealthCheckAsync().Returns(Task.FromResult<IActionResult>(expected));

        var controller = new HealthCheckController(mockService);

        var result = await controller.HealthCheckAsync();

        result.Should().BeSameAs(expected);
        await mockService.Received(1).HealthCheckAsync();
        LogTestResult(nameof(HealthCheckAsync_ValidRequest_CallsServiceAndReturnsResult), result, passed: true);
    }

    [Fact(DisplayName = "Analytics HealthCheckController defines expected route, AllowAnonymous, HttpGet, and ProducesResponseType attributes")]
    public void HealthCheckController_Metadata_HasExpectedRouteAndAllowAnonymousAttributes()
    {
        var controllerType = typeof(HealthCheckController);
        var apiControllerAttr = controllerType.GetCustomAttribute<ApiControllerAttribute>();
        var routeAttr = controllerType.GetCustomAttribute<RouteAttribute>();

        var actionMethod = controllerType.GetMethod(nameof(HealthCheckController.HealthCheckAsync));
        var httpGetAttr = actionMethod?.GetCustomAttribute<HttpGetAttribute>();
        var allowAnonymousAttr = actionMethod?.GetCustomAttribute<AllowAnonymousAttribute>();
        var producesAttr = actionMethod?.GetCustomAttributes<ProducesResponseTypeAttribute>()
            .FirstOrDefault(a => a.StatusCode == StatusCodes.Status200OK);

        apiControllerAttr.Should().NotBeNull();
        routeAttr.Should().NotBeNull();
        routeAttr!.Template.Should().Be("api/admin/v1/[controller]");

        actionMethod.Should().NotBeNull();
        httpGetAttr.Should().NotBeNull();
        httpGetAttr!.Template.Should().Be(string.Empty);
        allowAnonymousAttr.Should().NotBeNull();
        producesAttr.Should().NotBeNull();
        producesAttr!.Type.Should().Be(typeof(ResponseApiSucess));

        LogPayload(nameof(HealthCheckController_Metadata_HasExpectedRouteAndAllowAnonymousAttributes), new
        {
            controller = controllerType.FullName,
            route = routeAttr.Template,
            httpMethod = "GET",
            subRoute = httpGetAttr.Template,
            allowAnonymous = allowAnonymousAttr is not null,
            produces200 = producesAttr.Type.Name
        }, passed: true);
    }

    #endregion

    #region Success

    [Fact(DisplayName = "Analytics HealthCheck returns 200 OK with GetAnalyticsHealthCheckResponse and HEALTHCHECK_ANALYTICSSERVICE_200_ALIVE code")]
    public async Task HealthCheckAsync_ReturnsOkWithResponseContractAndEnumCode()
    {
        var controller = new HealthCheckController(new AnalyticsHealthCheckService());

        var result = await controller.HealthCheckAsync();

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.StatusCode.Should().Be(StatusCodes.Status200OK);

        var response = ok.Value.Should().BeOfType<ResponseApiSucess>().Subject;
        response.Success.Should().BeTrue();
        response.Code.Should().Equal((int)EnumErrosApi.HEALTHCHECK_ANALYTICSSERVICE_200_ALIVE);

        var data = response.Data.Should().BeOfType<GetAnalyticsHealthCheckResponse>().Subject;
        data.Message.Should().Be("Alive");

        var json = JsonSerializer.Serialize(response);
        using var doc = JsonDocument.Parse(json);
        doc.RootElement.GetProperty("success").GetBoolean().Should().BeTrue();
        doc.RootElement.GetProperty("data").GetProperty("message").GetString().Should().Be("Alive");
        doc.RootElement.GetProperty("code").EnumerateArray().Select(e => e.GetInt32())
            .Should().Equal((int)EnumErrosApi.HEALTHCHECK_ANALYTICSSERVICE_200_ALIVE);

        LogTestResult(nameof(HealthCheckAsync_ReturnsOkWithResponseContractAndEnumCode), result, passed: true);
    }

    [Fact(DisplayName = "AnalyticsHealthCheckService HealthCheckAsync returns 200 OK with typed response contract and enum code 361")]
    public async Task AnalyticsHealthCheckService_HealthCheckAsync_ReturnsOkWithResponseContractAndEnumCode()
    {
        var service = new AnalyticsHealthCheckService();

        var result = await service.HealthCheckAsync();

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.StatusCode.Should().Be(StatusCodes.Status200OK);

        var response = ok.Value.Should().BeOfType<ResponseApiSucess>().Subject;
        response.Success.Should().BeTrue();
        response.Code.Should().Equal((int)EnumErrosApi.HEALTHCHECK_ANALYTICSSERVICE_200_ALIVE);

        var data = response.Data.Should().BeOfType<GetAnalyticsHealthCheckResponse>().Subject;
        data.Message.Should().Be("Alive");
        EnumErrosApi.HEALTHCHECK_ANALYTICSSERVICE_200_ALIVE.GetDescription().Should().Be("Analytics service is alive.");

        LogTestResult(nameof(AnalyticsHealthCheckService_HealthCheckAsync_ReturnsOkWithResponseContractAndEnumCode), result, passed: true);
    }

    #endregion

    #region Startup Wiring

    [Fact(DisplayName = "Analytics Startup registers IAnalyticsHealthCheckService and JWT security services")]
    public void Startup_ConfigureServices_RegistersAnalyticsHealthCheckServiceAndSecurityComponents()
    {
        var configuration = new ConfigurationBuilder().Build();
        var services = new ServiceCollection();
        var startup = new Startup(configuration, configureGlobalValidatorOptions: false);

        startup.ConfigureServices(services);

        var healthCheckDescriptor = services.FirstOrDefault(s => s.ServiceType == typeof(IAnalyticsHealthCheckService));
        healthCheckDescriptor.Should().NotBeNull();
        healthCheckDescriptor!.ImplementationType.Should().Be(typeof(AnalyticsHealthCheckService));
        healthCheckDescriptor.Lifetime.Should().Be(ServiceLifetime.Scoped);

        var jwtConfigDescriptor = services.FirstOrDefault(s => s.ServiceType == typeof(JsonWebTokenConfiguration));
        jwtConfigDescriptor.Should().NotBeNull();
        jwtConfigDescriptor!.Lifetime.Should().Be(ServiceLifetime.Singleton);

        var jwtServiceDescriptor = services.FirstOrDefault(s => s.ServiceType == typeof(JsonWebTokenService));
        jwtServiceDescriptor.Should().NotBeNull();
        jwtServiceDescriptor!.Lifetime.Should().Be(ServiceLifetime.Scoped);

        LogPayload(nameof(Startup_ConfigureServices_RegistersAnalyticsHealthCheckServiceAndSecurityComponents), new
        {
            healthCheckService = healthCheckDescriptor.ImplementationType!.Name,
            healthCheckLifetime = healthCheckDescriptor.Lifetime.ToString(),
            jwtConfigurationRegistered = true,
            jwtConfigurationLifetime = jwtConfigDescriptor.Lifetime.ToString(),
            jwtServiceRegistered = true,
            jwtServiceLifetime = jwtServiceDescriptor.Lifetime.ToString()
        }, passed: true);
    }

    #endregion
}
