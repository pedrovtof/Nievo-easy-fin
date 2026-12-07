using Bogus;
using NievoEasyFin.Application.Interfaces.Request;

namespace NievoEasyFin.Tests.Build.Request;

/// <summary>
/// Fluent request builder for <see cref="PatchPaymentTransactionRequest"/>.
/// </summary>
public class PatchPaymentTransactionRequestBuilder : PatchPaymentTransactionRequest
{
    private readonly Faker _faker = new("pt_BR");

    /// <summary>
    /// Initializes a new instance with valid default values.
    /// </summary>
    public PatchPaymentTransactionRequestBuilder()
    {
        SetEmail(_faker.Person.Email);
        Id = Guid.NewGuid();
        Name = _faker.Commerce.ProductName();
        Description = _faker.Lorem.Sentence();
        TransactionStatus = 1;
        TransactionSituation = 1;
        CategoryName = "Alimentacao";
        PayDate = DateTime.Today;
        Amount = 150.50m;
        Bank = 1;
        Card = 1;
        TransactionType = 1;
        Scheduler = 1;
    }

    public PatchPaymentTransactionRequestBuilder WithEmail(string email)
    {
        SetEmail(email);
        return this;
    }

    public PatchPaymentTransactionRequestBuilder WithId(Guid id)
    {
        Id = id;
        return this;
    }

    public PatchPaymentTransactionRequestBuilder WithTransactionStatus(int? status)
    {
        TransactionStatus = status;
        return this;
    }

    public PatchPaymentTransactionRequestBuilder WithTransactionSituation(int? situation)
    {
        TransactionSituation = situation;
        return this;
    }

    public PatchPaymentTransactionRequestBuilder WithCategoryName(string? categoryName)
    {
        CategoryName = categoryName;
        return this;
    }

    public PatchPaymentTransactionRequestBuilder WithPayDate(DateTime? payDate)
    {
        PayDate = payDate;
        return this;
    }

    public PatchPaymentTransactionRequestBuilder WithAmount(decimal? amount)
    {
        Amount = amount;
        return this;
    }

    public PatchPaymentTransactionRequestBuilder WithBank(int? bank)
    {
        Bank = bank;
        return this;
    }

    public PatchPaymentTransactionRequestBuilder WithCard(int? card)
    {
        Card = card;
        return this;
    }

    public PatchPaymentTransactionRequestBuilder WithTransactionType(int? type)
    {
        TransactionType = type;
        return this;
    }

    public PatchPaymentTransactionRequestBuilder WithScheduler(int? scheduler)
    {
        Scheduler = scheduler;
        return this;
    }

    public PatchPaymentTransactionRequestBuilder WithName(string? name)
    {
        Name = name;
        return this;
    }

    public PatchPaymentTransactionRequestBuilder WithDescription(string? description)
    {
        Description = description;
        return this;
    }

    /// <summary>
    /// Clears all optional updatable fields so tests can selectively configure individual fields.
    /// </summary>
    public PatchPaymentTransactionRequestBuilder WithNoFields()
    {
        TransactionStatus = null;
        TransactionSituation = null;
        CategoryName = null;
        PayDate = null;
        Amount = null;
        Bank = null;
        Card = null;
        TransactionType = null;
        Scheduler = null;
        Name = null;
        Description = null;
        return this;
    }
}
