using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NievoEasyFin.Application.Models;
using NievoEasyFin.Application.Services.Base;
using NievoEasyFin.Application.Services.Security;
using NievoEasyFin.Application.Infrastructure.Auth;
using NievoEasyFin.Application.Data.Context.Database;
using NievoEasyFin.Tests.Mocks.Helpers;
using NievoEasyFin.Tests.Mocks.Infrastructure;
using StackExchange.Redis;
using WireMock.Server;
using Xunit.Abstractions;
using NievoEasyFin.Application.Services.Cache;

namespace NievoEasyFin.Tests.API.Auth.Public;

[Collection("WireMock collection")]
public abstract class UsersServiceTestBase : IDisposable
{
    protected readonly CryptoPasswordService _cryptoPasswordService;
    protected readonly WireMockServer _wireMockServer;
    protected readonly ITestOutputHelper Output;

    static UsersServiceTestBase()
    {
        TestEnvironment.Setup();
    }

    protected UsersServiceTestBase(WireMockFixture fixture, ITestOutputHelper output)
    {
        _cryptoPasswordService = new CryptoPasswordService();
        _wireMockServer = fixture.Server;
        _wireMockServer.Reset();
        Output = output;
    }

    public void Dispose()
    {
        // No need to stop server here as it's static, but could reset
    }

    protected AuthUserService CreateService(
        AuthOrigin authOrigin,
        AuthReplica authReplica,
        SmtpModelMock? smtpMock = null,
        AuthDbCacheService? cache = null)
    {
        var userModel = new UserModel(authOrigin, authReplica);
        var userProviderSsoModel = new UserProviderSsoModel(authOrigin, authReplica);
        var ssoProviderAuth = new SSoProviderAuth(authReplica);
        var acceptTermsModel = new AcceptTermsModel(authOrigin, authReplica);
        var usersAcceptedTermsModel = new UsersAcceptedTermsModel(authOrigin, authReplica);

        var cacheService = cache ?? CreateDefaultCacheService();

        return new AuthUserService(
            _cryptoPasswordService,
            userProviderSsoModel,
            ssoProviderAuth,
            smtpMock ?? new SmtpModelMock(),
            acceptTermsModel,
            usersAcceptedTermsModel,
            userModel,
            cacheService
        );
    }

    private static AuthDbCacheService CreateDefaultCacheService()
    {
        var dbMock = new Mock<IDatabase>();
        dbMock.Setup(d => d.StringGetAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()))
              .ReturnsAsync(RedisValue.Null);
        dbMock.Setup(d => d.StringSetAsync(It.IsAny<RedisKey>(), It.IsAny<RedisValue>(), It.IsAny<TimeSpan?>(), It.IsAny<When>(), It.IsAny<CommandFlags>()))
              .ReturnsAsync(true);

        return MockHelper.CreateMockedCacheService(dbMock);
    }

    /// <summary>
    /// Writes the test scenario status, HTTP status code, and serialized payload to xUnit test output.
    /// </summary>
    protected void LogTestResult(string scenario, IActionResult result, bool passed)
    {
        var objectResult = result as ObjectResult;
        var statusCode = objectResult?.StatusCode ?? (result as StatusCodeResult)?.StatusCode;
        var payloadJson = JsonSerializer.Serialize(
            objectResult?.Value,
            new JsonSerializerOptions { WriteIndented = true }
        );

        Output.WriteLine($"[{(passed ? "PASS" : "FAIL")}] {scenario}");
        Output.WriteLine($"StatusCode: {statusCode}");
        Output.WriteLine($"Content: {payloadJson}");
    }
}
