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
/// Unit tests for removal endpoints (DeleteUserBanks, DeleteUserCard, DeleteUserGoal, DeleteUserCategory) on <see cref="NievoEasyFin.Core.Controllers.Public.UserController"/>.
/// </summary>
public class UserControllerDeletePublicTest : AccountsTestBase
{
    public UserControllerDeletePublicTest(ITestOutputHelper output) : base(output) { }

    /// <summary>
    /// Builds an unsigned JWT containing an email claim for testing controller claim extraction.
    /// </summary>
    private static string BuildJwtWithEmail(string email)
    {
        var token = new JwtSecurityToken(claims: new[] { new Claim("email", email) });
        return $"Bearer {new JwtSecurityTokenHandler().WriteToken(token)}";
    }

    #region DeleteUserBanks

    [Fact(DisplayName = "DeleteUserBanks extracts JWT email claim, delegates to ICoreUserService, and returns Ok")]
    public async Task DeleteUserBanks_ValidRequest_ExtractsEmailAndReturnsOk()
    {
        // Arrange
        var expectedPayload = new DeleteUserBanksResponse(EnumErrosApi.DELETEUSERBANKSASYNC_CORESERVICE_200_DELETED);
        var expectedResult = BuildOk(expectedPayload);
        MockService.DeleteUserBanks(Arg.Any<DeleteUserBanksRequest>())
            .Returns(Task.FromResult<IActionResult>(expectedResult));

        var request = new DeleteUserBanksRequestBuilder().WithEmail("");
        var jwt = BuildJwtWithEmail("bankdelete@nievo.com");

        // Act
        var result = await Controller.DeleteUserBanks(jwt, request);

        // Assert
        result.Should().BeSameAs(expectedResult);
        request.GetEmail().Should().Be("bankdelete@nievo.com");
        await MockService.Received(1).DeleteUserBanks(request);
        LogTestResult(nameof(DeleteUserBanks_ValidRequest_ExtractsEmailAndReturnsOk), result, passed: true);
    }

