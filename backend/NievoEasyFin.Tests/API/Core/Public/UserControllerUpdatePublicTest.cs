using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using NievoEasyFin.Application.Interfaces.Enum;
using NievoEasyFin.Application.Interfaces.Request;
using NievoEasyFin.Application.Interfaces.Response;
using NievoEasyFin.Tests.Build.Request;
using NSubstitute;
using Xunit.Abstractions;

namespace NievoEasyFin.Tests.API.Core.Public;

/// <summary>
/// Unit tests for update endpoints (PutUserBanks, PutUserCard, PatchUserGoal, PatchUserCategory) on <see cref="NievoEasyFin.Core.Controllers.Public.UserController"/>.
/// </summary>
public class UserControllerUpdatePublicTest : AccountsTestBase
{
    public UserControllerUpdatePublicTest(ITestOutputHelper output) : base(output) { }

    /// <summary>
    /// Builds an unsigned JWT containing an email claim for testing controller claim extraction.
    /// </summary>
    private static string BuildJwtWithEmail(string email)
    {
        var token = new JwtSecurityToken(claims: new[] { new Claim("email", email) });
        return $"Bearer {new JwtSecurityTokenHandler().WriteToken(token)}";
    }

    #region PutUserBanks

    [Fact(DisplayName = "PutUserBanks extracts JWT email claim, delegates to ICoreUserService, and returns Ok")]
    public async Task PutUserBanks_ValidRequest_ExtractsEmailAndReturnsOk()
    {
        // Arrange
        var expectedPayload = new PutUserBanksResponse(EnumErrosApi.PUTUSERBANKSASYNC_CORESERVICE_200_UPDATED);
        var expectedResult = BuildOk(expectedPayload);
        MockService.PutUserBanks(Arg.Any<PutUserBanksRequest>())
            .Returns(Task.FromResult<IActionResult>(expectedResult));

        var request = new PutUserBanksRequestBuilder().WithEmail("");
        var jwt = BuildJwtWithEmail("bankuser@nievo.com");

        // Act
        var result = await Controller.PutUserBanks(jwt, request);

        // Assert
        result.Should().BeSameAs(expectedResult);
        request.GetEmail().Should().Be("bankuser@nievo.com");
        await MockService.Received(1).PutUserBanks(request);
        LogTestResult(nameof(PutUserBanks_ValidRequest_ExtractsEmailAndReturnsOk), result, passed: true);
    }

