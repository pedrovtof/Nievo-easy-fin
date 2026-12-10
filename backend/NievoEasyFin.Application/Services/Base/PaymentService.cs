using Microsoft.AspNetCore.Mvc;
using NievoEasyFin.Application.Data.Entities;
using NievoEasyFin.Application.Extensions.Enum;
using NievoEasyFin.Application.Interfaces.Enum;
using NievoEasyFin.Application.Interfaces.Request;
using NievoEasyFin.Application.Interfaces.Response;
using NievoEasyFin.Application.Interfaces.Services;
using NievoEasyFin.Application.Interfaces.Validator;
using NievoEasyFin.Application.Models;

namespace NievoEasyFin.Application.Services.Base;

/// <summary>
/// Service responsible for payment operations and transactions.
/// </summary>
public class PaymentService : Controller, IPaymentService
{
    private readonly SchedulerTypeModel _schedulerTypeModel;
    private readonly TransactionModel _transactionModel;
    private readonly TransactionStatusModel _transactionStatusModel;
    private readonly TransactionTypeModel _transactionTypeModel;
    private readonly UserModel _userModel;
    private readonly UserBankCardModel _userBankCardModel;
    private readonly CategoryModel _categoryModel;
    private readonly UserBankModel _userBankModel;
    private readonly TransactionSituationModel _transactionSituationModel;

    public PaymentService(
        SchedulerTypeModel schedulerTypeModel,
        TransactionModel transactionModel,
        TransactionStatusModel transactionStatusModel,
        TransactionTypeModel transactionTypeModel,
        UserModel userModel,
        UserBankCardModel userBankCardModel,
        CategoryModel categoryModel,
        UserBankModel userBankModel,
        TransactionSituationModel transactionSituationModel
    )
    {
        _schedulerTypeModel = schedulerTypeModel;
        _transactionModel = transactionModel;
        _transactionStatusModel = transactionStatusModel;
        _transactionTypeModel = transactionTypeModel;
        _userModel = userModel;
        _userBankCardModel = userBankCardModel;
        _categoryModel = categoryModel;
        _userBankModel = userBankModel;
        _transactionSituationModel = transactionSituationModel;
    }

    /// <summary>
    /// Post Payment transaction
    /// </summary>
    /// <param name="request">PostPaymentTransactionRequest</param>
    /// <returns>IActionResult</returns>
    public async Task<IActionResult> PostPaymentTransaction(PostPaymentTransactionRequest request)
    {
        var validatorResult = await new PostPaymentTransactionValidatorAsync().ValidateAsync(request);
        if (!validatorResult.IsValid)
            return BadRequest(
                new ResponseApiError(validatorResult.Errors.Select(x => x.ErrorMessage).ToList())
            );

        var user = await _userModel.GetUserByEmailAsync(request.GetEmail());
        if (user == null)
            return NotFound(new ResponseApiError(
                new List<string>() { EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_NOT_FOUND.GetDescription() }
            ));

        var bank = await _userBankModel.GetUserBankByUserAndBankAsync(user.Id, request.Bank);
        if (bank == null)
            return NotFound(new ResponseApiError(
                new List<string>() { EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_404_BANK_NOT_FOUND.GetDescription() }
            ));

        UserBankCardEntity? card = null;
        if (request.Card > 0)
        {
            card = await _userBankCardModel.GetUserBankCardByIdAndUserIdAsync(request.Card, user.Id);
            if (card == null)
                return NotFound(new ResponseApiError(
                    new List<string>() { EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND.GetDescription() }
                ));

            if (card.BankId != bank.BankId)
                return NotFound(new ResponseApiError(
                    new List<string>() { EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND_FOR_THIS_BANK.GetDescription() }
                ));
        }

        var transactionType = await _transactionTypeModel.GetTransactionTypeByIdAsync((int)request.TransactionType);
        if (transactionType == null)
            return NotFound(new ResponseApiError(
                new List<string>() { EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_404_TRANSACTION_TYPE_NOT_FOUND.GetDescription() }
            ));

        var transactionStatus = await _transactionStatusModel.GetTransactionStatusByIdAsync((int)request.TransactionStatus);
        if (transactionStatus == null)
            return NotFound(new ResponseApiError(
                new List<string>() { EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_404_TRANSACTION_STATUS_NOT_FOUND.GetDescription() }
            ));

        SchedulerTypeEntity? scheduler = null;
        if (request.Scheduler != null && request.Scheduler.Value != EnumSchedulerType.DEFAULT)
        {
            scheduler = await _schedulerTypeModel.GetSchedulerTypeAsync((int)request.Scheduler.Value);
            if (scheduler == null)
                return NotFound(new ResponseApiError(
                        new List<string>() { EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_404_SCHEDULER_NOT_FOUND.GetDescription() }
                    ));
        }

        var category = await _categoryModel.GetCategoryValidByNameAndUserId(request.CategoryName, user.Id);
        if (category == null)
            return NotFound(new ResponseApiError(
                    new List<string>() { EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_404_CATEGORY_NOT_FOUND.GetDescription() }
                ));

        var situation = await _transactionSituationModel.GetTransactionSituationByIdAsync((int)request.TransactionSituation);
        if (situation == null)
            return NotFound(new ResponseApiError(
                    new List<string>() { EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_404_SITUATION_NOT_FOUND.GetDescription() }
                ));

        if (situation.Id == (int)EnumTransactionSituation.SAIDA)
            request.Amount = request.Amount * -1;

        var paymentTransaction = await _transactionModel.CreatePaymentTransaction(
            request.Name,
            request.Description,
            user.Id,
            transactionStatus.Id,
            transactionType.Id,
            category.Id,
            request.PayDate,
            request.Amount,
            request.Card > 0 ? card.Id : null,
            bank.Id,
            scheduler?.Id,
            situation.Id
        );

        return StatusCode(201, new ResponseApiSucess(EnumErrosApi.POSTPAYMENTTRANSACTIONASYNC_CORESERVICE_201_SUCESS.GetDescription()));
    }

