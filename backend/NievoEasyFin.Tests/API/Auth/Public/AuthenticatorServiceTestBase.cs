using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using NievoEasyFin.Application.Data.Context.Database;
using NievoEasyFin.Application.Configuration;
using NievoEasyFin.Application.Models;
using NievoEasyFin.Application.Services.Base.Authenticator;
using NievoEasyFin.Application.Services.Security;
using NievoEasyFin.Application.Infrastructure.Auth;
using NievoEasyFin.Application.Services.Cache;
using NievoEasyFin.Tests.Mocks.Helpers;
using WireMock.Server;
using Moq;
using StackExchange.Redis;
using Xunit.Abstractions;

namespace NievoEasyFin.Tests.API.Auth.Public;

[Collection("WireMock collection")]
public abstract class AuthenticatorServiceTestBase : IDisposable
{
    protected readonly CryptoPasswordService CryptoPasswordService;
    protected readonly JsonWebTokenService JsonWebTokenService;
    protected readonly WireMockServer WireMockServer;
    protected readonly ITestOutputHelper Output;

    static AuthenticatorServiceTestBase()
    {
        TestEnvironment.Setup();
    }

    protected AuthenticatorServiceTestBase(WireMockFixture fixture, ITestOutputHelper output)
    {
        CryptoPasswordService = new CryptoPasswordService();
        JsonWebTokenService = new JsonWebTokenService(new JsonWebTokenConfiguration());
        WireMockServer = fixture.Server;
        WireMockServer.Reset();
        Output = output;
    }

    public void Dispose()
    {
        WireMockServer.Reset();
    }

    protected AuthenticatorService CreateService(
        AuthOrigin origin,
        AuthReplica replica,
        AuthDbCacheService? cache = null,
        SmtpModel? smtp = null)
    {
        var userModel = new UserModel(origin, replica);
        var userProviderSsoModel = new UserProviderSsoModel(origin, replica);
        var ssoProviderAuth = new SSoProviderAuth(replica);
        var acceptTerms = new AcceptTermsModel(origin, replica);

        return new AuthenticatorService(
            CryptoPasswordService,
            cache ?? MockHelper.CreateMockedCacheService(new Mock<IDatabase>()),
            userModel,
            userProviderSsoModel,
            JsonWebTokenService,
            ssoProviderAuth,
            new SmtpProvider(),
            smtp ?? new SmtpModel(),
            acceptTerms
        );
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
