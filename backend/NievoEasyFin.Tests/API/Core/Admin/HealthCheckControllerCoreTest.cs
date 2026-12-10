using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using NievoEasyFin.Application.Interfaces.Enum;
using NievoEasyFin.Application.Interfaces.Response;
using NievoEasyFin.Core.Controllers.Admin;
using NievoEasyFin.Tests.API.Core.Public;
using Xunit.Abstractions;

namespace NievoEasyFin.Tests.API.Core.Admin;

/// <summary>
/// Unit and integration tests for <see cref="HealthCheckController"/> in <c>NievoEasyFin.Core</c>.
/// </summary>
public class HealthCheckControllerCoreTest : AccountsServiceTestBase
{
    public HealthCheckControllerCoreTest(ITestOutputHelper output) : base(output) { }

    #region Success

    [Fact(DisplayName = "Core HealthCheck returns 200 OK with HEALTHCHECK_CORESERVICE_200_ALIVE code")]
    public void HealthCheck_ReturnsOkWithEnumCode()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var controller = new HealthCheckController(origin, replica);

        var result = controller.HealthCheck();

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var response = ok.Value.Should().BeOfType<ResponseApiSucess>().Subject;
        response.Success.Should().BeTrue();
        response.Code.Should().Equal((int)EnumErrosApi.HEALTHCHECK_CORESERVICE_200_ALIVE);
        LogTestResult(nameof(HealthCheck_ReturnsOkWithEnumCode), result, passed: true);
    }

    [Fact(DisplayName = "Core HealthCheckDatabasePgsqlMainNodeAsync returns 200 OK with enum code")]
    public async Task HealthCheckDatabasePgsqlMainNodeAsync_ReturnsOkWithEnumCode()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var controller = new HealthCheckController(origin, replica);

        var result = await controller.HealthCheckDatabasePgsqlMainNodeAsync();

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var response = ok.Value.Should().BeOfType<ResponseApiSucess>().Subject;
        response.Success.Should().BeTrue();
        response.Code.Should().Equal((int)EnumErrosApi.HEALTHCHECK_CORESERVICE_200_PGSQL_MAIN_NODE_OK);
        LogTestResult(nameof(HealthCheckDatabasePgsqlMainNodeAsync_ReturnsOkWithEnumCode), result, passed: true);
    }

    [Fact(DisplayName = "Core HealthCheckDatabasePgsqlReplicaNodeAsync returns 200 OK with enum code")]
    public async Task HealthCheckDatabasePgsqlReplicaNodeAsync_ReturnsOkWithEnumCode()
    {
        var (origin, replica) = CreateSharedCoreContexts();
        var controller = new HealthCheckController(origin, replica);

        var result = await controller.HealthCheckDatabasePgsqlReplicaNodeAsync();

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var response = ok.Value.Should().BeOfType<ResponseApiSucess>().Subject;
        response.Success.Should().BeTrue();
        response.Code.Should().Equal((int)EnumErrosApi.HEALTHCHECK_CORESERVICE_200_PGSQL_REPLICA_NODE_OK);
        LogTestResult(nameof(HealthCheckDatabasePgsqlReplicaNodeAsync_ReturnsOkWithEnumCode), result, passed: true);
    }

    #endregion
}
