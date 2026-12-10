using Bogus;
using NievoEasyFin.Application.Data.Entities;

namespace NievoEasyFin.Tests.Mocks.Fakers;

/// <summary>
/// Bogus faker factory for <see cref="SchedulerTypeEntity"/>.
/// </summary>
public static class SchedulerTypeEntityFaker
{
    private static int _nextId;

    /// <summary>
    /// Creates a configured faker generating valid active <see cref="SchedulerTypeEntity"/> instances
    /// with thread-safe, collision-free primary key identifiers.
    /// </summary>
    public static Faker<SchedulerTypeEntity> Create()
    {
        return new Faker<SchedulerTypeEntity>()
            .RuleFor(st => st.Id, _ => Interlocked.Increment(ref _nextId))
            .RuleFor(st => st.Name, f => f.Commerce.ProductName())
            .RuleFor(st => st.Description, f => f.Commerce.ProductDescription())
            .RuleFor(st => st.CronTab, f => "0 0 * * *")
            .RuleFor(st => st.Active, true)
            .RuleFor(st => st.CreatedAt, f => f.Date.Recent())
            .RuleFor(st => st.UpdatedAt, f => f.Date.Recent());
    }
}
