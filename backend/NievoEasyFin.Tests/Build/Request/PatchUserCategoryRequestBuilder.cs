using Bogus;
using NievoEasyFin.Application.Interfaces.Request;

namespace NievoEasyFin.Tests.Build.Request;

/// <summary>
/// Fluent request builder for <see cref="PatchUserCategoryRequest"/>.
/// </summary>
public class PatchUserCategoryRequestBuilder : PatchUserCategoryRequest
{
    private readonly Faker _faker = new("pt_BR");

    /// <summary>
    /// Initializes a new instance with valid default values.
    /// </summary>
    public PatchUserCategoryRequestBuilder()
    {
        SetEmail(_faker.Person.Email);
        Id = _faker.Random.Int(1, 1000);
        Name = _faker.Commerce.Categories(1)[0];
        Description = _faker.Lorem.Sentence();
        Goal = null;
        ParentCategory = null;
    }

    public PatchUserCategoryRequestBuilder WithEmail(string email)
    {
        SetEmail(email);
        return this;
    }

    public PatchUserCategoryRequestBuilder WithId(int id)
    {
        Id = id;
        return this;
    }

    public PatchUserCategoryRequestBuilder WithName(string? name)
    {
        Name = name;
        return this;
    }

    public PatchUserCategoryRequestBuilder WithDescription(string? description)
    {
        Description = description;
        return this;
    }

    public PatchUserCategoryRequestBuilder WithGoal(int? goal)
    {
        Goal = goal;
        return this;
    }

    public PatchUserCategoryRequestBuilder WithParentCategory(int? parentCategory)
    {
        ParentCategory = parentCategory;
        return this;
    }

    /// <summary>
    /// Clears all optional updatable fields so tests can selectively configure individual fields.
    /// </summary>
    public PatchUserCategoryRequestBuilder WithNoFields()
    {
        Name = null;
        Description = null;
        Goal = null;
        ParentCategory = null;
        return this;
    }
}
