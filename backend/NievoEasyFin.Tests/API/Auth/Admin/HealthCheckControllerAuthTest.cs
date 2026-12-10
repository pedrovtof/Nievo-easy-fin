using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NievoEasyFin.Application.Extensions.Enum;
using NievoEasyFin.Application.Interfaces.Enum;
using NievoEasyFin.Application.Interfaces.Response;
using NievoEasyFin.Auth.Controllers.Admin;
using NievoEasyFin.Tests.Mocks.Database;
using NievoEasyFin.Tests.Mocks.Helpers;
using NievoEasyFin.Tests.Mocks.Infrastructure;
using StackExchange.Redis;
using Xunit.Abstractions;

namespace NievoEasyFin.Tests.API.Auth.Admin;

/// <summary>
/// Unit and integration tests for <see cref="HealthCheckController"/> in <c>NievoEasyFin.Auth</c>.
/// </summary>
public class HealthCheckControllerAuthTest
{
    private readonly ITestOutputHelper _output;

    static HealthCheckControllerAuthTest()
    {
        TestEnvironment.Setup();
    }

    public HealthCheckControllerAuthTest(ITestOutputHelper output)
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

    #region Success

    [Fact(DisplayName = "Auth HealthCheck returns 200 OK with HEALTHCHECK_AUTHSERVICE_200_ALIVE code")]
    public void HealthCheck_ReturnsOkWithEnumCode()
    {
        var (origin, replica) = DbContextMockFactory.CreateSharedAuthContexts();
        var cache = MockHelper.CreateMockedCacheService(new Mock<IDatabase>());
        var controller = new HealthCheckController(origin, replica, cache, new SmtpModelMock());

        var result = controller.HealthCheck();

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var response = ok.Value.Should().BeOfType<ResponseApiSucess>().Subject;
        response.Success.Should().BeTrue();
        response.Code.Should().Equal((int)EnumErrosApi.HEALTHCHECK_AUTHSERVICE_200_ALIVE);
        LogTestResult(nameof(HealthCheck_ReturnsOkWithEnumCode), result, passed: true);
    }

    [Fact(DisplayName = "Auth HealthCheckDatabasePgsqlMainNodeAsync returns 200 OK with enum code")]
    public async Task HealthCheckDatabasePgsqlMainNodeAsync_ReturnsOkWithEnumCode()
    {
        var (origin, replica) = DbContextMockFactory.CreateSharedAuthContexts();
        var cache = MockHelper.CreateMockedCacheService(new Mock<IDatabase>());
        var controller = new HealthCheckController(origin, replica, cache, new SmtpModelMock());

        var result = await controller.HealthCheckDatabasePgsqlMainNodeAsync();

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var response = ok.Value.Should().BeOfType<ResponseApiSucess>().Subject;
        response.Success.Should().BeTrue();
        response.Code.Should().Equal((int)EnumErrosApi.HEALTHCHECK_AUTHSERVICE_200_PGSQL_MAIN_NODE_OK);
        LogTestResult(nameof(HealthCheckDatabasePgsqlMainNodeAsync_ReturnsOkWithEnumCode), result, passed: true);
    }

    [Fact(DisplayName = "Auth HealthCheckDatabasePgsqlReplicaNodeAsync returns 200 OK with enum code")]
    public async Task HealthCheckDatabasePgsqlReplicaNodeAsync_ReturnsOkWithEnumCode()
    {
        var (origin, replica) = DbContextMockFactory.CreateSharedAuthContexts();
        var cache = MockHelper.CreateMockedCacheService(new Mock<IDatabase>());
        var controller = new HealthCheckController(origin, replica, cache, new SmtpModelMock());

        var result = await controller.HealthCheckDatabasePgsqlReplicaNodeAsync();

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var response = ok.Value.Should().BeOfType<ResponseApiSucess>().Subject;
        response.Success.Should().BeTrue();
        response.Code.Should().Equal((int)EnumErrosApi.HEALTHCHECK_AUTHSERVICE_200_PGSQL_REPLICA_NODE_OK);
        LogTestResult(nameof(HealthCheckDatabasePgsqlReplicaNodeAsync_ReturnsOkWithEnumCode), result, passed: true);
    }

