using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NievoEasyFin.Application.Interfaces.Request;
using NievoEasyFin.Application.Interfaces.Response;
using NievoEasyFin.Application.Interfaces.Services;
using NievoEasyFin.Application.Services.Security;

namespace NievoEasyFin.Core.Controllers.Public;

/// <summary>
/// Controller responsible for managing user.
/// </summary>
[ApiController]
[Route("api/public/v1/[controller]")]
public class UserController : Controller
{
    private readonly ICoreUserService _userService;

    private readonly JsonWebTokenService _jsonWebTokenService;

    public UserController(ICoreUserService userService, JsonWebTokenService jsonWebTokenService)
    {
        _userService = userService;
        _jsonWebTokenService = jsonWebTokenService;
    }

    /// <summary>
    /// Creates a new user bank account.
    /// </summary>
    /// <param name="authorization">Token JWT</param>
    /// <param name="request">PostUserBanksRequest</param>
    /// <returns>IActionResult</returns>
    [HttpPost("banks")]
    [Authorize]
    [ProducesResponseType(typeof(ResponseApiSucess), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> PostUserBanks([FromHeader] string authorization, [FromBody] PostUserBanksRequest request)
    {
        request.SetEmail(
            await _jsonWebTokenService.GetClaimValue(authorization, "email")
        );
        return await _userService.PostUserBanks(request);
    }

    /// <summary>
    /// Update user.
    /// </summary>
    /// <param name="authorization">Token JWT</param>
    /// <param name="request">PatchUserRequest</param>
    /// <returns>IActionResult</returns>
    [HttpPatch("")]
    [Authorize]
    [ProducesResponseType(typeof(ResponseApiSucess), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> PatchUser([FromHeader] string authorization, [FromBody] PatchUserRequest request)
    {
        request.SetEmail(
            await _jsonWebTokenService.GetClaimValue(authorization, "email")
        );
        return await _userService.PatchUser(request);
    }

    /// <summary>
    /// Get user bank accounts.
    /// </summary>
    /// <param name="authorization">Token JWT</param>
    /// <param name="request">GetUserBanksRequest</param>
    /// <returns>IActionResult</returns>
    [HttpGet("banks")]
    [Authorize]
    [ProducesResponseType(typeof(ResponseApiSucess), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetUserBanks([FromHeader] string authorization, [FromQuery] GetUserBanksRequest request)
    {
        request.SetEmail(
            await _jsonWebTokenService.GetClaimValue(authorization, "email")
        );
        return await _userService.GetUserBanks(request);
    }

    /// <summary>
    /// Get user card banks
    /// </summary>
    [HttpGet("bank-card")]
    [Authorize]
    [ProducesResponseType(typeof(ResponseApiSucess), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetUserCard([FromHeader] string authorization, [FromQuery] GetUserCardRequest request)
    {
        request.SetEmail(
           await _jsonWebTokenService.GetClaimValue(authorization, "email")
       );
        return await _userService.GetUserCard(request);
    }

    /// <summary>
    /// Create user card banks
    /// </summary>
    [HttpPost("bank-card")]
    [Authorize]
    [ProducesResponseType(typeof(ResponseApiSucess), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> PostUserCard([FromHeader] string authorization, [FromBody] PostUserCardRequest request)
    {
        request.SetEmail(
           await _jsonWebTokenService.GetClaimValue(authorization, "email")
       );
        return await _userService.PostUserCard(request);
    }

    /// <summary>
    /// Create an user goals
    /// </summary>
    [HttpPost("goal")]
    [Authorize]
    [ProducesResponseType(typeof(ResponseApiSucess), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> PostUserGoal([FromHeader] string authorization, [FromBody] PostUserGoalRequest request)
    {
        request.SetEmail(
           await _jsonWebTokenService.GetClaimValue(authorization, "email")
       );
        return await _userService.PostUserGoal(request);
    }

    /// <summary>
    /// Get user goals
    /// </summary>
    [HttpGet("goal")]
    [Authorize]
    [ProducesResponseType(typeof(ResponseApiSucess), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetUserGoal([FromHeader] string authorization, [FromQuery] GetUserGoalRequest request)
    {
        request.SetEmail(
           await _jsonWebTokenService.GetClaimValue(authorization, "email")
       );
        return await _userService.GetUserGoal(request);
    }

    /// <summary>
    /// Create an user category
    /// </summary>
    [HttpPost("category")]
    [Authorize]
    [ProducesResponseType(typeof(ResponseApiSucess), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> PostUserCategory([FromHeader] string authorization, [FromBody] PostUserCategoryRequest request)
    {
        request.SetEmail(
           await _jsonWebTokenService.GetClaimValue(authorization, "email")
       );
        return await _userService.PostUserCategory(request);
    }

    /// <summary>
    /// Get user category
    /// </summary>
    [HttpGet("category")]
    [Authorize]
    [ProducesResponseType(typeof(ResponseApiSucess), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetUserCategory([FromHeader] string authorization, [FromQuery] GetUserCategoryRequest request)
    {
        request.SetEmail(
           await _jsonWebTokenService.GetClaimValue(authorization, "email")
       );
        return await _userService.GetUserCategory(request);
    }

    /// <summary>
    /// Retrieves profile details for the authenticated user.
    /// </summary>
    /// <param name="authorization">Token JWT</param>
    /// <param name="request">GetUserDetailsRequest</param>
    /// <returns>IActionResult</returns>
    [HttpGet("details")]
    [Authorize]
    [ProducesResponseType(typeof(ResponseApiSucess), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetUserDetails([FromHeader] string authorization, [FromQuery] GetUserDetailsRequest request)
    {
        request.SetEmail(
           await _jsonWebTokenService.GetClaimValue(authorization, "email")
       );
        return await _userService.GetUserDetails(request);
    }

    /// <summary>
    /// Updates the nickname of an active user bank account.
    /// </summary>
    /// <param name="authorization">Token JWT</param>
    /// <param name="request">PutUserBanksRequest</param>
    /// <returns>IActionResult</returns>
    [HttpPut("banks")]
    [Authorize]
    [ProducesResponseType(typeof(ResponseApiSucess), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> PutUserBanks([FromHeader] string authorization, [FromBody] PutUserBanksRequest request)
    {
        request.SetEmail(
            await _jsonWebTokenService.GetClaimValue(authorization, "email")
        );
        return await _userService.PutUserBanks(request);
    }

    /// <summary>
    /// Updates the nickname and expiration date of an active user bank card.
    /// </summary>
    /// <param name="authorization">Token JWT</param>
    /// <param name="request">PutUserCardRequest</param>
    /// <returns>IActionResult</returns>
    [HttpPut("bank-card")]
    [Authorize]
    [ProducesResponseType(typeof(ResponseApiSucess), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> PutUserCard([FromHeader] string authorization, [FromBody] PutUserCardRequest request)
    {
        request.SetEmail(
            await _jsonWebTokenService.GetClaimValue(authorization, "email")
        );
        return await _userService.PutUserCard(request);
    }

    /// <summary>
    /// Partially updates an active financial goal for the authenticated user.
    /// </summary>
    /// <param name="authorization">Token JWT</param>
    /// <param name="request">PatchUserGoalRequest</param>
    /// <returns>IActionResult</returns>
    [HttpPatch("goal")]
    [Authorize]
    [ProducesResponseType(typeof(ResponseApiSucess), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> PatchUserGoal([FromHeader] string authorization, [FromBody] PatchUserGoalRequest request)
    {
        request.SetEmail(
            await _jsonWebTokenService.GetClaimValue(authorization, "email")
        );
        return await _userService.PatchUserGoal(request);
    }

    /// <summary>
    /// Partially updates an active category for the authenticated user.
    /// </summary>
    /// <param name="authorization">Token JWT</param>
    /// <param name="request">PatchUserCategoryRequest</param>
    /// <returns>IActionResult</returns>
    [HttpPatch("category")]
    [Authorize]
    [ProducesResponseType(typeof(ResponseApiSucess), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> PatchUserCategory([FromHeader] string authorization, [FromBody] PatchUserCategoryRequest request)
    {
        request.SetEmail(
            await _jsonWebTokenService.GetClaimValue(authorization, "email")
        );
        return await _userService.PatchUserCategory(request);
    }

    /// <summary>
    /// Removes an active user bank account by nickname, cascading inactivation to linked cards and cancelling related transactions.
    /// </summary>
    /// <param name="authorization">Token JWT</param>
    /// <param name="request">DeleteUserBanksRequest</param>
    /// <returns>IActionResult</returns>
    [HttpDelete("banks")]
    [Authorize]
    [ProducesResponseType(typeof(ResponseApiSucess), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteUserBanks([FromHeader] string authorization, [FromQuery] DeleteUserBanksRequest request)
    {
        request.SetEmail(
            await _jsonWebTokenService.GetClaimValue(authorization, "email")
        );
        return await _userService.DeleteUserBanks(request);
    }

    /// <summary>
    /// Removes an active user bank card by identifier and cancels related payment transactions.
    /// </summary>
    /// <param name="authorization">Token JWT</param>
    /// <param name="request">DeleteUserCardRequest</param>
    /// <returns>IActionResult</returns>
    [HttpDelete("bank-card")]
    [Authorize]
    [ProducesResponseType(typeof(ResponseApiSucess), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteUserCard([FromHeader] string authorization, [FromQuery] DeleteUserCardRequest request)
    {
        request.SetEmail(
            await _jsonWebTokenService.GetClaimValue(authorization, "email")
        );
        return await _userService.DeleteUserCard(request);
    }

    /// <summary>
    /// Removes an active financial goal for the authenticated user and cascades inactivation to linked categories and subcategories.
    /// </summary>
    /// <param name="authorization">Token JWT</param>
    /// <param name="request">DeleteUserGoalRequest</param>
    /// <returns>IActionResult</returns>
    [HttpDelete("goal")]
    [Authorize]
    [ProducesResponseType(typeof(ResponseApiSucess), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteUserGoal([FromHeader] string authorization, [FromQuery] DeleteUserGoalRequest request)
    {
        request.SetEmail(
            await _jsonWebTokenService.GetClaimValue(authorization, "email")
        );
        return await _userService.DeleteUserGoal(request);
    }

    /// <summary>
    /// Removes an active category for the authenticated user and cascades inactivation to all active descendant subcategories.
    /// </summary>
    /// <param name="authorization">Token JWT</param>
    /// <param name="request">DeleteUserCategoryRequest</param>
    /// <returns>IActionResult</returns>
    [HttpDelete("category")]
    [Authorize]
    [ProducesResponseType(typeof(ResponseApiSucess), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteUserCategory([FromHeader] string authorization, [FromQuery] DeleteUserCategoryRequest request)
    {
        request.SetEmail(
            await _jsonWebTokenService.GetClaimValue(authorization, "email")
        );
        return await _userService.DeleteUserCategory(request);
    }
}
