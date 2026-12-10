using Microsoft.AspNetCore.Mvc;
using NievoEasyFin.Application.Data.Entities;
using NievoEasyFin.Application.Data.Views;
using NievoEasyFin.Application.Extensions.Enum;
using NievoEasyFin.Application.Interfaces.Enum;
using NievoEasyFin.Application.Interfaces.Request;
using NievoEasyFin.Application.Interfaces.Response;
using NievoEasyFin.Application.Interfaces.Services;
using NievoEasyFin.Application.Interfaces.Validator;
using NievoEasyFin.Application.Models;
using NievoEasyFin.Application.Services.Cache;

namespace NievoEasyFin.Application.Services.Base;

/// <summary>
/// Service responsible for user operations, including user bank accounts, cards, goals, and categories.
/// </summary>
public class CoreUserService : Controller, ICoreUserService
{
    private readonly UserModel _userModel;
    private readonly UserBankModel _userBankModel;
    private readonly UserBankCardModel _userBankCardModel;
    private readonly GoalModel _goalModel;
    private readonly CategoryModel _categoryModel;
    private readonly BankModel _bankModel;
    private readonly AuthDbCacheService _authDbCacheService;
    private readonly BankCardModel _bankCardModel;
    private readonly TransactionModel _transactionModel;

    /// <summary>
    /// Initializes a new instance of <see cref="CoreUserService"/> with required models and cache services.
    /// </summary>
    public CoreUserService(
        UserModel userModel,
        UserBankModel userBankModel,
        UserBankCardModel userBankCardModel,
        GoalModel goalModel,
        CategoryModel categoryModel,
        BankModel bankModel,
        AuthDbCacheService authDbCacheService,
        BankCardModel bankCardModel,
        TransactionModel transactionModel)
    {
        _userModel = userModel;
        _userBankModel = userBankModel;
        _userBankCardModel = userBankCardModel;
        _goalModel = goalModel;
        _categoryModel = categoryModel;
        _bankModel = bankModel;
        _authDbCacheService = authDbCacheService;
        _bankCardModel = bankCardModel;
        _transactionModel = transactionModel;
    }

    /// <summary>
    /// Search the entity bank in the redis or database
    /// may create a value in redis 
    /// </summary>
    /// <param name="name">Bank name</param>
    /// <param name="bankType">Bank type</param>
    /// <returns>BankEntity</returns>
    private async Task<BankEntity> GetBankByNameAndTypeAsync(string name, int bankType)
    {
        var resultCache = await _authDbCacheService.GetBankByNameAndTypeAsync(name, bankType);
        if (resultCache != null)
            return resultCache;

        var resultDatabase = await _bankModel.GetBankByNameAndTypeAsync(name, bankType);
        if (resultDatabase != null)
            await _authDbCacheService.CreateBankAsync(resultDatabase);

        return resultDatabase;
    }

    /// <summary>
    /// Create a link between User and a Bank
    /// </summary>
    /// <param name="request">PostUserBanksRequest</param>
    /// <returns>IActionResult</returns>
    public async Task<IActionResult> PostUserBanks(PostUserBanksRequest request)
    {
        var validatorResult = await new PostUserBanksValidatorAsync().ValidateAsync(request);
        if (!validatorResult.IsValid)
            return BadRequest(
               new ResponseApiError(validatorResult.Errors.Select(x => x.ErrorMessage).ToList())
           );

        var user = await _userModel.GetUserByEmailAsync(request.GetEmail());
        if (user == null)
            return NotFound(new ResponseApiError(
                new List<string>() { EnumErrosApi.POSTUSERBANKSASYNC_CORESERVICE_404_USER_NOT_FOUND.GetDescription() }
            ));

        var bank = await GetBankByNameAndTypeAsync(request.BankName, (int)request.BankType);
        if (bank == null)
            return NotFound(new ResponseApiError(
                new List<string>() { EnumErrosApi.POSTUSERBANKSASYNC_CORESERVICE_400_BANK_NOT_FOUND.GetDescription() }
            ));

        var userBank = await _userBankModel.GetUserBankByUserAndBankAsync(user.Id, bank.Id);
        if (userBank != null)
            return BadRequest(new ResponseApiError(
                new List<string>() { EnumErrosApi.POSTUSERBANKSASYNC_CORESERVICE_400_ALREADY_EXISTS_USER_BANK.GetDescription() }
            ));

        UserBankEntity newUserBank = await _userBankModel.CreateUserBankAsync(user.Id, request.NickName, bank.Id);

        return Ok(
            new ResponseApiSucess(EnumErrosApi.POSTUSERBANKSASYNC_CORESERVICE_200_CREATED.GetDescription())
        );
    }

    /// <summary>
    /// Get user bank accounts.
    /// </summary>
    /// <param name="request">GetUserBanksRequest</param>
    /// <returns>IActionResult</returns>
    public async Task<IActionResult> GetUserBanks(GetUserBanksRequest request)
    {
        var validatorResult = await new GetUserBanksValidatorAsync().ValidateAsync(request);
        if (!validatorResult.IsValid)
            return BadRequest(
               new ResponseApiError(validatorResult.Errors.Select(x => x.ErrorMessage).ToList())
           );

        var user = await _userModel.GetUserByEmailAsync(request.GetEmail());
        if (user == null)
            return NotFound(new ResponseApiError(
                new List<string>() { EnumErrosApi.GETUSERBANKSASYNC_CORESERVICE_404_USER_NOT_FOUND.GetDescription() }
            ));

        var userBank = await _userBankModel.GetUserBankByUserAsync(user.Id);
        if (!userBank.Any())
            return Ok(
                new ResponseApiSucess(userBank)
            );

        var response = userBank.Select(x => new GetUserBanksResponse(x)).ToList();

        return Ok(new ResponseApiSucess(response));
    }