    /// <summary>
    ///  Search for transactions status
    /// </summary>
    /// <param name="request">GetPaymentTransactionStatusRequest</param>
    /// <returns>IActionResult</returns>
    public async Task<IActionResult> GetPaymentTransactionStatus(GetPaymentTransactionStatusRequest request)
    {
        var validatorResult = await new GetPaymentTransactionStatusValidatorAsync().ValidateAsync(request);
        if (!validatorResult.IsValid)
            return BadRequest(
                new ResponseApiError(validatorResult.Errors.Select(x => x.ErrorMessage).ToList())
            );

        var (transactionStatus, records) = await _transactionStatusModel.GetTransactionStatusAsync(request.Page, request.PageSize);

        List<GetPaymentTransactionStatusResponse> items = new();

        if (!transactionStatus.Any())
            return Ok(
                new ResponseApiSucess(new ResponsePaginationBase<GetPaymentTransactionStatusResponse>(
                request.Page,
                request.PageSize,
                0,
                items
                ))
            );

        var response = new ResponsePaginationBase<GetPaymentTransactionStatusResponse>(
            request.Page,
            request.PageSize,
            records,
            transactionStatus.Select(x => new GetPaymentTransactionStatusResponse(x)).ToList()
        );

        return Ok(new ResponseApiSucess(response));
    }

    /// <summary>
    /// Search for transactions type
    /// </summary>
    /// <param name="request">GetPaymentTransactionTypeRequest</param>
    /// <returns>IActionResult</returns>
    public async Task<IActionResult> GetPaymentTransactionType(GetPaymentTransactionTypeRequest request)
    {
        var validatorResult = await new GetPaymentTransactionTypeValidatorAsync().ValidateAsync(request);
        if (!validatorResult.IsValid)
            return BadRequest(
                new ResponseApiError(validatorResult.Errors.Select(x => x.ErrorMessage).ToList())
            );

        var (transactionType, records) = await _transactionTypeModel.GetTransactionTypeAsync(request.Page, request.PageSize);

        List<GetPaymentTransactionTypeResponse> items = new();

        if (!transactionType.Any())
            return Ok(
                new ResponseApiSucess(new ResponsePaginationBase<GetPaymentTransactionTypeResponse>(
                request.Page,
                request.PageSize,
                0,
                items
                ))
            );

        var response = new ResponsePaginationBase<GetPaymentTransactionTypeResponse>(
            request.Page,
            request.PageSize,
            records,
            transactionType.Select(x => new GetPaymentTransactionTypeResponse(x)).ToList()
        );

        return Ok(new ResponseApiSucess(response));
    }

