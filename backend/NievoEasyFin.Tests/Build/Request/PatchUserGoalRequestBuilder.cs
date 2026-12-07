using Bogus;
using NievoEasyFin.Application.Interfaces.Request;

namespace NievoEasyFin.Tests.Build.Request;

/// <summary>
/// Fluent request builder for <see cref="PatchUserGoalRequest"/>.
/// </summary>
public class PatchUserGoalRequestBuilder : PatchUserGoalRequest
{
    private readonly Faker _faker = new("pt_BR");

    /// <summary>
    /// Initializes a new instance with valid default values.
    /// </summary>
    public PatchUserGoalRequestBuilder()
    {
        SetEmail(_faker.Person.Email);
        Id = _faker.Random.Int(1, 1000);
        Name = _faker.Commerce.Department();
        Description = _faker.Lorem.Sentence();
        Amount = _faker.Random.Int(10, 100);
        ExpireAt = DateTime.Today.AddMonths(3);
        IsPercent = false;
    }

    public PatchUserGoalRequestBuilder WithEmail(string email)
    {
        SetEmail(email);
        return this;
    }

    public PatchUserGoalRequestBuilder WithId(int id)
    {
        Id = id;
        return this;
    }

    public PatchUserGoalRequestBuilder WithName(string? name)
    {
        Name = name;
        return this;
    }

    public PatchUserGoalRequestBuilder WithDescription(string? description)
    {
        Description = description;
        return this;
    }

    public PatchUserGoalRequestBuilder WithAmount(int? amount)
    {
        Amount = amount;
        return this;
    }

    public PatchUserGoalRequestBuilder WithExpireAt(DateTime? expireAt)
    {
        ExpireAt = expireAt;
        return this;
    }

    public PatchUserGoalRequestBuilder WithIsPercent(bool? isPercent)
    {
        IsPercent = isPercent;
        return this;
    }

    /// <summary>
    /// Clears all optional updatable fields so tests can selectively configure individual fields.
    /// </summary>
    public PatchUserGoalRequestBuilder WithNoFields()
    {
        Name = null;
        Description = null;
        Amount = null;
        ExpireAt = null;
        IsPercent = null;
        return this;
    }
}
