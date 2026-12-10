using FluentValidation;
using NievoEasyFin.Application.Interfaces.Enum;
using NievoEasyFin.Application.Interfaces.Request;

namespace NievoEasyFin.Application.Interfaces.Validator
{
    public class GetPaymentTransactionValidatorAsync : AbstractValidator<GetPaymentTransactionRequest>
    {
        public GetPaymentTransactionValidatorAsync()
        {
            RuleFor(x => x.Page)
                .Must(x => x > 0)
                    .WithErrorCode(((int)EnumErrosApi.GETPAYMENTTRANSACTION_CORESERVICE_400_INVALID_PAGE).ToString());

            RuleFor(x => x.PageSize)
                .Must(x => x > 0 && x <= 50)
                    .WithErrorCode(((int)EnumErrosApi.GETPAYMENTTRANSACTION_CORESERVICE_400_INVALID_PAGESIZE).ToString());
        }
    }
}
