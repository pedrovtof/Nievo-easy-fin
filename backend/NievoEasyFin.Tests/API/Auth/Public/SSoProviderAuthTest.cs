using System.Text.Json;
using FluentAssertions;
using NievoEasyFin.Application.Infrastructure.Auth;
using NievoEasyFin.Tests.Mocks.Database;
using NievoEasyFin.Tests.Mocks.Fakers;
using NievoEasyFin.Tests.Mocks.Helpers;
using Xunit.Abstractions;

namespace NievoEasyFin.Tests.API.Auth.Public;

/// <summary>
/// Unit tests verifying per-instance <see cref="SSoProviderAuth"/> database context isolation
/// under sequential and concurrent execution.
/// </summary>
public class SSoProviderAuthTest
{
    private readonly ITestOutputHelper _output;

    static SSoProviderAuthTest()
    {
        TestEnvironment.Setup();
    }

    public SSoProviderAuthTest(ITestOutputHelper output)
    {
        _output = output;
    }

    private void LogPayload(string scenario, object payload)
    {
        var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions { WriteIndented = true });
        _output.WriteLine($"[PASS] {scenario}");
        _output.WriteLine($"Content: {json}");
    }

    [Fact(DisplayName = "SSoProviderAuth: Throws ArgumentNullException when AuthReplica is null")]
    public void Constructor_WhenAuthReplicaIsNull_ThrowsArgumentNullException()
    {
        // Act
        Action act = () => _ = new SSoProviderAuth(null!);

        // Assert
        var exception = act.Should().Throw<ArgumentNullException>().Which;
        exception.ParamName.Should().Be("authReplicaNodeDatabase");

        LogPayload(nameof(Constructor_WhenAuthReplicaIsNull_ThrowsArgumentNullException), new
        {
            exceptionType = exception.GetType().Name,
            paramName = exception.ParamName
        });
    }

    [Fact(DisplayName = "SSoProviderAuth: Instantiating with empty replica does not overwrite existing instance context")]
    public async Task GetProviderByNameAsync_WhenSecondInstanceUsesEmptyReplica_DoesNotOverwriteFirstInstanceContext()
    {
        // Arrange
        var (populatedOrigin, populatedReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var provider = SsoProviderEntityFaker.Create().Generate();
        provider.Id = 1;
        provider.Name = "google";
        provider.Active = true;
        populatedOrigin.SsoProvider.Add(provider);
        await populatedOrigin.SaveChangesAsync();

        var firstAuth = new SSoProviderAuth(populatedReplica);

        var (_, emptyReplica) = DbContextMockFactory.CreateSharedAuthContexts();
        var secondAuth = new SSoProviderAuth(emptyReplica);

        // Act
        var firstResult = await firstAuth.GetProviderByNameAsync("google");
        var secondResult = await secondAuth.GetProviderByNameAsync("google");

        // Assert
        firstResult.Should().NotBeNull();
        firstResult.Id.Should().Be(1);
        firstResult.Name.Should().Be("google");
        firstResult.Active.Should().BeTrue();
        secondResult.Should().BeNull();

        LogPayload(nameof(GetProviderByNameAsync_WhenSecondInstanceUsesEmptyReplica_DoesNotOverwriteFirstInstanceContext), new
        {
            firstInstanceProvider = firstResult.Name,
            firstInstanceProviderId = firstResult.Id,
            secondInstanceProvider = secondResult?.Name
        });
    }

    [Fact(DisplayName = "SSoProviderAuth: Concurrent instances keep isolated AuthReplica contexts under Task.WhenAll")]
    public async Task GetProviderByNameAsync_WhenMultipleInstancesRunConcurrently_MaintainsInstanceIsolation()
    {
        // Arrange
        const int pairCount = 25;
        var tasks = new List<Task<(bool ExpectedFound, bool ActualFound)>>(pairCount * 2);

        for (var i = 0; i < pairCount; i++)
        {
            var (populatedOrigin, populatedReplica) = DbContextMockFactory.CreateSharedAuthContexts();
            var provider = SsoProviderEntityFaker.Create().Generate();
            provider.Id = 1;
            provider.Name = "google";
            provider.Active = true;
            populatedOrigin.SsoProvider.Add(provider);
            await populatedOrigin.SaveChangesAsync();

            var populatedAuth = new SSoProviderAuth(populatedReplica);

            var (_, emptyReplica) = DbContextMockFactory.CreateSharedAuthContexts();
            var emptyAuth = new SSoProviderAuth(emptyReplica);

            tasks.Add(Task.Run(async () =>
            {
                await Task.Yield();
                var found = await populatedAuth.GetProviderByNameAsync("google");
                return (ExpectedFound: true, ActualFound: found != null && found.Name == "google" && found.Active);
            }));

            tasks.Add(Task.Run(async () =>
            {
                await Task.Yield();
                var found = await emptyAuth.GetProviderByNameAsync("google");
                return (ExpectedFound: false, ActualFound: found != null);
            }));
        }

        // Act
        var results = await Task.WhenAll(tasks);

        // Assert
        results.Should().HaveCount(pairCount * 2);
        results.Should().OnlyContain(r => r.ExpectedFound == r.ActualFound);

        LogPayload(nameof(GetProviderByNameAsync_WhenMultipleInstancesRunConcurrently_MaintainsInstanceIsolation), new
        {
            totalConcurrentChecks = results.Length,
            populatedFoundCount = results.Count(r => r.ExpectedFound && r.ActualFound),
            emptyNotFoundCount = results.Count(r => !r.ExpectedFound && !r.ActualFound)
        });
    }
}