    /// <summary>
    /// Search for scheduler
    /// </summary>
    /// <param name="request">GetPaymentSchedulerRequest</param>
    /// <returns>IActionResult</returns>
    public async Task<IActionResult> GetPaymentScheduler(GetPaymentSchedulerRequest request)
    {
        var validatorResult = await new GetPaymentSchedulerValidatorAsync().ValidateAsync(request);
        if (!validatorResult.IsValid)
            return BadRequest(
                new ResponseApiError(validatorResult.Errors.Select(x => x.ErrorMessage).ToList())
            );

        var (schedulerType, records) = await _schedulerTypeModel.GetSchedulerTypeAsync(request.Page, request.PageSize);

        List<GetSchedulerTypeAsyncResponse> items = new();

        if (!schedulerType.Any())
            return Ok(
                new ResponseApiSucess(new ResponsePaginationBase<GetSchedulerTypeAsyncResponse>(
                request.Page,
                request.PageSize,
                0,
                items
                ))
            );

        var response = new ResponsePaginationBase<GetSchedulerTypeAsyncResponse>(
            request.Page,
            request.PageSize,
            records,
            schedulerType.Select(x => new GetSchedulerTypeAsyncResponse(x)).ToList()
        );

        return Ok(new ResponseApiSucess(response));
    }

    /// <summary>
    /// Search for an user payment transaction
    /// </summary>
    /// <param name="request">GetPaymentTransactionRequest</param>
    /// <returns>IActionResult</returns>
    public async Task<IActionResult> GetPaymentTransaction(GetPaymentTransactionRequest request)
    {
        var validatorResult = await new GetPaymentTransactionValidatorAsync().ValidateAsync(request);
        if (!validatorResult.IsValid)
            return BadRequest(
                new ResponseApiError(validatorResult.Errors.Select(x => x.ErrorMessage).ToList())
            );

        var user = await _userModel.GetUserByEmailAsync(request.GetEmail());
        if (user == null)
            return NotFound(new ResponseApiError(
                new List<string>() { EnumErrosApi.GETPAYMENTTRANSACTION_CORESERVICE_404_USER_NOT_FOUND.GetDescription() }
            ));

        var (transactions, records) = await _transactionModel.GetPaymentTransactionAsync(
            request.Page,
            request.PageSize,
            user.Id,
            request.UserBankCard,
            request.SchedulerExists,
            request.TransactionStatusId,
            request.TransactionTypeId,
            request.Category,
            request.PayDateStart,
            request.PayDateEnd,
            request.TransactionSituationId
        );

        List<GetPaymentTransactionAsyncResponse> items = new();

        if (!transactions.Any())
            return Ok(
                new ResponseApiSucess(new ResponsePaginationBase<GetPaymentTransactionAsyncResponse>(
                request.Page,
                request.PageSize,
                0,
                items
                ))
            );

        var response = new ResponsePaginationBase<GetPaymentTransactionAsyncResponse>(
            request.Page,
            request.PageSize,
            records,
            transactions.Select(x => new GetPaymentTransactionAsyncResponse(x)).ToList()
        );

        return Ok(new ResponseApiSucess(response));
    }

    /// <summary>
    /// Search for situation transaction
    /// </summary>
    /// <param name="request">GetPaymentTransactionSituationRequest</param>
    /// <returns>IActionResult</returns>
    public async Task<IActionResult> GetPaymentTransactionSituation(GetPaymentTransactionSituationRequest request)
    {
        var validatorResult = await new GetPaymentTransactionSituationValidatorAsync().ValidateAsync(request);
        if (!validatorResult.IsValid)
            return BadRequest(
                new ResponseApiError(validatorResult.Errors.Select(x => x.ErrorMessage).ToList())
            );

        var (situation, records) = await _transactionSituationModel.GetTransactionSituationAsync(
            request.Page,
            request.PageSize
        );

        List<GetPaymentTransactionSituationAsyncResponse> items = new();

        if (!situation.Any())
            return Ok(
                new ResponseApiSucess(new ResponsePaginationBase<GetPaymentTransactionSituationAsyncResponse>(
                request.Page,
                request.PageSize,
                0,
                items
                ))
            );

        var response = new ResponsePaginationBase<GetPaymentTransactionSituationAsyncResponse>(
            request.Page,
            request.PageSize,
            records,
            situation.Select(x => new GetPaymentTransactionSituationAsyncResponse(x)).ToList()
        );

        return Ok(new ResponseApiSucess(response));
    }

