using FluentValidation;
using NievoEasyFin.Application.Extensions.Enum;
using NievoEasyFin.Application.Interfaces.Enum;
using NievoEasyFin.Application.Interfaces.Request;

namespace NievoEasyFin.Application.Interfaces.Validator;

/// <summary>
/// Flat FluentValidation validator for <see cref="GetPaymentSummaryGoalsRequest"/> built-in input constraints.
/// </summary>
public class GetPaymentSummaryGoalsValidatorAsync : AbstractValidator<GetPaymentSummaryGoalsRequest>
{
    private const string YearMonthPattern = @"^\d{4}-(0[1-9]|1[0-2])$";

    /// <summary>
    /// Initializes flat built-in validation rules for JWT email claim, pagination bounds,
    /// optional status/situation enum filters, and required <c>YYYY-MM</c> period strings.
    /// </summary>
    public GetPaymentSummaryGoalsValidatorAsync()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.GetEmail())
            .NotEmpty()
                .WithErrorCode(((int)EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_EMPTY_EMAIL).ToString())
                .WithMessage(EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_EMPTY_EMAIL.GetDescription())
            .EmailAddress()
                .WithErrorCode(((int)EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_EMAIL).ToString())
                .WithMessage(EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_EMAIL.GetDescription());

        RuleFor(x => x.Page)
            .GreaterThan(0)
                .WithErrorCode(((int)EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_PAGE).ToString())
                .WithMessage(EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_PAGE.GetDescription());

        RuleFor(x => x.PageSize)
            .GreaterThan(0)
                .WithErrorCode(((int)EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_PAGE_SIZE).ToString())
                .WithMessage(EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_PAGE_SIZE.GetDescription())
            .LessThanOrEqualTo(50)
                .WithErrorCode(((int)EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_PAGE_SIZE).ToString())
                .WithMessage(EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_PAGE_SIZE.GetDescription());

        RuleFor(x => x.TransactionStatusId)
            .IsInEnum()
                .WithErrorCode(((int)EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_TRANSACTION_STATUS_ID).ToString())
                .WithMessage(EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_TRANSACTION_STATUS_ID.GetDescription());

        RuleFor(x => x.TransactionSituationId)
            .IsInEnum()
                .WithErrorCode(((int)EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_TRANSACTION_SITUATION_ID).ToString())
                .WithMessage(EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_TRANSACTION_SITUATION_ID.GetDescription());

        RuleFor(x => x.StartPeriod)
            .NotEmpty()
                .WithErrorCode(((int)EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_EMPTY_START_PERIOD).ToString())
                .WithMessage(EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_EMPTY_START_PERIOD.GetDescription())
            .Matches(YearMonthPattern)
                .WithErrorCode(((int)EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_START_PERIOD_FORMAT).ToString())
                .WithMessage(EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_START_PERIOD_FORMAT.GetDescription());

        RuleFor(x => x.EndPeriod)
            .NotEmpty()
                .WithErrorCode(((int)EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_EMPTY_END_PERIOD).ToString())
                .WithMessage(EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_EMPTY_END_PERIOD.GetDescription())
            .Matches(YearMonthPattern)
                .WithErrorCode(((int)EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_END_PERIOD_FORMAT).ToString())
                .WithMessage(EnumErrosApi.GETPAYMENTSUMMARYGOALSASYNC_ANALYTICSSERVICE_400_INVALID_END_PERIOD_FORMAT.GetDescription());
    }
}