    /// <summary>
    /// Get user card banks
    /// </summary>
    /// <param name="request">GetUserCardRequest</param>
    public async Task<IActionResult> GetUserCard(GetUserCardRequest request)
    {
        var validatorResult = await new GetUserCardValidatorAsync().ValidateAsync(request);
        if (!validatorResult.IsValid)
            return BadRequest(
                new ResponseApiError(validatorResult.Errors.Select(x => x.ErrorMessage).ToList())
            );

        var user = await _userModel.GetUserByEmailAsync(request.GetEmail());
        if (user == null)
            return NotFound(new ResponseApiError(
                new List<string>() { EnumErrosApi.GETUSERCARDASYNC_CORESERVICE_404_USER_NOT_FOUND.GetDescription() }
            ));

        var (items, records) = await _userBankCardModel.GetUserBankCard(request.Page, request.PageSize, request.BankId, user.Id, request.Active, request.Flag);
        if (!items.Any())
        {
            return Ok(
                new ResponseApiSucess(new ResponsePaginationBase<UserBankCardView>(
                    request.Page,
                    request.PageSize,
                    0,
                    new()
                ))
            );
        }

        GetUserBankCardResponse response = new(
           request.Page,
           request.PageSize,
           records,
           items
       );

        return Ok(new ResponseApiSucess(response));
    }

    /// <summary>
    /// Creates and links a bank card to the authenticated user's wallet, validating uniqueness for the card and user pair.
    /// </summary>
    /// <param name="request">PostUserCardRequest</param>
    /// <returns>IActionResult</returns>
    public async Task<IActionResult> PostUserCard(PostUserCardRequest request)
    {
        var validatorResult = await new PostUserCardValidatorAsync().ValidateAsync(request);
        if (!validatorResult.IsValid)
            return BadRequest(
                new ResponseApiError(validatorResult.Errors.Select(x => x.ErrorMessage).ToList())
            );

        var bank = await _bankModel.GetBankByIdAsync(request.BankId);
        if (bank == null)
            return NotFound(new ResponseApiError(
                new List<string>() { EnumErrosApi.POSTUSERCARDASYNC_CORESERVICE_404_BANK_NOT_FOUND.GetDescription() }
            ));

        var card = await _bankCardModel.GetBankCardByBankIdAndCardId(request.BankId, request.CardId);
        if (card == null)
            return NotFound(new ResponseApiError(
                new List<string>() { EnumErrosApi.POSTUSERCARDASYNC_CORESERVICE_404_BANKCARD_NOT_FOUND.GetDescription() }
            ));

        var user = await _userModel.GetUserByEmailAsync(request.GetEmail());
        if (user == null)
            return NotFound(new ResponseApiError(
                new List<string>() { EnumErrosApi.POSTUSERCARDASYNC_CORESERVICE_404_USER_NOT_FOUND.GetDescription() }
            ));

        UserBankCardEntity? userCard = await _userBankCardModel.GetUserBankCardByCardIdAndUserId(card.Id, user.Id);
        if (userCard != null)
            return BadRequest(new ResponseApiError(
                new List<string>() { EnumErrosApi.POSTUSERCARDASYNC_CORESERVICE_400_USER_CARD_ALREADY_EXISTS.GetDescription() }
            ));

        userCard = await _userBankCardModel.CreateUserBankCard(bank.Id, card.Id, user.Id, request.CardUserName, request.ExpireAt);
        if (userCard == null)
            return NotFound(new ResponseApiError(
                new List<string>() { EnumErrosApi.POSTUSERCARDASYNC_CORESERVICE_400_CARD_NOT_CREATED.GetDescription() }
            ));

        return Ok(new ResponseApiSucess(
            EnumErrosApi.POSTUSERCARDASYNC_CORESERVICE_200_CARD_CREATED.GetDescription()
        ));
    }

    /// <summary>
    /// Post user goal
    /// </summary>
    /// <param name="request">PostUserGoalRequest</param>
    public async Task<IActionResult> PostUserGoal(PostUserGoalRequest request)
    {
        var validatorResult = await new PostUserGoalValidatorAsync().ValidateAsync(request);
        if (!validatorResult.IsValid)
            return BadRequest(
                new ResponseApiError(validatorResult.Errors.Select(x => x.ErrorMessage).ToList())
            );

        var user = await _userModel.GetUserByEmailAsync(request.GetEmail());
        if (user == null)
            return NotFound(new ResponseApiError(
                new List<string>() { EnumErrosApi.POSTUSERGOALASYNC_CORESERVICE_404_USER_NOT_FOUND.GetDescription() }
            ));

        var goal = await _goalModel.GetGoalValidByUserAndName(user.Id, request.Name);
        if (goal != null)
            return BadRequest(new ResponseApiError(
                    new List<string>() { EnumErrosApi.POSTUSERGOALASYNC_CORESERVICE_400_GOAL_ALREADY_EXIST.GetDescription() }
                ));

        goal = await _goalModel.CreateGoal(
            request.Name,
            request.Description,
            user.Id,
            request.Amount,
            request.IsPercent,
            request.ExpireAt
        );

        return Ok(new ResponseApiSucess(EnumErrosApi.POSTUSERGOALASYNC_CORESERVICE_200_GOAL_CREATED.GetDescription()));
    }