    [Fact(DisplayName = "Auth HealthCheckDatabaseCacheMainNodeAsync returns 200 OK with enum code when cache responds")]
    public async Task HealthCheckDatabaseCacheMainNodeAsync_WhenCacheResponds_ReturnsOkWithEnumCode()
    {
        var (origin, replica) = DbContextMockFactory.CreateSharedAuthContexts();
        var dbMock = new Mock<IDatabase>();
        dbMock.Setup(d => d.StringSetAsync(It.IsAny<RedisKey>(), It.IsAny<RedisValue>(), It.IsAny<TimeSpan?>(), It.IsAny<When>(), It.IsAny<CommandFlags>()))
              .ReturnsAsync(true);
        dbMock.Setup(d => d.StringGetAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()))
              .ReturnsAsync(new RedisValue("example"));

        var cache = MockHelper.CreateMockedCacheService(dbMock);
        var controller = new HealthCheckController(origin, replica, cache, new SmtpModelMock());

        var result = await controller.HealthCheckDatabaseCacheMainNodeAsync();

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var response = ok.Value.Should().BeOfType<ResponseApiSucess>().Subject;
        response.Success.Should().BeTrue();
        response.Data.Should().Be("example");
        response.Code.Should().Equal((int)EnumErrosApi.HEALTHCHECK_AUTHSERVICE_200_CACHE_MAIN_NODE_OK);
        LogTestResult(nameof(HealthCheckDatabaseCacheMainNodeAsync_WhenCacheResponds_ReturnsOkWithEnumCode), result, passed: true);
    }

    [Fact(DisplayName = "Auth HealthCheckSmtpSendEmailAsync returns 200 OK with enum code")]
    public async Task HealthCheckSmtpSendEmailAsync_ReturnsOkWithEnumCode()
    {
        var (origin, replica) = DbContextMockFactory.CreateSharedAuthContexts();
        var cache = MockHelper.CreateMockedCacheService(new Mock<IDatabase>());
        var controller = new HealthCheckController(origin, replica, cache, new SmtpModelMock());

        var result = await controller.HealthCheckSmtpSendEmailAsync("health@nievo.com");

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var response = ok.Value.Should().BeOfType<ResponseApiSucess>().Subject;
        response.Success.Should().BeTrue();
        response.Data.Should().Be(EnumErrosApi.HEALTHCHECK_AUTHSERVICE_200_SMTP_SENT.GetDescription());
        response.Code.Should().Equal((int)EnumErrosApi.HEALTHCHECK_AUTHSERVICE_200_SMTP_SENT);
        LogTestResult(nameof(HealthCheckSmtpSendEmailAsync_ReturnsOkWithEnumCode), result, passed: true);
    }

    #endregion

    #region BadRequest Errors

    [Fact(DisplayName = "Auth HealthCheckDatabaseCacheMainNodeAsync returns 400 BadRequest with enum code when cache returns null")]
    public async Task HealthCheckDatabaseCacheMainNodeAsync_WhenCacheReturnsNull_ReturnsBadRequestWithEnumCode()
    {
        var (origin, replica) = DbContextMockFactory.CreateSharedAuthContexts();
        var dbMock = new Mock<IDatabase>();
        dbMock.Setup(d => d.StringSetAsync(It.IsAny<RedisKey>(), It.IsAny<RedisValue>(), It.IsAny<TimeSpan?>(), It.IsAny<When>(), It.IsAny<CommandFlags>()))
              .ReturnsAsync(true);
        dbMock.Setup(d => d.StringGetAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()))
              .ReturnsAsync(RedisValue.Null);

        var cache = MockHelper.CreateMockedCacheService(dbMock);
        var controller = new HealthCheckController(origin, replica, cache, new SmtpModelMock());

        var result = await controller.HealthCheckDatabaseCacheMainNodeAsync();

        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequest.Value.Should().BeOfType<ResponseApiError>().Subject;
        response.Error.Should().BeTrue();
        response.Errors.Should().Be(1);
        response.Messages.Should().Equal(EnumErrosApi.HEALTHCHECK_AUTHSERVICE_400_CACHE_MAIN_NODE_UNAVAILABLE.GetDescription());
        response.Code.Should().Equal((int)EnumErrosApi.HEALTHCHECK_AUTHSERVICE_400_CACHE_MAIN_NODE_UNAVAILABLE);
        LogTestResult(nameof(HealthCheckDatabaseCacheMainNodeAsync_WhenCacheReturnsNull_ReturnsBadRequestWithEnumCode), result, passed: true);
    }

    #endregion
}