    [Fact(DisplayName = "PutUserBanks forwards BadRequest from service")]
    public async Task PutUserBanks_ValidationError_ForwardsBadRequest()
    {
        // Arrange
        var expectedResult = BuildBadRequest(EnumErrosApi.PUTUSERBANKSASYNC_CORESERVICE_400_EMPTY_NICKNAME);
        MockService.PutUserBanks(Arg.Any<PutUserBanksRequest>())
            .Returns(Task.FromResult<IActionResult>(expectedResult));

        var request = new PutUserBanksRequestBuilder();

        // Act
        var result = await Controller.PutUserBanks("fake-token", request);

        // Assert
        result.Should().BeSameAs(expectedResult);
        await MockService.Received(1).PutUserBanks(request);
        LogTestResult(nameof(PutUserBanks_ValidationError_ForwardsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "PutUserBanks forwards NotFound from service")]
    public async Task PutUserBanks_NotFound_ForwardsNotFound()
    {
        // Arrange
        var expectedResult = BuildNotFound(EnumErrosApi.PUTUSERBANKSASYNC_CORESERVICE_404_USER_BANK_NOT_FOUND);
        MockService.PutUserBanks(Arg.Any<PutUserBanksRequest>())
            .Returns(Task.FromResult<IActionResult>(expectedResult));

        var request = new PutUserBanksRequestBuilder();

        // Act
        var result = await Controller.PutUserBanks("fake-token", request);

        // Assert
        result.Should().BeSameAs(expectedResult);
        await MockService.Received(1).PutUserBanks(request);
        LogTestResult(nameof(PutUserBanks_NotFound_ForwardsNotFound), result, passed: true);
    }

    #endregion

    #region PutUserCard

    [Fact(DisplayName = "PutUserCard extracts JWT email claim, delegates to ICoreUserService, and returns Ok")]
    public async Task PutUserCard_ValidRequest_ExtractsEmailAndReturnsOk()
    {
        // Arrange
        var expectedPayload = new PutUserCardResponse(EnumErrosApi.PUTUSERCARDASYNC_CORESERVICE_200_UPDATED);
        var expectedResult = BuildOk(expectedPayload);
        MockService.PutUserCard(Arg.Any<PutUserCardRequest>())
            .Returns(Task.FromResult<IActionResult>(expectedResult));

        var request = new PutUserCardRequestBuilder().WithEmail("");
        var jwt = BuildJwtWithEmail("carduser@nievo.com");

        // Act
        var result = await Controller.PutUserCard(jwt, request);

        // Assert
        result.Should().BeSameAs(expectedResult);
        request.GetEmail().Should().Be("carduser@nievo.com");
        await MockService.Received(1).PutUserCard(request);
        LogTestResult(nameof(PutUserCard_ValidRequest_ExtractsEmailAndReturnsOk), result, passed: true);
    }

    [Fact(DisplayName = "PutUserCard forwards NotFound from service")]
    public async Task PutUserCard_NotFound_ForwardsNotFound()
    {
        // Arrange
        var expectedResult = BuildNotFound(EnumErrosApi.PUTUSERCARDASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND);
        MockService.PutUserCard(Arg.Any<PutUserCardRequest>())
            .Returns(Task.FromResult<IActionResult>(expectedResult));

        var request = new PutUserCardRequestBuilder();

        // Act
        var result = await Controller.PutUserCard("fake-token", request);

        // Assert
        result.Should().BeSameAs(expectedResult);
        await MockService.Received(1).PutUserCard(request);
        LogTestResult(nameof(PutUserCard_NotFound_ForwardsNotFound), result, passed: true);
    }

    #endregion

    #region PatchUserGoal

    [Fact(DisplayName = "PatchUserGoal extracts JWT email claim, delegates to ICoreUserService, and returns Ok")]
    public async Task PatchUserGoal_ValidRequest_ExtractsEmailAndReturnsOk()
    {
        // Arrange
        var expectedPayload = new PatchUserGoalResponse(EnumErrosApi.PATCHUSERGOALASYNC_CORESERVICE_200_UPDATED);
        var expectedResult = BuildOk(expectedPayload);
        MockService.PatchUserGoal(Arg.Any<PatchUserGoalRequest>())
            .Returns(Task.FromResult<IActionResult>(expectedResult));

        var request = new PatchUserGoalRequestBuilder().WithEmail("");
        var jwt = BuildJwtWithEmail("goaluser@nievo.com");

        // Act
        var result = await Controller.PatchUserGoal(jwt, request);

        // Assert
        result.Should().BeSameAs(expectedResult);
        request.GetEmail().Should().Be("goaluser@nievo.com");
        await MockService.Received(1).PatchUserGoal(request);
        LogTestResult(nameof(PatchUserGoal_ValidRequest_ExtractsEmailAndReturnsOk), result, passed: true);
    }

    [Fact(DisplayName = "PatchUserGoal forwards BadRequest from service")]
    public async Task PatchUserGoal_ValidationError_ForwardsBadRequest()
    {
        // Arrange
        var expectedResult = BuildBadRequest(EnumErrosApi.PATCHUSERGOALASYNC_CORESERVICE_400_NO_FIELDS_TO_UPDATE);
        MockService.PatchUserGoal(Arg.Any<PatchUserGoalRequest>())
            .Returns(Task.FromResult<IActionResult>(expectedResult));

        var request = new PatchUserGoalRequestBuilder();

        // Act
        var result = await Controller.PatchUserGoal("fake-token", request);

        // Assert
        result.Should().BeSameAs(expectedResult);
        await MockService.Received(1).PatchUserGoal(request);
        LogTestResult(nameof(PatchUserGoal_ValidationError_ForwardsBadRequest), result, passed: true);
    }

    #endregion

    #region PatchUserCategory

    [Fact(DisplayName = "PatchUserCategory extracts JWT email claim, delegates to ICoreUserService, and returns Ok")]
    public async Task PatchUserCategory_ValidRequest_ExtractsEmailAndReturnsOk()
    {
        // Arrange
        var expectedPayload = new PatchUserCategoryResponse(EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_200_UPDATED);
        var expectedResult = BuildOk(expectedPayload);
        MockService.PatchUserCategory(Arg.Any<PatchUserCategoryRequest>())
            .Returns(Task.FromResult<IActionResult>(expectedResult));

        var request = new PatchUserCategoryRequestBuilder().WithEmail("");
        var jwt = BuildJwtWithEmail("categoryuser@nievo.com");

        // Act
        var result = await Controller.PatchUserCategory(jwt, request);

        // Assert
        result.Should().BeSameAs(expectedResult);
        request.GetEmail().Should().Be("categoryuser@nievo.com");
        await MockService.Received(1).PatchUserCategory(request);
        LogTestResult(nameof(PatchUserCategory_ValidRequest_ExtractsEmailAndReturnsOk), result, passed: true);
    }

    [Fact(DisplayName = "PatchUserCategory forwards BadRequest from service")]
    public async Task PatchUserCategory_ValidationError_ForwardsBadRequest()
    {
        // Arrange
        var expectedResult = BuildBadRequest(EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_400_CATEGORY_ONLY_CAN_HAVE_ONE_GOAL_OR_PARENT);
        MockService.PatchUserCategory(Arg.Any<PatchUserCategoryRequest>())
            .Returns(Task.FromResult<IActionResult>(expectedResult));

        var request = new PatchUserCategoryRequestBuilder();

        // Act
        var result = await Controller.PatchUserCategory("fake-token", request);

        // Assert
        result.Should().BeSameAs(expectedResult);
        await MockService.Received(1).PatchUserCategory(request);
        LogTestResult(nameof(PatchUserCategory_ValidationError_ForwardsBadRequest), result, passed: true);
    }

    #endregion
}