    /// <summary>
    /// Retrieves paginated financial goals for the authenticated user.
    /// </summary>
    /// <param name="request">GetUserGoalRequest</param>
    /// <returns>IActionResult</returns>
    public async Task<IActionResult> GetUserGoal(GetUserGoalRequest request)
    {
        var validatorResult = await new GetUserGoalValidatorAsync().ValidateAsync(request);
        if (!validatorResult.IsValid)
            return BadRequest(
                new ResponseApiError(validatorResult.Errors.Select(x => x.ErrorMessage).ToList())
            );

        var user = await _userModel.GetUserByEmailAsync(request.GetEmail());
        if (user == null)
            return NotFound(new ResponseApiError(
                new List<string>() { EnumErrosApi.GETUSERGOALASYNC_CORESERVICE_404_USER_NOT_FOUND.GetDescription() }
            ));

        var (items, records) = await _goalModel.GetUserGoal(user.Id, request.Active, request.Page, request.PageSize);
        if (!items.Any())
        {
            return Ok(
                new ResponseApiSucess(new ResponsePaginationBase<UserGoalView>(
                    request.Page,
                    request.PageSize,
                    0,
                    new()
                ))
            );
        }

        GetUserGoalResponse response = new(
           request.Page,
           request.PageSize,
           records,
           items
       );

        return Ok(new ResponseApiSucess(response));
    }

    /// <summary>
    /// Post user category
    /// </summary>
    /// <param name="request">PostUserCategoryRequest</param>
    public async Task<IActionResult> PostUserCategory(PostUserCategoryRequest request)
    {
        var validatorResult = await new PostUserCategoryValidatorAsync().ValidateAsync(request);
        if (!validatorResult.IsValid)
            return BadRequest(
                new ResponseApiError(validatorResult.Errors.Select(x => x.ErrorMessage).ToList())
            );

        var user = await _userModel.GetUserByEmailAsync(request.GetEmail());
        if (user == null)
            return NotFound(new ResponseApiError(
                new List<string>() { EnumErrosApi.POSTUSERCATEGORYASYNC_CORESERVICE_404_USER_NOT_FOUND.GetDescription() }
            ));

        if (request.Goal != null && request.ParentCategory != null)
            return BadRequest(new ResponseApiError(
                    new List<string>() { EnumErrosApi.POSTUSERCATEGORYASYNC_CORESERVICE_400_CATEGORY_ONLY_CAN_BE_CREATED_WITH_ONE_GOAL_OR_PARENT.GetDescription() }
                ));
        else if (request.Goal > 0 && request.ParentCategory == null) { }
        else if (request.Goal == null && request.ParentCategory > 0) { }
        else
            return BadRequest(new ResponseApiError(
                    new List<string>() { EnumErrosApi.POSTUSERCATEGORYASYNC_CORESERVICE_400_CATEGORY_ONLY_CAN_BE_CREATED_WITH_ONE_GOAL_OR_PARENT.GetDescription() }
                ));

        if (request.ParentCategory != null)
        {
            var parentCategory = await _categoryModel.GetCategoryValidById((int)request.ParentCategory);
            if (parentCategory == null)
                return NotFound(new ResponseApiError(
                    new List<string>() { EnumErrosApi.POSTUSERCATEGORYASYNC_CORESERVICE_404_PARENTCATEGORY_NOT_FOUND.GetDescription() }
                ));
        }

        var category = await _categoryModel.GetCategoryValidByNameAndUserId(request.Name, user.Id);
        if (category != null)
            return BadRequest(new ResponseApiError(
                    new List<string>() { EnumErrosApi.POSTUSERCATEGORYASYNC_CORESERVICE_400_CATEGORY_ALREADY_EXIST.GetDescription() }
                ));

        category = await _categoryModel.CreateCategory(
            request.Name,
            request.Description,
            user.Id,
            request.ParentCategory,
            request.Goal
        );

        return Ok(new ResponseApiSucess(EnumErrosApi.POSTUSERCATEGORYASYNC_CORESERVICE_200_CREATED.GetDescription()));
    }

    /// <summary>
    /// Retrieves paginated financial categories for the authenticated user.
    /// </summary>
    /// <param name="request">GetUserCategoryRequest</param>
    /// <returns>IActionResult</returns>
    public async Task<IActionResult> GetUserCategory(GetUserCategoryRequest request)
    {
        var validatorResult = await new GetUserCategoryValidatorAsync().ValidateAsync(request);
        if (!validatorResult.IsValid)
            return BadRequest(
                new ResponseApiError(validatorResult.Errors.Select(x => x.ErrorMessage).ToList())
            );

        var user = await _userModel.GetUserByEmailAsync(request.GetEmail());
        if (user == null)
            return NotFound(new ResponseApiError(
                new List<string>() { EnumErrosApi.GETUSERCATEGORYASYNC_CORESERVICE_404_USER_NOT_FOUND.GetDescription() }
            ));

        var (items, records) = await _categoryModel.GetUserCategory(user.Id, request.Active, request.Page, request.PageSize);
        if (!items.Any())
        {
            return Ok(
                new ResponseApiSucess(new ResponsePaginationBase<UserCategoryView>(
                    request.Page,
                    request.PageSize,
                    0,
                    new()
                ))
            );
        }

        GetUserCategoryResponse response = new(
           request.Page,
           request.PageSize,
           records,
           items
       );

        return Ok(new ResponseApiSucess(response));
    }

