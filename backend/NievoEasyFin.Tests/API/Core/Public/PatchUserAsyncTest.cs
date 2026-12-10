using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using NievoEasyFin.Application.Extensions.Enum;
using NievoEasyFin.Application.Interfaces.Enum;
using NievoEasyFin.Application.Interfaces.Request;
using NievoEasyFin.Application.Interfaces.Response;
using NievoEasyFin.Tests.Build.Request;
using NSubstitute;
using Xunit.Abstractions;

namespace NievoEasyFin.Tests.API.Core.Public;

/// <summary>
/// Unit tests for the PATCH user endpoint (<c>PATCH /api/public/v1/User</c>) of <see cref="NievoEasyFin.Core.Controllers.Public.UserController"/>.
/// </summary>
public class PatchUserAsyncTest : AccountsTestBase
{
    /// <summary>
    /// Initializes a new instance of <see cref="PatchUserAsyncTest"/>.
    /// </summary>
    /// <param name="output">Test output helper.</param>
    public PatchUserAsyncTest(ITestOutputHelper output) : base(output) { }

    #region Success

    /// <summary>
    /// Verifies that PatchUser returns 200 OK when the request is valid.
    /// </summary>
    [Fact(DisplayName = "PatchUser with valid request returns Ok")]
    public async Task PatchUserAsync_ValidRequest_ReturnsOk()
    {
        // Arrange
        var okResult = BuildOk(EnumErrosApi.PATCHUSERASYNC_CORESERVICE_200_UPDATED.GetDescription(), EnumErrosApi.PATCHUSERASYNC_CORESERVICE_200_UPDATED);

        MockService.PatchUser(Arg.Any<PatchUserRequest>())
                   .Returns(Task.FromResult<IActionResult>(okResult));

        var fakeToken = "fake-token";

        // Act
        var request = new PatchUserRequestBuilder();
        var result = await Controller.PatchUser(fakeToken, request);

        // Assert
        var objectResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var apiSuccess = objectResult.Value.Should().BeOfType<ResponseApiSucess>().Subject;
        apiSuccess.Data.Should().Be(EnumErrosApi.PATCHUSERASYNC_CORESERVICE_200_UPDATED.GetDescription());
        apiSuccess.Code.Should().Equal((int)EnumErrosApi.PATCHUSERASYNC_CORESERVICE_200_UPDATED);
        LogTestResult(nameof(PatchUserAsync_ValidRequest_ReturnsOk), result, passed: true);
    }

    #endregion

    #region Error Scenarios

    public static IEnumerable<object[]> BadRequestErrors => new List<object[]>
    {
        new object[] { EnumErrosApi.PATCHUSERASYNC_CORESERVICE_400_FULLNAME_NULL_OR_EMPTY, "Empty full name" },
        new object[] { EnumErrosApi.PATCHUSERASYNC_CORESERVICE_400_PHONE_INVALID, "Invalid phone length" },
        new object[] { EnumErrosApi.PATCHUSERASYNC_CORESERVICE_400_BUDGET_NULL, "Null budget alert" },
    };

    /// <summary>
    /// Verifies that PatchUser returns 400 BadRequest when validation errors occur.
    /// </summary>
    [Theory(DisplayName = "PatchUser returns BadRequest for validation error scenarios")]
    [MemberData(nameof(BadRequestErrors))]
    public async Task PatchUserAsync_ErrorScenario_ReturnsBadRequest(EnumErrosApi enumError, string scenario)
    {
        // Arrange
        var badRequestResult = BuildBadRequest(enumError);

        MockService.PatchUser(Arg.Any<PatchUserRequest>())
                   .Returns(Task.FromResult<IActionResult>(badRequestResult));

        var fakeToken = "fake-token";

        // Act
        var request = new PatchUserRequestBuilder();
        var result = await Controller.PatchUser(fakeToken, request);

        // Assert
        var objectResult = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var responseValue = objectResult.Value.Should().BeOfType<ResponseApiError>().Subject;

        responseValue.Messages.Should().Contain(enumError.GetDescription());
        responseValue.Errors.Should().Be(1);
        responseValue.Code.Should().Equal((int)enumError);
        LogTestResult($"{nameof(PatchUserAsync_ErrorScenario_ReturnsBadRequest)} ({scenario} / {enumError})", result, passed: true);
    }

    /// <summary>
    /// Verifies that PatchUser returns 404 NotFound when the user is not found.
    /// </summary>
    [Fact(DisplayName = "PatchUser when user not found returns NotFound")]
    public async Task PatchUserAsync_UserNotFound_ReturnsNotFound()
    {
        // Arrange
        var notFoundResult = BuildNotFound(EnumErrosApi.PATCHUSERASYNC_CORESERVICE_404_USER_NOT_FOUND);

        MockService.PatchUser(Arg.Any<PatchUserRequest>())
                   .Returns(Task.FromResult<IActionResult>(notFoundResult));

        var fakeToken = "fake-token";

        // Act
        var request = new PatchUserRequestBuilder();
        var result = await Controller.PatchUser(fakeToken, request);

        // Assert
        var objectResult = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var responseValue = objectResult.Value.Should().BeOfType<ResponseApiError>().Subject;

        responseValue.Messages.Should().Contain(EnumErrosApi.PATCHUSERASYNC_CORESERVICE_404_USER_NOT_FOUND.GetDescription());
        responseValue.Errors.Should().Be(1);
        responseValue.Code.Should().Equal((int)EnumErrosApi.PATCHUSERASYNC_CORESERVICE_404_USER_NOT_FOUND);
        LogTestResult(nameof(PatchUserAsync_UserNotFound_ReturnsNotFound), result, passed: true);
    }

    #endregion

    #region Service Delegation

    /// <summary>
    /// Verifies that PatchUser delegates the call to ICoreUserService exactly once.
    /// </summary>
    [Fact(DisplayName = "PatchUser delegates call to service exactly once")]
    public async Task PatchUserAsync_WhenCalled_DelegatesToService()
    {
        // Arrange
        var okResult = BuildOk(new { });

        MockService.PatchUser(Arg.Any<PatchUserRequest>())
                   .Returns(Task.FromResult<IActionResult>(okResult));

        var fakeToken = "fake-token";

        // Act
        var request = new PatchUserRequestBuilder();
        await Controller.PatchUser(fakeToken, request);

        // Assert
        await MockService.Received(1).PatchUser(Arg.Any<PatchUserRequest>());
        Output.WriteLine("\n Validated that service was called once. \n");
    }

    #endregion
}
