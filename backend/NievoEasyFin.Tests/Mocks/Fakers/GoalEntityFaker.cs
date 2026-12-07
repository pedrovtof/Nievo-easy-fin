using Bogus;
using NievoEasyFin.Application.Data.Entities;

namespace NievoEasyFin.Tests.Mocks.Fakers;

/// <summary>
/// Bogus faker factory for <see cref="GoalEntity"/>.
/// </summary>
public static class GoalEntityFaker
{
    /// <summary>
    /// Creates a configured faker generating valid active <see cref="GoalEntity"/> instances.
    /// </summary>
    public static Faker<GoalEntity> Create()
    {
        return new Faker<GoalEntity>()
            .RuleFor(g => g.Id, f => f.IndexFaker + 1)
            .RuleFor(g => g.Name, f => f.Commerce.Department())
            .RuleFor(g => g.Description, f => f.Commerce.ProductDescription())
            .RuleFor(g => g.Active, true)
            .RuleFor(g => g.UserId, f => f.Random.Int(1, 1000))
            .RuleFor(g => g.Amount, f => f.Random.Int(100, 10000))
            .RuleFor(g => g.IsPercent, false)
            .RuleFor(g => g.ExpireAt, f => f.Date.Future().Date)
            .RuleFor(g => g.CreatedAt, f => f.Date.Recent())
            .RuleFor(g => g.UpdatedAt, f => f.Date.Recent());
    }
}