    /// <summary>
    /// Retrieves profile details for the authenticated user by email.
    /// </summary>
    /// <param name="request">GetUserDetailsRequest</param>
    /// <returns>IActionResult</returns>
    public async Task<IActionResult> GetUserDetails(GetUserDetailsRequest request)
    {
        var validatorResult = await new GetUserDetailsValidatorAsync().ValidateAsync(request);
        if (!validatorResult.IsValid)
            return BadRequest(
                new ResponseApiError(validatorResult.Errors.Select(x => x.ErrorMessage).ToList())
            );

        var user = await _userModel.GetUserDetailsByEmail(request.GetEmail());
        if (user == null)
            return NotFound(new ResponseApiError(
                new List<string>() { EnumErrosApi.GETUSERDETAILSYASYNC_CORESERVICE_404_USER_NOT_FOUND.GetDescription() }
            ));

        GetUserDetailsResponse response = new(user);

        return Ok(new ResponseApiSucess(response));
    }

    /// <summary>
    /// Updates the authenticated user's profile configuration (full name, phone, and budget alert preference).
    /// </summary>
    /// <param name="request">PatchUserRequest containing the user configuration updates.</param>
    /// <returns>IActionResult</returns>
    public async Task<IActionResult> PatchUser(PatchUserRequest request)
    {
        var validatorResult = await new PatchUserValidatorAsync().ValidateAsync(request);
        if (!validatorResult.IsValid)
            return BadRequest(
                new ResponseApiError(validatorResult.Errors.Select(x => x.ErrorMessage).ToList())
            );

        var user = await _userModel.GetUserByEmailAsync(request.GetEmail());
        if (user == null)
            return NotFound(new ResponseApiError(
                new List<string>() { EnumErrosApi.PATCHUSERASYNC_CORESERVICE_404_USER_NOT_FOUND.GetDescription() }
            ));

        bool updateUser = await _userModel.UpdateUserConfigAsync(user.Id, request.BudgetAlert, request.FullName, request.Phone);
        if (!updateUser)
            return NotFound(new ResponseApiError(
                new List<string>() { EnumErrosApi.PATCHUSERASYNC_CORESERVICE_400_NOTUPDATED.GetDescription() }
            ));

        return Ok(new ResponseApiSucess(EnumErrosApi.PATCHUSERASYNC_CORESERVICE_200_UPDATED.GetDescription()));
    }

    /// <summary>
    /// Updates the nickname of an active user bank account.
    /// </summary>
    /// <param name="request">PutUserBanksRequest</param>
    /// <returns>IActionResult</returns>
    public async Task<IActionResult> PutUserBanks(PutUserBanksRequest request)
    {
        var validatorResult = await new PutUserBanksValidatorAsync().ValidateAsync(request);
        if (!validatorResult.IsValid)
            return BadRequest(
                new ResponseApiError(validatorResult.Errors.Select(x => x.ErrorMessage).ToList())
            );

        var user = await _userModel.GetUserByEmailAsync(request.GetEmail());
        if (user == null)
            return NotFound(new ResponseApiError(
                new List<string>() { EnumErrosApi.PUTUSERBANKSASYNC_CORESERVICE_404_USER_NOT_FOUND.GetDescription() }
            ));

        var existingUserBank = await _userBankModel.GetUserBankByUserAndBankAsync(user.Id, request.BankId);
        if (existingUserBank == null)
            return NotFound(new ResponseApiError(
                new List<string>() { EnumErrosApi.PUTUSERBANKSASYNC_CORESERVICE_404_USER_BANK_NOT_FOUND.GetDescription() }
            ));

        bool updated = await _userBankModel.UpdateUserBankAsync(user.Id, request.BankId, request.NickName.Trim());
        if (!updated)
            return BadRequest(new ResponseApiError(
                new List<string>() { EnumErrosApi.PUTUSERBANKSASYNC_CORESERVICE_400_NOT_UPDATED.GetDescription() }
            ));

        return Ok(new ResponseApiSucess(
            new PutUserBanksResponse(EnumErrosApi.PUTUSERBANKSASYNC_CORESERVICE_200_UPDATED)
        ));
    }

