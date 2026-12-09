using Bogus;
using NievoEasyFin.Application.Interfaces.Request;

namespace NievoEasyFin.Tests.Build.Request;

/// <summary>
/// Fluent request builder for <see cref="DeleteUserCardRequest"/>.
/// </summary>
public class DeleteUserCardRequestBuilder : DeleteUserCardRequest
{
    private readonly Faker _faker = new("pt_BR");

    /// <summary>
    /// Initializes a new instance with valid default values.
    /// </summary>
    public DeleteUserCardRequestBuilder()
    {
        SetEmail(_faker.Person.Email);
        UserBankCardId = _faker.Random.Int(1, 1000);
    }

    /// <summary>
    /// Sets the authenticated user email claim.
    /// </summary>
    public DeleteUserCardRequestBuilder WithEmail(string email)
    {
        SetEmail(email);
        return this;
    }

    /// <summary>
    /// Sets the user bank card identifier.
    /// </summary>
    public DeleteUserCardRequestBuilder WithUserBankCardId(int userBankCardId)
    {
        UserBankCardId = userBankCardId;
        return this;
    }
}
