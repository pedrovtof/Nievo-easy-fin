using Bogus;
using NievoEasyFin.Application.Interfaces.Request;

namespace NievoEasyFin.Tests.Build.Request;

/// <summary>
/// Fluent builder for <see cref="GetPaymentSummaryBalanceRequest"/> test fixtures.
/// </summary>
public class GetPaymentSummaryBalanceRequestBuilder : GetPaymentSummaryBalanceRequest
{
    private readonly Faker _faker = new("pt_BR");

    /// <summary>
    /// Initializes a valid default <see cref="GetPaymentSummaryBalanceRequestBuilder"/>.
    /// </summary>
    public GetPaymentSummaryBalanceRequestBuilder()
    {
        Page = 1;
        PageSize = 10;
        FromDate = new DateTime(2025, 5, 1);
        ToDate = new DateTime(2025, 6, 30);
        SetEmail(_faker.Person.Email);
    }

    public GetPaymentSummaryBalanceRequestBuilder WithEmail(string email)
    {
        SetEmail(email);
        return this;
    }

    public GetPaymentSummaryBalanceRequestBuilder WithEmptyEmail()
    {
        SetEmail(string.Empty);
        return this;
    }

    public GetPaymentSummaryBalanceRequestBuilder WithInvalidEmail()
    {
        SetEmail("invalid-email-format");
        return this;
    }

    public GetPaymentSummaryBalanceRequestBuilder WithPage(int page)
    {
        Page = page;
        return this;
    }

    public GetPaymentSummaryBalanceRequestBuilder WithInvalidPage()
    {
        Page = 0;
        return this;
    }

    public GetPaymentSummaryBalanceRequestBuilder WithPageSize(int pageSize)
    {
        PageSize = pageSize;
        return this;
    }

    public GetPaymentSummaryBalanceRequestBuilder WithInvalidPageSize()
    {
        PageSize = 0;
        return this;
    }

    public GetPaymentSummaryBalanceRequestBuilder WithPageSizeExceedingLimit()
    {
        PageSize = 51;
        return this;
    }

    public GetPaymentSummaryBalanceRequestBuilder WithFromDate(DateTime? fromDate)
    {
        FromDate = fromDate;
        return this;
    }

    public GetPaymentSummaryBalanceRequestBuilder WithNullFromDate()
    {
        FromDate = null;
        return this;
    }

    public GetPaymentSummaryBalanceRequestBuilder WithToDate(DateTime? toDate)
    {
        ToDate = toDate;
        return this;
    }

    public GetPaymentSummaryBalanceRequestBuilder WithNullToDate()
    {
        ToDate = null;
        return this;
    }

    public GetPaymentSummaryBalanceRequestBuilder WithDateRange(DateTime? fromDate, DateTime? toDate)
    {
        FromDate = fromDate;
        ToDate = toDate;
        return this;
    }

    public GetPaymentSummaryBalanceRequestBuilder WithUnexpectedQueryParameters(params string[] queryKeys)
    {
        SetUnexpectedQueryParameters(queryKeys);
        return this;
    }
}