    /// <summary>
    /// Updates the nickname and expiration date of an active user bank card.
    /// </summary>
    /// <param name="request">PutUserCardRequest</param>
    /// <returns>IActionResult</returns>
    public async Task<IActionResult> PutUserCard(PutUserCardRequest request)
    {
        var validatorResult = await new PutUserCardValidatorAsync().ValidateAsync(request);
        if (!validatorResult.IsValid)
            return BadRequest(
                new ResponseApiError(validatorResult.Errors.Select(x => x.ErrorMessage).ToList())
            );

        var user = await _userModel.GetUserByEmailAsync(request.GetEmail());
        if (user == null)
            return NotFound(new ResponseApiError(
                new List<string>() { EnumErrosApi.PUTUSERCARDASYNC_CORESERVICE_404_USER_NOT_FOUND.GetDescription() }
            ));

        var existingCard = await _userBankCardModel.GetUserBankCardByIdAndUserIdAsync(request.Id, user.Id);
        if (existingCard == null)
            return NotFound(new ResponseApiError(
                new List<string>() { EnumErrosApi.PUTUSERCARDASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND.GetDescription() }
            ));

        bool updated = await _userBankCardModel.UpdateUserBankCardAsync(
            existingCard.Id,
            user.Id,
            request.CardUserName.Trim(),
            request.ExpireAt
        );
        if (!updated)
            return BadRequest(new ResponseApiError(
                new List<string>() { EnumErrosApi.PUTUSERCARDASYNC_CORESERVICE_400_NOT_UPDATED.GetDescription() }
            ));

        return Ok(new ResponseApiSucess(
            new PutUserCardResponse(EnumErrosApi.PUTUSERCARDASYNC_CORESERVICE_200_UPDATED)
        ));
    }

    /// <summary>
    /// Partially updates an active financial goal for the authenticated user.
    /// </summary>
    /// <param name="request">PatchUserGoalRequest</param>
    /// <returns>IActionResult</returns>
    public async Task<IActionResult> PatchUserGoal(PatchUserGoalRequest request)
    {
        var validatorResult = await new PatchUserGoalValidatorAsync().ValidateAsync(request);
        if (!validatorResult.IsValid)
            return BadRequest(
                new ResponseApiError(validatorResult.Errors.Select(x => x.ErrorMessage).ToList())
            );

        var user = await _userModel.GetUserByEmailAsync(request.GetEmail());
        if (user == null)
            return NotFound(new ResponseApiError(
                new List<string>() { EnumErrosApi.PATCHUSERGOALASYNC_CORESERVICE_404_USER_NOT_FOUND.GetDescription() }
            ));

        var existingGoal = await _goalModel.GetGoalValidByIdAndUserIdAsync(request.Id, user.Id);
        if (existingGoal == null)
            return NotFound(new ResponseApiError(
                new List<string>() { EnumErrosApi.PATCHUSERGOALASYNC_CORESERVICE_404_GOAL_NOT_FOUND.GetDescription() }
            ));

        bool effectiveIsPercent = request.IsPercent ?? existingGoal.IsPercent;
        int effectiveAmount = request.Amount ?? existingGoal.Amount;
        if (effectiveIsPercent && effectiveAmount > 100)
            return BadRequest(new ResponseApiError(
                new List<string>() { EnumErrosApi.PATCHUSERGOALASYNC_CORESERVICE_400_INVALID_PERCENT_AMOUNT.GetDescription() }
            ));

        string effectiveName = request.Name != null ? request.Name.Trim() : existingGoal.Name;
        if (request.Name != null && !string.Equals(effectiveName, existingGoal.Name, StringComparison.Ordinal))
        {
            var duplicateGoal = await _goalModel.GetGoalValidByUserAndNameExcludingIdAsync(user.Id, effectiveName, existingGoal.Id);
            if (duplicateGoal != null)
                return BadRequest(new ResponseApiError(
                    new List<string>() { EnumErrosApi.PATCHUSERGOALASYNC_CORESERVICE_400_GOAL_ALREADY_EXIST.GetDescription() }
                ));
        }

        string? effectiveDescription = request.Description != null ? request.Description : existingGoal.Description;
        DateTime effectiveExpireAt = request.ExpireAt ?? existingGoal.ExpireAt;

        bool updated = await _goalModel.UpdateGoalAsync(
            existingGoal.Id,
            user.Id,
            effectiveName,
            effectiveDescription,
            effectiveAmount,
            effectiveIsPercent,
            effectiveExpireAt
        );
        if (!updated)
            return BadRequest(new ResponseApiError(
                new List<string>() { EnumErrosApi.PATCHUSERGOALASYNC_CORESERVICE_400_NOT_UPDATED.GetDescription() }
            ));

        return Ok(new ResponseApiSucess(
            new PatchUserGoalResponse(EnumErrosApi.PATCHUSERGOALASYNC_CORESERVICE_200_UPDATED)
        ));
    }

