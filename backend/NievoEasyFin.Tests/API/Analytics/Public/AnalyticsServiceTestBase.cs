using System.Globalization;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using NievoEasyFin.Application.Data.Context.Database;
using NievoEasyFin.Application.Models;
using NievoEasyFin.Application.Services.Base;
using NievoEasyFin.Tests.API.Core.Public;
using NievoEasyFin.Tests.Mocks.Helpers;
using NSubstitute;
using Xunit.Abstractions;

namespace NievoEasyFin.Tests.API.Analytics.Public;

/// <summary>
/// Base fixture for Analytics service tests providing in-memory SQLite contexts configured with
/// PostgreSQL-compatible <c>TO_CHAR</c> function, ISO timestamp collation, and numeric decimal precision.
/// </summary>
public abstract class AnalyticsServiceTestBase : IDisposable
{
    private class SqliteDecimalTypeHandler : Dapper.SqlMapper.TypeHandler<decimal>
    {
        public override void SetValue(System.Data.IDbDataParameter parameter, decimal value)
            => parameter.Value = value;

        public override decimal Parse(object value) => value switch
        {
            double d => decimal.Parse(d.ToString("G15", CultureInfo.InvariantCulture), CultureInfo.InvariantCulture),
            float f => decimal.Parse(f.ToString("G7", CultureInfo.InvariantCulture), CultureInfo.InvariantCulture),
            _ => Convert.ToDecimal(value, CultureInfo.InvariantCulture)
        };
    }

    static AnalyticsServiceTestBase()
    {
        Dapper.SqlMapper.AddTypeHandler(new SqliteDecimalTypeHandler());
    }

    private readonly List<SqliteConnection> _connections = new();
    protected readonly ITestOutputHelper Output;

    protected AnalyticsServiceTestBase(ITestOutputHelper output)
    {
        Output = output;
        TestEnvironment.Setup();
    }

    public void Dispose()
    {
        foreach (var connection in _connections)
        {
            connection.Dispose();
        }
        _connections.Clear();
    }

    /// <summary>
    /// Creates shared in-memory SQLite <see cref="CoreOrigin"/> (used strictly for test data seeding)
    /// and <see cref="CoreReplica"/> (injected into Analytics read-only models) contexts with PostgreSQL
    /// <c>TO_CHAR</c> support and <c>NUMERIC</c> amount precision.
    /// </summary>
    /// <returns>A tuple containing the seed origin context and read-replica context.</returns>
    protected (CoreOrigin, CoreReplica) CreateSharedAnalyticsCoreContexts()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        _connections.Add(connection);

        RegisterPostgresCompatibilityHelpers(connection);

