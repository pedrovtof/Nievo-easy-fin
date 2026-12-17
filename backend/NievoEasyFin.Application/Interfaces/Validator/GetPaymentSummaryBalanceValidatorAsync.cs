using FluentValidation;
using NievoEasyFin.Application.Extensions.Enum;
using NievoEasyFin.Application.Interfaces.Enum;
using NievoEasyFin.Application.Interfaces.Request;

namespace NievoEasyFin.Application.Interfaces.Validator;

/// <summary>
/// Flat FluentValidation validator for <see cref="GetPaymentSummaryBalanceRequest"/> built-in input constraints.
/// </summary>
public class GetPaymentSummaryBalanceValidatorAsync : AbstractValidator<GetPaymentSummaryBalanceRequest>
{
    /// <summary>
    /// Initializes flat built-in validation rules for JWT email claim, pagination bounds, and required date filters.
    /// </summary>
    public GetPaymentSummaryBalanceValidatorAsync()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.GetEmail())
            .NotEmpty()
                .WithErrorCode(((int)EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_EMPTY_EMAIL).ToString())
                .WithMessage(EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_EMPTY_EMAIL.GetDescription())
            .EmailAddress()
                .WithErrorCode(((int)EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_INVALID_EMAIL).ToString())
                .WithMessage(EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_INVALID_EMAIL.GetDescription());

        RuleFor(x => x.Page)
            .GreaterThan(0)
                .WithErrorCode(((int)EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_INVALID_PAGE).ToString())
                .WithMessage(EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_INVALID_PAGE.GetDescription());

        RuleFor(x => x.PageSize)
            .GreaterThan(0)
                .WithErrorCode(((int)EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_INVALID_PAGE_SIZE).ToString())
                .WithMessage(EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_INVALID_PAGE_SIZE.GetDescription())
            .LessThanOrEqualTo(50)
                .WithErrorCode(((int)EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_INVALID_PAGE_SIZE).ToString())
                .WithMessage(EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_INVALID_PAGE_SIZE.GetDescription());

        RuleFor(x => x.FromDate)
            .NotNull()
                .WithErrorCode(((int)EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_EMPTY_FROM_DATE).ToString())
                .WithMessage(EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_EMPTY_FROM_DATE.GetDescription());

        RuleFor(x => x.ToDate)
            .NotNull()
                .WithErrorCode(((int)EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_EMPTY_TO_DATE).ToString())
                .WithMessage(EnumErrosApi.GETPAYMENTSUMMARYBALANCEASYNC_ANALYTICSSERVICE_400_EMPTY_TO_DATE.GetDescription());
    }
}