    /// <summary>
    /// Partially updates an active category for the authenticated user, preserving strict goal/parent exclusivity and hierarchy acyclicity.
    /// </summary>
    /// <param name="request">PatchUserCategoryRequest</param>
    /// <returns>IActionResult</returns>
    public async Task<IActionResult> PatchUserCategory(PatchUserCategoryRequest request)
    {
        var validatorResult = await new PatchUserCategoryValidatorAsync().ValidateAsync(request);
        if (!validatorResult.IsValid)
            return BadRequest(
                new ResponseApiError(validatorResult.Errors.Select(x => x.ErrorMessage).ToList())
            );

        var user = await _userModel.GetUserByEmailAsync(request.GetEmail());
        if (user == null)
            return NotFound(new ResponseApiError(
                new List<string>() { EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_404_USER_NOT_FOUND.GetDescription() }
            ));

        var existingCategory = await _categoryModel.GetCategoryValidByIdAndUserIdAsync(request.Id, user.Id);
        if (existingCategory == null)
            return NotFound(new ResponseApiError(
                new List<string>() { EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_404_CATEGORY_NOT_FOUND.GetDescription() }
            ));

        string effectiveName = request.Name != null ? request.Name.Trim() : existingCategory.Name;
        if (request.Name != null && !string.Equals(effectiveName, existingCategory.Name, StringComparison.Ordinal))
        {
            var duplicateCategory = await _categoryModel.GetCategoryValidByNameAndUserIdExcludingIdAsync(
                effectiveName,
                user.Id,
                existingCategory.Id
            );
            if (duplicateCategory != null)
                return BadRequest(new ResponseApiError(
                    new List<string>() { EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_400_CATEGORY_ALREADY_EXIST.GetDescription() }
                ));
        }

        var (relationError, effectiveGoalId, effectiveParentCategory) = await ResolveCategoryRelationAsync(
            request,
            existingCategory,
            user.Id
        );
        if (relationError != null)
            return relationError;

        string? effectiveDescription = request.Description != null ? request.Description : existingCategory.Description;

        bool updated = await _categoryModel.UpdateCategoryAsync(
            existingCategory.Id,
            user.Id,
            effectiveName,
            effectiveDescription,
            effectiveGoalId,
            effectiveParentCategory
        );
        if (!updated)
            return BadRequest(new ResponseApiError(
                new List<string>() { EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_400_NOT_UPDATED.GetDescription() }
            ));

        return Ok(new ResponseApiSucess(
            new PatchUserCategoryResponse(EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_200_UPDATED)
        ));
    }

    /// <summary>
    /// Resolves and validates the updated goal and parent category relation while enforcing XOR exclusivity and cycle prevention.
    /// </summary>
    private async Task<(IActionResult? ErrorResult, int? GoalId, int? ParentCategory)> ResolveCategoryRelationAsync(
        PatchUserCategoryRequest request,
        CategoryEntity existingCategory,
        int userId
    )
    {
        int? newGoalId = existingCategory.GoalId;
        int? newParentCategory = existingCategory.ParentCategory;

        if (request.Goal > 0)
        {
            var goal = await _goalModel.GetGoalValidByIdAndUserIdAsync(request.Goal.Value, userId);
            if (goal == null)
                return (
                    NotFound(new ResponseApiError(
                        new List<string>() { EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_404_GOAL_NOT_FOUND.GetDescription() }
                    )),
                    null,
                    null
                );

            newGoalId = goal.Id;
            newParentCategory = null;
        }
        else if (request.ParentCategory > 0)
        {
            if (request.ParentCategory.Value == existingCategory.Id)
                return (
                    BadRequest(new ResponseApiError(
                        new List<string>() { EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_400_SELF_PARENT_NOT_ALLOWED.GetDescription() }
                    )),
                    null,
                    null
                );

            var parentCategory = await _categoryModel.GetCategoryValidByIdAndUserIdAsync(request.ParentCategory.Value, userId);
            if (parentCategory == null)
                return (
                    NotFound(new ResponseApiError(
                        new List<string>() { EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_404_PARENT_CATEGORY_NOT_FOUND.GetDescription() }
                    )),
                    null,
                    null
                );

            var parentMap = await _categoryModel.GetActiveCategoryParentMapByUserIdAsync(userId);
            if (HasCircularParent(existingCategory.Id, parentCategory.Id, parentMap))
                return (
                    BadRequest(new ResponseApiError(
                        new List<string>() { EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_400_CIRCULAR_PARENT_NOT_ALLOWED.GetDescription() }
                    )),
                    null,
                    null
                );

            newParentCategory = parentCategory.Id;
            newGoalId = null;
        }
        else if (request.Goal == 0 || request.ParentCategory == 0)
        {
            if (request.Goal == 0)
                newGoalId = null;

            if (request.ParentCategory == 0)
                newParentCategory = null;

            bool hasGoal = newGoalId is > 0;
            bool hasParent = newParentCategory is > 0;
            if (hasGoal == hasParent)
                return (
                    BadRequest(new ResponseApiError(
                        new List<string>() { EnumErrosApi.PATCHUSERCATEGORYASYNC_CORESERVICE_400_CATEGORY_ONLY_CAN_HAVE_ONE_GOAL_OR_PARENT.GetDescription() }
                    )),
                    null,
                    null
                );
        }

        return (null, newGoalId, newParentCategory);
    }

    /// <summary>
    /// Detects whether assigning a target parent category creates a circular ancestor chain back to the category being updated.
    /// </summary>
    private static bool HasCircularParent(int categoryId, int candidateParentId, Dictionary<int, int?> parentMap)
    {
        HashSet<int> visited = new();
        int? cursor = candidateParentId;

        while (cursor.HasValue)
        {
            if (cursor.Value == categoryId)
                return true;

            if (!visited.Add(cursor.Value))
                break;

            cursor = parentMap.TryGetValue(cursor.Value, out int? nextParent) ? nextParent : null;
        }

        return false;
    }