    [Fact(DisplayName = "DeleteUserBanks forwards BadRequest from service")]
    public async Task DeleteUserBanks_ValidationError_ForwardsBadRequest()
    {
        // Arrange
        var expectedResult = BuildBadRequest(EnumErrosApi.DELETEUSERBANKSASYNC_CORESERVICE_400_EMPTY_BANK_NAME);
        MockService.DeleteUserBanks(Arg.Any<DeleteUserBanksRequest>())
            .Returns(Task.FromResult<IActionResult>(expectedResult));

        var request = new DeleteUserBanksRequestBuilder().WithBankName("");

        // Act
        var result = await Controller.DeleteUserBanks("fake-token", request);

        // Assert
        result.Should().BeSameAs(expectedResult);
        await MockService.Received(1).DeleteUserBanks(request);
        LogTestResult(nameof(DeleteUserBanks_ValidationError_ForwardsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "DeleteUserBanks forwards NotFound from service")]
    public async Task DeleteUserBanks_NotFound_ForwardsNotFound()
    {
        // Arrange
        var expectedResult = BuildNotFound(EnumErrosApi.DELETEUSERBANKSASYNC_CORESERVICE_404_USER_BANK_NOT_FOUND);
        MockService.DeleteUserBanks(Arg.Any<DeleteUserBanksRequest>())
            .Returns(Task.FromResult<IActionResult>(expectedResult));

        var request = new DeleteUserBanksRequestBuilder();

        // Act
        var result = await Controller.DeleteUserBanks("fake-token", request);

        // Assert
        result.Should().BeSameAs(expectedResult);
        await MockService.Received(1).DeleteUserBanks(request);
        LogTestResult(nameof(DeleteUserBanks_NotFound_ForwardsNotFound), result, passed: true);
    }

    #endregion

    #region DeleteUserCard

    [Fact(DisplayName = "DeleteUserCard extracts JWT email claim, delegates to ICoreUserService, and returns Ok")]
    public async Task DeleteUserCard_ValidRequest_ExtractsEmailAndReturnsOk()
    {
        // Arrange
        var expectedPayload = new DeleteUserCardResponse(EnumErrosApi.DELETEUSERCARDASYNC_CORESERVICE_200_DELETED);
        var expectedResult = BuildOk(expectedPayload);
        MockService.DeleteUserCard(Arg.Any<DeleteUserCardRequest>())
            .Returns(Task.FromResult<IActionResult>(expectedResult));

        var request = new DeleteUserCardRequestBuilder().WithEmail("");
        var jwt = BuildJwtWithEmail("carddelete@nievo.com");

        // Act
        var result = await Controller.DeleteUserCard(jwt, request);

        // Assert
        result.Should().BeSameAs(expectedResult);
        request.GetEmail().Should().Be("carddelete@nievo.com");
        await MockService.Received(1).DeleteUserCard(request);
        LogTestResult(nameof(DeleteUserCard_ValidRequest_ExtractsEmailAndReturnsOk), result, passed: true);
    }

    [Fact(DisplayName = "DeleteUserCard forwards BadRequest from service")]
    public async Task DeleteUserCard_ValidationError_ForwardsBadRequest()
    {
        // Arrange
        var expectedResult = BuildBadRequest(EnumErrosApi.DELETEUSERCARDASYNC_CORESERVICE_400_INVALID_ID);
        MockService.DeleteUserCard(Arg.Any<DeleteUserCardRequest>())
            .Returns(Task.FromResult<IActionResult>(expectedResult));

        var request = new DeleteUserCardRequestBuilder().WithUserBankCardId(0);

        // Act
        var result = await Controller.DeleteUserCard("fake-token", request);

        // Assert
        result.Should().BeSameAs(expectedResult);
        await MockService.Received(1).DeleteUserCard(request);
        LogTestResult(nameof(DeleteUserCard_ValidationError_ForwardsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "DeleteUserCard forwards NotFound from service")]
    public async Task DeleteUserCard_NotFound_ForwardsNotFound()
    {
        // Arrange
        var expectedResult = BuildNotFound(EnumErrosApi.DELETEUSERCARDASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND);
        MockService.DeleteUserCard(Arg.Any<DeleteUserCardRequest>())
            .Returns(Task.FromResult<IActionResult>(expectedResult));

        var request = new DeleteUserCardRequestBuilder();

        // Act
        var result = await Controller.DeleteUserCard("fake-token", request);

        // Assert
        result.Should().BeSameAs(expectedResult);
        await MockService.Received(1).DeleteUserCard(request);
        LogTestResult(nameof(DeleteUserCard_NotFound_ForwardsNotFound), result, passed: true);
    }

    #endregion

    #region DeleteUserGoal

    [Fact(DisplayName = "DeleteUserGoal extracts JWT email claim, delegates to ICoreUserService, and returns Ok")]
    public async Task DeleteUserGoal_ValidRequest_ExtractsEmailAndReturnsOk()
    {
        // Arrange
        var expectedPayload = new DeleteUserGoalResponse(EnumErrosApi.DELETEUSERGOALASYNC_CORESERVICE_200_DELETED);
        var expectedResult = BuildOk(expectedPayload);
        MockService.DeleteUserGoal(Arg.Any<DeleteUserGoalRequest>())
            .Returns(Task.FromResult<IActionResult>(expectedResult));

        var request = new DeleteUserGoalRequestBuilder().WithEmail("");
        var jwt = BuildJwtWithEmail("goaldelete@nievo.com");

        // Act
        var result = await Controller.DeleteUserGoal(jwt, request);

        // Assert
        result.Should().BeSameAs(expectedResult);
        request.GetEmail().Should().Be("goaldelete@nievo.com");
        await MockService.Received(1).DeleteUserGoal(request);
        LogTestResult(nameof(DeleteUserGoal_ValidRequest_ExtractsEmailAndReturnsOk), result, passed: true);
    }

    [Fact(DisplayName = "DeleteUserGoal forwards BadRequest from service")]
    public async Task DeleteUserGoal_ValidationError_ForwardsBadRequest()
    {
        // Arrange
        var expectedResult = BuildBadRequest(EnumErrosApi.DELETEUSERGOALASYNC_CORESERVICE_400_INVALID_ID);
        MockService.DeleteUserGoal(Arg.Any<DeleteUserGoalRequest>())
            .Returns(Task.FromResult<IActionResult>(expectedResult));

        var request = new DeleteUserGoalRequestBuilder().WithId(0);

        // Act
        var result = await Controller.DeleteUserGoal("fake-token", request);

        // Assert
        result.Should().BeSameAs(expectedResult);
        await MockService.Received(1).DeleteUserGoal(request);
        LogTestResult(nameof(DeleteUserGoal_ValidationError_ForwardsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "DeleteUserGoal forwards NotFound from service")]
    public async Task DeleteUserGoal_NotFound_ForwardsNotFound()
    {
        // Arrange
        var expectedResult = BuildNotFound(EnumErrosApi.DELETEUSERGOALASYNC_CORESERVICE_404_GOAL_NOT_FOUND);
        MockService.DeleteUserGoal(Arg.Any<DeleteUserGoalRequest>())
            .Returns(Task.FromResult<IActionResult>(expectedResult));

        var request = new DeleteUserGoalRequestBuilder();

        // Act
        var result = await Controller.DeleteUserGoal("fake-token", request);

        // Assert
        result.Should().BeSameAs(expectedResult);
        await MockService.Received(1).DeleteUserGoal(request);
        LogTestResult(nameof(DeleteUserGoal_NotFound_ForwardsNotFound), result, passed: true);
    }

    #endregion

    #region DeleteUserCategory

    [Fact(DisplayName = "DeleteUserCategory extracts JWT email claim, delegates to ICoreUserService, and returns Ok")]
    public async Task DeleteUserCategory_ValidRequest_ExtractsEmailAndReturnsOk()
    {
        // Arrange
        var expectedPayload = new DeleteUserCategoryResponse(EnumErrosApi.DELETEUSERCATEGORYASYNC_CORESERVICE_200_DELETED);
        var expectedResult = BuildOk(expectedPayload);
        MockService.DeleteUserCategory(Arg.Any<DeleteUserCategoryRequest>())
            .Returns(Task.FromResult<IActionResult>(expectedResult));

        var request = new DeleteUserCategoryRequestBuilder().WithEmail("");
        var jwt = BuildJwtWithEmail("categorydelete@nievo.com");

        // Act
        var result = await Controller.DeleteUserCategory(jwt, request);

        // Assert
        result.Should().BeSameAs(expectedResult);
        request.GetEmail().Should().Be("categorydelete@nievo.com");
        await MockService.Received(1).DeleteUserCategory(request);
        LogTestResult(nameof(DeleteUserCategory_ValidRequest_ExtractsEmailAndReturnsOk), result, passed: true);
    }

    [Fact(DisplayName = "DeleteUserCategory forwards BadRequest from service")]
    public async Task DeleteUserCategory_ValidationError_ForwardsBadRequest()
    {
        // Arrange
        var expectedResult = BuildBadRequest(EnumErrosApi.DELETEUSERCATEGORYASYNC_CORESERVICE_400_INVALID_ID);
        MockService.DeleteUserCategory(Arg.Any<DeleteUserCategoryRequest>())
            .Returns(Task.FromResult<IActionResult>(expectedResult));

        var request = new DeleteUserCategoryRequestBuilder().WithId(0);

        // Act
        var result = await Controller.DeleteUserCategory("fake-token", request);

        // Assert
        result.Should().BeSameAs(expectedResult);
        await MockService.Received(1).DeleteUserCategory(request);
        LogTestResult(nameof(DeleteUserCategory_ValidationError_ForwardsBadRequest), result, passed: true);
    }

    [Fact(DisplayName = "DeleteUserCategory forwards NotFound from service")]
    public async Task DeleteUserCategory_NotFound_ForwardsNotFound()
    {
        // Arrange
        var expectedResult = BuildNotFound(EnumErrosApi.DELETEUSERCATEGORYASYNC_CORESERVICE_404_CATEGORY_NOT_FOUND);
        MockService.DeleteUserCategory(Arg.Any<DeleteUserCategoryRequest>())
            .Returns(Task.FromResult<IActionResult>(expectedResult));

        var request = new DeleteUserCategoryRequestBuilder();

        // Act
        var result = await Controller.DeleteUserCategory("fake-token", request);

        // Assert
        result.Should().BeSameAs(expectedResult);
        await MockService.Received(1).DeleteUserCategory(request);
        LogTestResult(nameof(DeleteUserCategory_NotFound_ForwardsNotFound), result, passed: true);
    }

    #endregion
}