    /// <summary>
    /// Partially updates an existing user payment transaction, applying ownership validation and sign normalization based on transaction situation.
    /// </summary>
    /// <param name="request">PatchPaymentTransactionRequest</param>
    /// <returns>IActionResult</returns>
    public async Task<IActionResult> PatchPaymentTransaction(PatchPaymentTransactionRequest request)
    {
        var validatorResult = await new PatchPaymentTransactionValidatorAsync().ValidateAsync(request);
        if (!validatorResult.IsValid)
            return BadRequest(
                new ResponseApiError(validatorResult.Errors.Select(x => x.ErrorMessage).ToList())
            );

        var user = await _userModel.GetUserByEmailAsync(request.GetEmail());
        if (user == null)
            return NotFound(new ResponseApiError(
                new List<string>() { EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_NOT_FOUND.GetDescription() }
            ));

        var existingTransaction = await _transactionModel.GetPaymentTransactionByIdAndUserIdAsync(request.Id, user.Id);
        if (existingTransaction == null)
            return NotFound(new ResponseApiError(
                new List<string>() { EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_TRANSACTION_NOT_FOUND.GetDescription() }
            ));

        UserBankEntity? bank = null;
        int? effectiveBankId = existingTransaction.BankId;

        if (request.Bank.HasValue)
        {
            bank = await _userBankModel.GetUserBankByUserAndBankAsync(user.Id, request.Bank.Value);
            if (bank == null)
                return NotFound(new ResponseApiError(
                    new List<string>() { EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_BANK_NOT_FOUND.GetDescription() }
                ));

            effectiveBankId = bank.Id;

            if (!request.Card.HasValue && existingTransaction.CardId.HasValue)
            {
                var existingCard = await _userBankCardModel.GetUserBankCardByIdAndUserIdAsync(existingTransaction.CardId.Value, user.Id);
                if (existingCard == null)
                    return NotFound(new ResponseApiError(
                        new List<string>() { EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_BANKCARD_NOT_FOUND.GetDescription() }
                    ));

                if (existingCard.BankId != bank.BankId)
                    return NotFound(new ResponseApiError(
                        new List<string>() { EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND_WITH_THIS_BANK.GetDescription() }
                    ));
            }
        }

        int? effectiveCardId = existingTransaction.CardId;
        if (request.Card.HasValue)
        {
            if (request.Card.Value == 0)
            {
                effectiveCardId = null;
            }
            else
            {
                var card = await _userBankCardModel.GetUserBankCardByIdAndUserIdAsync(request.Card.Value, user.Id);
                if (card == null)
                    return NotFound(new ResponseApiError(
                        new List<string>() { EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND.GetDescription() }
                    ));

                if (bank != null)
                {
                    if (card.BankId != bank.BankId)
                        return NotFound(new ResponseApiError(
                            new List<string>() { EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND_WITH_THIS_BANK.GetDescription() }
                        ));
                }
                else
                {
                    UserBankEntity? existingUserBank = existingTransaction.BankId.HasValue
                        ? await _userBankModel.GetUserBankByIdAndUserIdAsync(existingTransaction.BankId.Value, user.Id)
                        : null;

                    if (existingUserBank == null || card.BankId != existingUserBank.BankId)
                        return NotFound(new ResponseApiError(
                            new List<string>() { EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_CARD_NOT_FOUND_WITH_THIS_BANK.GetDescription() }
                        ));
                }

                effectiveCardId = card.Id;
            }
        }

        int effectiveTransactionTypeId = existingTransaction.TransactionTypeId;
        if (request.TransactionType.HasValue)
        {
            var transactionType = await _transactionTypeModel.GetTransactionTypeByIdAsync((int)request.TransactionType.Value);
            if (transactionType == null)
                return NotFound(new ResponseApiError(
                    new List<string>() { EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_TRANSACTION_TYPE_NOT_FOUND.GetDescription() }
                ));

            effectiveTransactionTypeId = transactionType.Id;
        }

        int effectiveTransactionStatusId = existingTransaction.TransactionStatusId;
        if (request.TransactionStatus.HasValue)
        {
            var transactionStatus = await _transactionStatusModel.GetTransactionStatusByIdAsync((int)request.TransactionStatus.Value);
            if (transactionStatus == null)
                return NotFound(new ResponseApiError(
                    new List<string>() { EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_TRANSACTION_STATUS_NOT_FOUND.GetDescription() }
                ));

            effectiveTransactionStatusId = transactionStatus.Id;
        }

        int? effectiveSchedulerId = existingTransaction.SchedulerId;
        if (request.Scheduler.HasValue)
        {
            if (request.Scheduler.Value == EnumSchedulerType.DEFAULT)
            {
                effectiveSchedulerId = null;
            }
            else
            {
                var scheduler = await _schedulerTypeModel.GetSchedulerTypeAsync((int)request.Scheduler.Value);
                if (scheduler == null)
                    return NotFound(new ResponseApiError(
                        new List<string>() { EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_SCHEDULER_NOT_FOUND.GetDescription() }
                    ));

                effectiveSchedulerId = scheduler.Id;
            }
        }

        int? effectiveCategoryId = existingTransaction.CategorieId;
        if (request.CategoryName != null)
        {
            var category = await _categoryModel.GetCategoryValidByNameAndUserId(request.CategoryName.Trim(), user.Id);
            if (category == null)
                return NotFound(new ResponseApiError(
                    new List<string>() { EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_CATEGORY_NOT_FOUND.GetDescription() }
                ));

            effectiveCategoryId = category.Id;
        }

        int effectiveSituationId = existingTransaction.TransactionSituationId;
        TransactionSituationEntity? effectiveSituation = null;
        if (request.TransactionSituation.HasValue)
        {
            effectiveSituation = await _transactionSituationModel.GetTransactionSituationByIdAsync((int)request.TransactionSituation);
            if (effectiveSituation == null)
                return NotFound(new ResponseApiError(
                    new List<string>() { EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_SITUATION_NOT_FOUND.GetDescription() }
                ));

            effectiveSituationId = effectiveSituation.Id;
        }

        decimal effectiveAmount = existingTransaction.Amount;
        if (request.Amount.HasValue || request.TransactionSituation.HasValue)
        {
            effectiveSituation ??= await _transactionSituationModel.GetTransactionSituationByIdAsync(effectiveSituationId);
            if (effectiveSituation == null)
                return NotFound(new ResponseApiError(
                    new List<string>() { EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_404_SITUATION_NOT_FOUND.GetDescription() }
                ));

            decimal magnitude = Math.Abs(request.Amount ?? existingTransaction.Amount);
            effectiveAmount = effectiveSituation.Name == EnumTransactionSituation.SAIDA.GetDescription()
                ? magnitude * -1
                : magnitude;
        }

        string effectiveName = request.Name != null ? request.Name.Trim() : existingTransaction.Name;
        string? effectiveDescription = request.Description != null ? request.Description : existingTransaction.Description;
        DateTime effectivePayDate = request.PayDate ?? existingTransaction.PayDate;

        bool updated = await _transactionModel.UpdatePaymentTransactionAsync(
            existingTransaction.Id,
            user.Id,
            effectiveName,
            effectiveDescription,
            effectiveTransactionStatusId,
            effectiveTransactionTypeId,
            effectiveCategoryId,
            effectivePayDate,
            effectiveAmount,
            effectiveCardId,
            effectiveBankId,
            effectiveSchedulerId,
            effectiveSituationId
        );
        if (!updated)
            return BadRequest(new ResponseApiError(
                new List<string>() { EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_400_NOT_UPDATED.GetDescription() }
            ));

        return Ok(new ResponseApiSucess(
            new PatchPaymentTransactionResponse(EnumErrosApi.PATCHPAYMENTTRANSACTIONASYNC_CORESERVICE_200_UPDATED)
        ));
    }

