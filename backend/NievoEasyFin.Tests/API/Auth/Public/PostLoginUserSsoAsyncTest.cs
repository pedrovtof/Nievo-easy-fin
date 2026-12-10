using NievoEasyFin.Tests.Mocks.Helpers;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using NievoEasyFin.Application.Interfaces.Enum;
using NievoEasyFin.Application.Interfaces.Response;
using NievoEasyFin.Tests.Mocks.Database;
using NievoEasyFin.Tests.Mocks.Fakers;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using Xunit.Abstractions;
using NievoEasyFin.Tests.Build.Request;

namespace NievoEasyFin.Tests.API.Auth.Public;

public class PostLoginUserSsoAsyncTest : AuthenticatorServiceTestBase
{
    public PostLoginUserSsoAsyncTest(WireMockFixture fixture, ITestOutputHelper output)
        : base(fixture, output)
    {
    }

    #region Success
    [Fact(DisplayName = "PostLoginUserSsoAsync: When user exists, returns Ok with token")]
    public async Task PostLoginUserSsoAsync_WhenUserExists_ReturnsOkWithToken()
    {
        // Arrange
        Output.WriteLine("Arranging user SSO test.");
        var (origin, replica) = DbContextMockFactory.CreateSharedAuthContexts();

        var provider = SsoProviderEntityFaker.Create().Generate();
        provider.Id = 1;
        provider.Name = "google";
        provider.Active = true;
        origin.SsoProvider.Add(provider);
        await origin.SaveChangesAsync();

        var user = UserEntityFaker.Create().Generate();
        origin.Users.Add(user);
        await origin.SaveChangesAsync();

        var subId = "google-sub-123";
        var userSso = UserProviderSsoEntityFaker.Create().Generate();
        userSso.SsoProviderId = provider.Id;
        userSso.UserId = user.Id;
        userSso.Sub = subId;
        origin.UserProvider.Add(userSso);
        await origin.SaveChangesAsync();

        await DbContextMockFactory.SyncToAttachedDatabasesAsync(origin);

        var googleClientId = Environment.GetEnvironmentVariable("GOOGLE_ID_CLIENT") ?? "test-google-client-id";

        WireMockServer
            .Given(Request.Create().WithPath("/tokeninfo").UsingGet())
            .RespondWith(Response.Create().WithStatusCode(200).WithBodyAsJson(new { aud = googleClientId }));

        WireMockServer
            .Given(Request.Create().WithPath("/userinfo").UsingGet())
            .RespondWith(Response.Create().WithStatusCode(200).WithBodyAsJson(new
            {
                sub = subId,
                email = user.Email,
                name = user.Name
            }));

        var request = new PostLoginUserSsoRequestBuilder();
        request.Provider = "google";

        var service = CreateService(origin, replica);

        // Act
        Output.WriteLine("Executing PostLoginUserSsoAsync.");
        var result = await service.PostLoginUserSsoAsync(request);

        // Assert
        Output.WriteLine("Validating result.");
        if (result is BadRequestObjectResult badRequest)
        {
            LogTestResult(nameof(PostLoginUserSsoAsync_WhenUserExists_ReturnsOkWithToken), result, passed: false);
            var error = (ResponseApiError)badRequest.Value!;
            throw new Exception($"Login SSO failed with: {string.Join(", ", error.Messages)}");
        }
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var successResponse = okResult.Value.Should().BeOfType<ResponseApiSucess>().Subject;
        successResponse.Code.Should().Equal((int)EnumErrosApi.POSTLOGINUSERSSOASYNC_AUTHSERVICE_200_SUCCESS);
        LogTestResult(nameof(PostLoginUserSsoAsync_WhenUserExists_ReturnsOkWithToken), result, passed: true);
    }
    #endregion
}
