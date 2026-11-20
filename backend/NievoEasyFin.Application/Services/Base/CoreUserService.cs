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
        BankCardModel bankCardModel)
    {
        _userModel = userModel;
        _userBankModel = userBankModel;
        _userBankCardModel = userBankCardModel;
        _goalModel = goalModel;
        _categoryModel = categoryModel;
        _bankModel = bankModel;
        _authDbCacheService = authDbCacheService;
        _bankCardModel = bankCardModel;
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

        var bank = await GetBankByNameAndTypeAsync(request.BankName, request.BankType);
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
}
