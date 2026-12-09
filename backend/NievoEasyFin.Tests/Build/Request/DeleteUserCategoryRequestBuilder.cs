using Bogus;
using NievoEasyFin.Application.Interfaces.Request;

namespace NievoEasyFin.Tests.Build.Request;

/// <summary>
/// Fluent request builder for <see cref="DeleteUserCategoryRequest"/>.
/// </summary>
public class DeleteUserCategoryRequestBuilder : DeleteUserCategoryRequest
{
    private readonly Faker _faker = new("pt_BR");

    /// <summary>
    /// Initializes a new instance with valid default values.
    /// </summary>
    public DeleteUserCategoryRequestBuilder()
    {
        SetEmail(_faker.Person.Email);
        Id = _faker.Random.Int(1, 1000);
    }

    /// <summary>
    /// Sets the authenticated user email claim.
    /// </summary>
    public DeleteUserCategoryRequestBuilder WithEmail(string email)
    {
        SetEmail(email);
        return this;
    }

    /// <summary>
    /// Sets the category identifier.
    /// </summary>
    public DeleteUserCategoryRequestBuilder WithId(int id)
    {
        Id = id;
        return this;
    }
}
