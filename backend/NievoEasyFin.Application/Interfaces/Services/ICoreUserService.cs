using Microsoft.AspNetCore.Mvc;
using NievoEasyFin.Application.Interfaces.Request;
namespace NievoEasyFin.Application.Interfaces.Services
{
    /// <summary>
    /// Interface for user services, handling user bank accounts, cards, goals, and categories.
    /// </summary>
    public interface ICoreUserService
    {
        /// <summary>
        /// Creates a new bank account for the authenticated user.
        /// </summary>
        /// <param name="request">PostUserBanksRequest</param>
        /// <returns>An <see cref="IActionResult"/> indicating the result of the user bank account creation.</returns>
        Task<IActionResult> PostUserBanks(PostUserBanksRequest request);

        /// <summary>
        /// Get list of user bank accounts
        /// </summary>
        /// <param name="request">GetUserBanksRequest</param>
        Task<IActionResult> GetUserBanks(GetUserBanksRequest request);

        /// <summary>
        /// Get list of card registred of the user
        /// </summary>
        Task<IActionResult> GetUserCard([FromQuery] GetUserCardRequest request);

        /// <summary>
        /// Create an user card
        /// </summary>
        Task<IActionResult> PostUserCard([FromBody] PostUserCardRequest request);

        /// <summary>
        /// Create an user goal
        /// </summary>
        Task<IActionResult> PostUserGoal([FromBody] PostUserGoalRequest request);

        /// <summary>
        /// Get user goal
        /// </summary>
        Task<IActionResult> GetUserGoal([FromBody] GetUserGoalRequest request);

        /// <summary>
        /// Create an user category
        /// </summary>
        Task<IActionResult> PostUserCategory([FromBody] PostUserCategoryRequest request);

        /// <summary>
        /// Get user category
        /// </summary>
        Task<IActionResult> GetUserCategory([FromBody] GetUserCategoryRequest request);

        /// <summary>
        /// Get user details
        /// </summary>
        Task<IActionResult> GetUserDetails([FromBody] GetUserDetailsRequest request);

        /// <summary>
        /// Update user details
        /// </summary>
        Task<IActionResult> PatchUser([FromBody] PatchUserRequest request);

        /// <summary>
        /// Updates the nickname of an active user bank account.
        /// </summary>
        /// <param name="request">PutUserBanksRequest</param>
        Task<IActionResult> PutUserBanks([FromBody] PutUserBanksRequest request);

        /// <summary>
        /// Updates the nickname and expiration date of an active user bank card.
        /// </summary>
        /// <param name="request">PutUserCardRequest</param>
        Task<IActionResult> PutUserCard([FromBody] PutUserCardRequest request);

        /// <summary>
        /// Partially updates an active user goal.
        /// </summary>
        /// <param name="request">PatchUserGoalRequest</param>
        Task<IActionResult> PatchUserGoal([FromBody] PatchUserGoalRequest request);

        /// <summary>
        /// Partially updates an active user category.
        /// </summary>
        /// <param name="request">PatchUserCategoryRequest</param>
        Task<IActionResult> PatchUserCategory([FromBody] PatchUserCategoryRequest request);

        /// <summary>
        /// Inactivates an active user bank account and cascades removal to linked cards and transactions.
        /// </summary>
        /// <param name="request">DeleteUserBanksRequest</param>
        Task<IActionResult> DeleteUserBanks([FromQuery] DeleteUserBanksRequest request);

        /// <summary>
        /// Inactivates an active user bank card and cancels linked payment transactions.
        /// </summary>
        /// <param name="request">DeleteUserCardRequest</param>
        Task<IActionResult> DeleteUserCard([FromQuery] DeleteUserCardRequest request);

        /// <summary>
        /// Inactivates an active user financial goal and cascades inactivation to linked categories and subcategories.
        /// </summary>
        /// <param name="request">DeleteUserGoalRequest</param>
        Task<IActionResult> DeleteUserGoal([FromQuery] DeleteUserGoalRequest request);

        /// <summary>
        /// Inactivates an active user category and cascades inactivation to all active descendant subcategories.
        /// </summary>
        /// <param name="request">DeleteUserCategoryRequest</param>
        Task<IActionResult> DeleteUserCategory([FromQuery] DeleteUserCategoryRequest request);
    }
}