        using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = "ATTACH DATABASE ':memory:' AS payment; ATTACH DATABASE ':memory:' AS goals;";
            cmd.ExecuteNonQuery();
        }

        var optionsOrigin = new DbContextOptionsBuilder<CoreOrigin>().UseSqlite(connection).Options;
        var optionsReplica = new DbContextOptionsBuilder<CoreReplica>().UseSqlite(connection).Options;
        var configuration = Substitute.For<IConfiguration>();

        var origin = new CoreOriginTest(optionsOrigin, configuration);
        var replica = new CoreReplicaTest(optionsReplica, configuration);

        origin.Database.EnsureCreated();

        using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS goals.goals (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    name TEXT,
                    description TEXT,
                    active INTEGER,
                    user_id INTEGER,
                    amount INTEGER,
                    is_percent INTEGER,
                    expire_at TEXT,
                    created_at TEXT,
                    updated_at TEXT
                );
                CREATE TABLE IF NOT EXISTS goals.category (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    name TEXT,
                    description TEXT,
                    active INTEGER,
                    user_id INTEGER,
                    goal_id INTEGER,
                    parent_category INTEGER,
                    created_at TEXT,
                    updated_at TEXT
                );
                CREATE TABLE IF NOT EXISTS payment.""transaction"" (
                    id TEXT PRIMARY KEY,
                    name TEXT,
                    description TEXT,
                    user_id INTEGER,
                    transaction_status_id INTEGER,
                    categorie_id INTEGER,
                    pay_date TEXT COLLATE ISO_DATETIME,
                    amount REAL,
                    card_id INTEGER,
                    bank_id INTEGER,
                    transaction_type_id INTEGER,
                    scheduler_id INTEGER,
                    created_at TEXT,
                    updated_at TEXT,
                    transaction_situation_id INTEGER
                );
            ";
            cmd.ExecuteNonQuery();
        }

        return (origin, replica);
    }

    /// <summary>
    /// Registers PostgreSQL-compatible SQLite helpers (<c>TO_CHAR</c> and <c>ISO_DATETIME</c> collation)
    /// on the specified in-memory SQLite connection.
    /// </summary>
    /// <param name="connection">Open SQLite test connection.</param>
    public static void RegisterPostgresCompatibilityHelpers(SqliteConnection connection)
    {
        connection.CreateFunction<string?, string?, string?>("TO_CHAR", (rawValue, format) =>
        {
            if (string.IsNullOrWhiteSpace(rawValue))
                return null;

            if (!DateTime.TryParse(rawValue, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var parsedDate))
                return rawValue;

            return format switch
            {
                "YYYY-MM-DD" => parsedDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                "YYYY-MM" => parsedDate.ToString("yyyy-MM", CultureInfo.InvariantCulture),
                _ => throw new NotSupportedException($"Unsupported TO_CHAR format '{format}' in SQLite test helper.")
            };
        });

        connection.CreateCollation("ISO_DATETIME", (left, right) =>
        {
            if (left == right)
                return 0;
            if (left is null)
                return -1;
            if (right is null)
                return 1;

            if (DateTime.TryParse(left, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var leftDate)
                && DateTime.TryParse(right, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var rightDate))
            {
                return DateTime.Compare(leftDate, rightDate);
            }

            return string.CompareOrdinal(left, right);
        });
    }

    /// <summary>
    /// Copies seeded transaction records from EF Core's main SQLite schema into the attached <c>payment</c> schema
    /// so Dapper queries against <c>payment."transaction"</c> observe all seeded rows.
    /// </summary>
    /// <param name="origin">Seeded Core context sharing the in-memory SQLite connection.</param>
    protected async Task SyncAnalyticsTransactionsAsync(CoreOrigin origin)
    {
        var connection = origin.Database.GetDbConnection();
        if (connection.State != System.Data.ConnectionState.Open)
            await connection.OpenAsync();

        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"INSERT OR REPLACE INTO payment.""transaction"" SELECT * FROM main.""transaction"";";
        await cmd.ExecuteNonQueryAsync();
    }

    /// <summary>
    /// Copies seeded goals, categories, and transactions from EF Core's main SQLite schema into the attached
    /// <c>goals</c> and <c>payment</c> schemas so Dapper queries against <c>goals.goals</c>, <c>goals.category</c>,
    /// and <c>payment."transaction"</c> observe all seeded rows.
    /// </summary>
    /// <param name="origin">Seeded Core context sharing the in-memory SQLite connection.</param>
    protected async Task SyncAnalyticsGoalsAndTransactionsAsync(CoreOrigin origin)
    {
        var connection = origin.Database.GetDbConnection();
        if (connection.State != System.Data.ConnectionState.Open)
            await connection.OpenAsync();

        using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            INSERT OR REPLACE INTO goals.goals SELECT * FROM main.goals;
            INSERT OR REPLACE INTO goals.category SELECT * FROM main.category;
            INSERT OR REPLACE INTO payment.""transaction"" SELECT * FROM main.""transaction"";
        ";
        await cmd.ExecuteNonQueryAsync();
    }

    /// <summary>
    /// Instantiates <see cref="AnalyticsPaymentService"/> using strictly read-replica database contexts.
    /// </summary>
    /// <param name="authReplica">Auth read-replica context.</param>
    /// <param name="coreReplica">Core read-replica context.</param>
    /// <returns>Configured <see cref="AnalyticsPaymentService"/>.</returns>
    protected AnalyticsPaymentService CreateAnalyticsPaymentService(AuthReplica authReplica, CoreReplica coreReplica)
    {
        var userModel = new AnalyticsUserModel(authReplica);
        var transactionModel = new AnalyticsTransactionModel(coreReplica);
        return new AnalyticsPaymentService(userModel, transactionModel);
    }

    /// <summary>
    /// Instantiates <see cref="AnalyticsPaymentService"/> using strictly read-replica database contexts
    /// and a deterministic UTC clock provider for time-boundary tests.
    /// </summary>
    /// <param name="authReplica">Auth read-replica context.</param>
    /// <param name="coreReplica">Core read-replica context.</param>
    /// <param name="utcNowProvider">Deterministic UTC clock delegate.</param>
    /// <returns>Configured <see cref="AnalyticsPaymentService"/>.</returns>
    protected AnalyticsPaymentService CreateAnalyticsPaymentService(
        AuthReplica authReplica,
        CoreReplica coreReplica,
        Func<DateTime> utcNowProvider)
    {
        var userModel = new AnalyticsUserModel(authReplica);
        var transactionModel = new AnalyticsTransactionModel(coreReplica);
        return new AnalyticsPaymentService(userModel, transactionModel, utcNowProvider);
    }

    /// <summary>
    /// Writes test scenario status, HTTP status code, and serialized payload to xUnit test output.
    /// </summary>
    /// <param name="scenario">Name of the executed test scenario.</param>
    /// <param name="result">Action result returned by the endpoint or service.</param>
    /// <param name="passed">Indicates whether assertions succeeded.</param>
    protected void LogTestResult(string scenario, IActionResult result, bool passed)
    {
        var objectResult = result as ObjectResult;
        var statusCode = objectResult?.StatusCode ?? (result as StatusCodeResult)?.StatusCode;
        var payloadJson = JsonSerializer.Serialize(
            objectResult?.Value,
            new JsonSerializerOptions { WriteIndented = true }
        );

        Output.WriteLine($"[{(passed ? "PASS" : "FAIL")}] {scenario}");
        Output.WriteLine($"StatusCode: {statusCode}");
        Output.WriteLine($"Content: {payloadJson}");
    }
}