    /// <summary>
    /// Inactivates an active user bank account and cascades inactivation to linked cards and cancellation to related transactions.
    /// </summary>
    /// <param name="request">DeleteUserBanksRequest</param>
    /// <returns>An <see cref="IActionResult"/> representing the removal outcome.</returns>
    public async Task<IActionResult> DeleteUserBanks(DeleteUserBanksRequest request)
    {
        var validatorResult = await new DeleteUserBanksValidatorAsync().ValidateAsync(request);
        if (!validatorResult.IsValid)
            return BadRequest(
                new ResponseApiError(validatorResult.Errors.Select(x => x.ErrorMessage).ToList())
            );

        var user = await _userModel.GetUserByEmailAsync(request.GetEmail());
        if (user == null)
            return NotFound(new ResponseApiError(
                new List<string>() { EnumErrosApi.DELETEUSERBANKSASYNC_CORESERVICE_404_USER_NOT_FOUND.GetDescription() }
            ));

        string trimmedBankName = request.BankName.Trim();
        var existingUserBanks = await _userBankModel.GetActiveUserBanksByUserAndNickNameAsync(user.Id, trimmedBankName);
        if (!existingUserBanks.Any())
            return NotFound(new ResponseApiError(
                new List<string>() { EnumErrosApi.DELETEUSERBANKSASYNC_CORESERVICE_404_USER_BANK_NOT_FOUND.GetDescription() }
            ));

        var targetUserBank = existingUserBanks.OrderBy(x => x.Id).First();
        int userBankId = targetUserBank.Id;
        int bankId = targetUserBank.BankId;

        bool deleted = await _userBankModel.InactivateUserBanksByIdAsync(user.Id, userBankId);
        if (!deleted)
            return BadRequest(new ResponseApiError(
                new List<string>() { EnumErrosApi.DELETEUSERBANKSASYNC_CORESERVICE_400_NOT_DELETED.GetDescription() }
            ));

        List<int> inactivatedCardIds = new();
        bool hasAnotherActiveAccountForSameBank = await _userBankModel.HasActiveUserBankByUserAndBankAsync(user.Id, bankId);
        if (!hasAnotherActiveAccountForSameBank)
        {
            inactivatedCardIds = await _userBankCardModel.GetActiveUserBankCardIdsByUserAndBankIdsAsync(user.Id, bankId);
            if (inactivatedCardIds.Any())
            {
                await _userBankCardModel.InactivateUserBankCardsByIdsAsync(user.Id, inactivatedCardIds);
            }
        }

        await _transactionModel.CancelTransactionsByUserBankOrCardIdsAsync(user.Id, userBankId, inactivatedCardIds);

        return Ok(new ResponseApiSucess(
            new DeleteUserBanksResponse(EnumErrosApi.DELETEUSERBANKSASYNC_CORESERVICE_200_DELETED)
        ));
    }

    /// <summary>
    /// Inactivates an active user bank card and cancels related payment transactions.
    /// </summary>
    /// <param name="request">DeleteUserCardRequest</param>
    /// <returns>An <see cref="IActionResult"/> representing the removal outcome.</returns>
    public async Task<IActionResult> DeleteUserCard(DeleteUserCardRequest request)
    {
        var validatorResult = await new DeleteUserCardValidatorAsync().ValidateAsync(request);
        if (!validatorResult.IsValid)
            return BadRequest(
                new ResponseApiError(validatorResult.Errors.Select(x => x.ErrorMessage).ToList())
            );

        var user = await _userModel.GetUserByEmailAsync(request.GetEmail());
        if (user == null)
            return NotFound(new ResponseApiError(
                new List<string>() { EnumErrosApi.DELETEUSERCARDASYNC_CORESERVICE_404_USER_NOT_FOUND.GetDescription() }
            ));

        var existingCard = await _userBankCardModel.GetUserBankCardByIdAndUserIdAsync(request.UserBankCardId, user.Id);
        if (existingCard == null)
            return NotFound(new ResponseApiError(
                new List<string>() { EnumErrosApi.DELETEUSERCARDASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND.GetDescription() }
            ));

        bool deleted = await _userBankCardModel.InactivateUserBankCardAsync(existingCard.Id, user.Id);
        if (!deleted)
            return BadRequest(new ResponseApiError(
                new List<string>() { EnumErrosApi.DELETEUSERCARDASYNC_CORESERVICE_400_NOT_DELETED.GetDescription() }
            ));

        await _transactionModel.CancelTransactionsByUserAndCardIdAsync(user.Id, existingCard.Id);

        return Ok(new ResponseApiSucess(
            new DeleteUserCardResponse(EnumErrosApi.DELETEUSERCARDASYNC_CORESERVICE_200_DELETED)
        ));
    }