    /// <summary>
    /// Cancels an existing user payment transaction by setting its status to cancelled.
    /// </summary>
    /// <param name="request">DeletePaymentTransactionRequest</param>
    /// <returns>An <see cref="IActionResult"/> representing the cancellation outcome.</returns>
    public async Task<IActionResult> DeletePaymentTransaction(DeletePaymentTransactionRequest request)
    {
        var validatorResult = await new DeletePaymentTransactionValidatorAsync().ValidateAsync(request);
        if (!validatorResult.IsValid)
            return BadRequest(
                new ResponseApiError(validatorResult.Errors.Select(x => x.ErrorMessage).ToList())
            );

        var user = await _userModel.GetUserByEmailAsync(request.GetEmail());
        if (user == null)
            return NotFound(new ResponseApiError(
                new List<string>() { EnumErrosApi.DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_404_USER_NOT_FOUND.GetDescription() }
            ));

        var existingTransaction = await _transactionModel.GetPaymentTransactionByIdAndUserIdAsync(request.Id, user.Id);
        if (existingTransaction == null)
            return NotFound(new ResponseApiError(
                new List<string>() { EnumErrosApi.DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_404_TRANSACTION_NOT_FOUND.GetDescription() }
            ));

        if (existingTransaction.TransactionStatusId == (int)EnumTransactionStatus.CANCELADO)
            return BadRequest(new ResponseApiError(
                new List<string>() { EnumErrosApi.DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_400_ALREADY_CANCELLED.GetDescription() }
            ));

        bool cancelled = await _transactionModel.CancelPaymentTransactionAsync(existingTransaction.Id, user.Id);
        if (!cancelled)
            return BadRequest(new ResponseApiError(
                new List<string>() { EnumErrosApi.DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_400_NOT_DELETED.GetDescription() }
            ));

        return Ok(new ResponseApiSucess(
            new DeletePaymentTransactionResponse(EnumErrosApi.DELETEPAYMENTTRANSACTIONASYNC_CORESERVICE_200_DELETED)
        ));
    }
}
