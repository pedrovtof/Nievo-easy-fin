using Bogus;
using NievoEasyFin.Application.Interfaces.Request;

namespace NievoEasyFin.Tests.Build.Request;

/// <summary>
/// Fluent request builder for <see cref="DeleteUserGoalRequest"/>.
/// </summary>
public class DeleteUserGoalRequestBuilder : DeleteUserGoalRequest
{
    private readonly Faker _faker = new("pt_BR");

    /// <summary>
    /// Initializes a new instance with valid default values.
    /// </summary>
    public DeleteUserGoalRequestBuilder()
    {
        SetEmail(_faker.Person.Email);
        Id = _faker.Random.Int(1, 1000);
    }

    /// <summary>
    /// Sets the authenticated user email claim.
    /// </summary>
    public DeleteUserGoalRequestBuilder WithEmail(string email)
    {
        SetEmail(email);
        return this;
    }

    /// <summary>
    /// Sets the financial goal identifier.
    /// </summary>
    public DeleteUserGoalRequestBuilder WithId(int id)
    {
        Id = id;
        return this;
    }
}