    /// <summary>
    /// Inactivates an active financial goal and cascades inactivation to all linked categories and subcategories without altering transactions.
    /// </summary>
    /// <param name="request">DeleteUserGoalRequest</param>
    /// <returns>An <see cref="IActionResult"/> representing the removal outcome.</returns>
    public async Task<IActionResult> DeleteUserGoal(DeleteUserGoalRequest request)
    {
        var validatorResult = await new DeleteUserGoalValidatorAsync().ValidateAsync(request);
        if (!validatorResult.IsValid)
            return BadRequest(
                new ResponseApiError(validatorResult.Errors.Select(x => x.ErrorMessage).ToList())
            );

        var user = await _userModel.GetUserByEmailAsync(request.GetEmail());
        if (user == null)
            return NotFound(new ResponseApiError(
                new List<string>() { EnumErrosApi.DELETEUSERGOALASYNC_CORESERVICE_404_USER_NOT_FOUND.GetDescription() }
            ));

        var existingGoal = await _goalModel.GetGoalValidByIdAndUserIdAsync(request.Id, user.Id);
        if (existingGoal == null)
            return NotFound(new ResponseApiError(
                new List<string>() { EnumErrosApi.DELETEUSERGOALASYNC_CORESERVICE_404_GOAL_NOT_FOUND.GetDescription() }
            ));

        bool deleted = await _goalModel.InactivateGoalAsync(existingGoal.Id, user.Id);
        if (!deleted)
            return BadRequest(new ResponseApiError(
                new List<string>() { EnumErrosApi.DELETEUSERGOALASYNC_CORESERVICE_400_NOT_DELETED.GetDescription() }
            ));

        var activeCategories = await _categoryModel.GetActiveCategoryHierarchyNodesByUserIdAsync(user.Id);
        var rootCategoryIds = activeCategories
            .Where(x => x.GoalId == existingGoal.Id)
            .Select(x => x.Id)
            .ToList();

        if (rootCategoryIds.Any())
        {
            var categoryIdsToInactivate = CollectCategorySubtreeIds(rootCategoryIds, activeCategories);
            await _categoryModel.InactivateCategoriesByIdsAsync(user.Id, categoryIdsToInactivate);
        }

        return Ok(new ResponseApiSucess(
            new DeleteUserGoalResponse(EnumErrosApi.DELETEUSERGOALASYNC_CORESERVICE_200_DELETED)
        ));
    }

    /// <summary>
    /// Inactivates an active category and cascades inactivation to all active descendant subcategories without altering transactions.
    /// </summary>
    /// <param name="request">DeleteUserCategoryRequest</param>
    /// <returns>An <see cref="IActionResult"/> representing the removal outcome.</returns>
    public async Task<IActionResult> DeleteUserCategory(DeleteUserCategoryRequest request)
    {
        var validatorResult = await new DeleteUserCategoryValidatorAsync().ValidateAsync(request);
        if (!validatorResult.IsValid)
            return BadRequest(
                new ResponseApiError(validatorResult.Errors.Select(x => x.ErrorMessage).ToList())
            );

        var user = await _userModel.GetUserByEmailAsync(request.GetEmail());
        if (user == null)
            return NotFound(new ResponseApiError(
                new List<string>() { EnumErrosApi.DELETEUSERCATEGORYASYNC_CORESERVICE_404_USER_NOT_FOUND.GetDescription() }
            ));

        var existingCategory = await _categoryModel.GetCategoryValidByIdAndUserIdAsync(request.Id, user.Id);
        if (existingCategory == null)
            return NotFound(new ResponseApiError(
                new List<string>() { EnumErrosApi.DELETEUSERCATEGORYASYNC_CORESERVICE_404_CATEGORY_NOT_FOUND.GetDescription() }
            ));

        var activeCategories = await _categoryModel.GetActiveCategoryHierarchyNodesByUserIdAsync(user.Id);
        var categoryIdsToInactivate = CollectCategorySubtreeIds(new[] { existingCategory.Id }, activeCategories);

        int rowsAffected = await _categoryModel.InactivateCategoriesByIdsAsync(user.Id, categoryIdsToInactivate);
        if (rowsAffected <= 0)
            return BadRequest(new ResponseApiError(
                new List<string>() { EnumErrosApi.DELETEUSERCATEGORYASYNC_CORESERVICE_400_NOT_DELETED.GetDescription() }
            ));

        return Ok(new ResponseApiSucess(
            new DeleteUserCategoryResponse(EnumErrosApi.DELETEUSERCATEGORYASYNC_CORESERVICE_200_DELETED)
        ));
    }

    /// <summary>
    /// Collects the specified root category identifiers and all active descendant category identifiers using cycle-safe traversal.
    /// </summary>
    /// <param name="rootCategoryIds">Starting category identifiers.</param>
    /// <param name="activeCategories">All active category hierarchy nodes belonging to the user.</param>
    /// <returns>Distinct list of category identifiers in the target subtree.</returns>
    private static List<int> CollectCategorySubtreeIds(
        IEnumerable<int> rootCategoryIds,
        List<(int Id, int? GoalId, int? ParentCategory)> activeCategories
    )
    {
        Dictionary<int, List<int>> childrenByParent = new();
        foreach (var node in activeCategories)
        {
            if (!node.ParentCategory.HasValue)
                continue;

            if (!childrenByParent.TryGetValue(node.ParentCategory.Value, out var children))
            {
                children = new List<int>();
                childrenByParent[node.ParentCategory.Value] = children;
            }

            children.Add(node.Id);
        }

        HashSet<int> visited = new();
        Queue<int> queue = new();

        foreach (int rootId in rootCategoryIds)
        {
            if (visited.Add(rootId))
                queue.Enqueue(rootId);
        }

        while (queue.Count > 0)
        {
            int currentId = queue.Dequeue();
            if (!childrenByParent.TryGetValue(currentId, out var children))
                continue;

            foreach (int childId in children)
            {
                if (visited.Add(childId))
                    queue.Enqueue(childId);
            }
        }

        return visited.ToList();
    }
}
