using System.Globalization;
using Bogus;
using NievoEasyFin.Application.Interfaces.Enum;
using NievoEasyFin.Application.Interfaces.Request;

namespace NievoEasyFin.Tests.Build.Request;

/// <summary>
/// Fluent builder for <see cref="GetPaymentSummaryGoalsRequest"/> test fixtures.
/// </summary>
public class GetPaymentSummaryGoalsRequestBuilder : GetPaymentSummaryGoalsRequest
{
    private readonly Faker _faker = new("pt_BR");

    /// <summary>
    /// Initializes a valid default <see cref="GetPaymentSummaryGoalsRequestBuilder"/>
    /// with a two-month period window anchored to the current UTC month.
    /// </summary>
    public GetPaymentSummaryGoalsRequestBuilder()
    {
        var nowUtc = DateTime.UtcNow;
        var currentMonth = new DateTime(nowUtc.Year, nowUtc.Month, 1);

        Page = 1;
        PageSize = 10;
        TransactionStatusId = null;
        TransactionSituationId = null;
        StartPeriod = currentMonth.AddMonths(-1).ToString("yyyy-MM", CultureInfo.InvariantCulture);
        EndPeriod = currentMonth.ToString("yyyy-MM", CultureInfo.InvariantCulture);
        SetEmail(_faker.Person.Email);
    }

    public GetPaymentSummaryGoalsRequestBuilder WithEmail(string email)
    {
        SetEmail(email);
        return this;
    }

    public GetPaymentSummaryGoalsRequestBuilder WithEmptyEmail()
    {
        SetEmail(string.Empty);
        return this;
    }

    public GetPaymentSummaryGoalsRequestBuilder WithInvalidEmail()
    {
        SetEmail("invalid-email-format");
        return this;
    }

    public GetPaymentSummaryGoalsRequestBuilder WithPage(int page)
    {
        Page = page;
        return this;
    }

    public GetPaymentSummaryGoalsRequestBuilder WithInvalidPage()
    {
        Page = 0;
        return this;
    }

    public GetPaymentSummaryGoalsRequestBuilder WithPageSize(int pageSize)
    {
        PageSize = pageSize;
        return this;
    }

    public GetPaymentSummaryGoalsRequestBuilder WithInvalidPageSize()
    {
        PageSize = 0;
        return this;
    }

    public GetPaymentSummaryGoalsRequestBuilder WithPageSizeExceedingLimit()
    {
        PageSize = 51;
        return this;
    }

    public GetPaymentSummaryGoalsRequestBuilder WithTransactionStatusId(EnumTransactionStatus? statusId)
    {
        TransactionStatusId = statusId;
        return this;
    }

    public GetPaymentSummaryGoalsRequestBuilder WithInvalidTransactionStatusId()
    {
        TransactionStatusId = (EnumTransactionStatus)999;
        return this;
    }

    public GetPaymentSummaryGoalsRequestBuilder WithTransactionSituationId(EnumTransactionSituation? situationId)
    {
        TransactionSituationId = situationId;
        return this;
    }

    public GetPaymentSummaryGoalsRequestBuilder WithInvalidTransactionSituationId()
    {
        TransactionSituationId = (EnumTransactionSituation)999;
        return this;
    }

    public GetPaymentSummaryGoalsRequestBuilder WithStartPeriod(string? startPeriod)
    {
        StartPeriod = startPeriod;
        return this;
    }

    public GetPaymentSummaryGoalsRequestBuilder WithEmptyStartPeriod()
    {
        StartPeriod = string.Empty;
        return this;
    }

    public GetPaymentSummaryGoalsRequestBuilder WithInvalidStartPeriod(string invalidValue = "2025-13")
    {
        StartPeriod = invalidValue;
        return this;
    }

    public GetPaymentSummaryGoalsRequestBuilder WithEndPeriod(string? endPeriod)
    {
        EndPeriod = endPeriod;
        return this;
    }

    public GetPaymentSummaryGoalsRequestBuilder WithEmptyEndPeriod()
    {
        EndPeriod = string.Empty;
        return this;
    }

    public GetPaymentSummaryGoalsRequestBuilder WithInvalidEndPeriod(string invalidValue = "2025/06")
    {
        EndPeriod = invalidValue;
        return this;
    }

    public GetPaymentSummaryGoalsRequestBuilder WithPeriodRange(string? startPeriod, string? endPeriod)
    {
        StartPeriod = startPeriod;
        EndPeriod = endPeriod;
        return this;
    }

    public GetPaymentSummaryGoalsRequestBuilder WithUnexpectedQueryParameters(params string[] queryKeys)
    {
        SetUnexpectedQueryParameters(queryKeys);
        return this;
    }
}
