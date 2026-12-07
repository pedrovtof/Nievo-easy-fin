using Bogus;
using NievoEasyFin.Application.Interfaces.Request;

namespace NievoEasyFin.Tests.Build.Request;

/// <summary>
/// Fluent request builder for <see cref="PutUserCardRequest"/>.
/// </summary>
public class PutUserCardRequestBuilder : PutUserCardRequest
{
    private readonly Faker _faker = new("pt_BR");

    /// <summary>
    /// Initializes a new instance with valid default values.
    /// </summary>
    public PutUserCardRequestBuilder()
    {
        SetEmail(_faker.Person.Email);
        Id = _faker.Random.Int(1, 1000);
        CardUserName = _faker.Finance.AccountName();
        ExpireAt = DateTime.Today.AddMonths(6);
    }

    public PutUserCardRequestBuilder WithEmail(string email)
    {
        SetEmail(email);
        return this;
    }

    public PutUserCardRequestBuilder WithId(int id)
    {
        Id = id;
        return this;
    }

    public PutUserCardRequestBuilder WithCardUserName(string cardUserName)
    {
        CardUserName = cardUserName;
        return this;
    }

    public PutUserCardRequestBuilder WithExpireAt(DateTime expireAt)
    {
        ExpireAt = expireAt;
        return this;
    }
}
