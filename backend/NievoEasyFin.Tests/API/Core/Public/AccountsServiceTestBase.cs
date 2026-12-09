using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;
using NievoEasyFin.Application.Data.Context.Database;
using NievoEasyFin.Application.Data.Entities;
using NievoEasyFin.Application.Models;
using NievoEasyFin.Application.Services.Base;
using NievoEasyFin.Tests.Mocks.Helpers;
using StackExchange.Redis;
using NSubstitute;
using Xunit.Abstractions;

namespace NievoEasyFin.Tests.API.Core.Public;

public class CoreOriginTest : CoreOrigin
{
    public CoreOriginTest(DbContextOptions<CoreOrigin> options, IConfiguration configuration) : base(options, configuration) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entity.GetProperties())
            {
                property.SetColumnType(null);
            }
        }
        modelBuilder.Entity<UsersAcceptedTermsEntity>().Ignore(e => e.RequestDetails);
    }
}

public class CoreReplicaTest : CoreReplica
{
    public CoreReplicaTest(DbContextOptions<CoreReplica> options, IConfiguration configuration) : base(options, configuration) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entity.GetProperties())
            {
                property.SetColumnType(null);
            }
        }
        modelBuilder.Entity<UsersAcceptedTermsEntity>().Ignore(e => e.RequestDetails);
    }
}

public abstract class AccountsServiceTestBase : IDisposable
{
    private class SqliteGuidTypeHandler : Dapper.SqlMapper.TypeHandler<Guid>
    {
        public override void SetValue(System.Data.IDbDataParameter parameter, Guid value)
            => parameter.Value = value.ToString();

        public override Guid Parse(object value)
            => Guid.Parse(value.ToString()!);
    }

    private class SqliteDateTimeTypeHandler : Dapper.SqlMapper.TypeHandler<DateTime>
    {
        public override void SetValue(System.Data.IDbDataParameter parameter, DateTime value)
            => parameter.Value = value.ToString("O");

        public override DateTime Parse(object value)
        {
            if (value is DateTime dt) return dt;
            if (value is long yr && yr >= 1900 && yr <= 3000) return new DateTime((int)yr, 1, 1);
            return DateTime.Parse(value.ToString()!);
        }
    }

    static AccountsServiceTestBase()
    {
        Dapper.SqlMapper.AddTypeHandler(new SqliteGuidTypeHandler());
        Dapper.SqlMapper.AddTypeHandler(new SqliteDateTimeTypeHandler());
    }

    private SqliteConnection _connection;
    protected readonly ITestOutputHelper Output;

    protected AccountsServiceTestBase(ITestOutputHelper output)
    {
        Output = output;
        TestEnvironment.Setup();
    }

    public void Dispose()
    {
        _connection?.Dispose();
    }

    protected (CoreOrigin, CoreReplica) CreateSharedCoreContexts()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        using (var cmd = _connection.CreateCommand())
        {
            cmd.CommandText = "ATTACH DATABASE ':memory:' AS user_details; ATTACH DATABASE ':memory:' AS journey; ATTACH DATABASE ':memory:' AS accounts; ATTACH DATABASE ':memory:' AS goals; ATTACH DATABASE ':memory:' AS payment;";
            cmd.ExecuteNonQuery();
        }

        var optionsOrigin = new DbContextOptionsBuilder<CoreOrigin>().UseSqlite(_connection).Options;
        var optionsReplica = new DbContextOptionsBuilder<CoreReplica>().UseSqlite(_connection).Options;

        var configuration = Substitute.For<IConfiguration>();

        var origin = new CoreOriginTest(optionsOrigin, configuration);
        var replica = new CoreReplicaTest(optionsReplica, configuration);

        origin.Database.EnsureCreated();

        using (var cmd = _connection.CreateCommand())
        {
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS accounts.bank (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    name TEXT,
                    bank_type INTEGER,
                    active INTEGER,
                    created_at TEXT,
                    updated_at TEXT
                );
                CREATE TABLE IF NOT EXISTS accounts.bank_type (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    name TEXT,
                    description TEXT,
                    active INTEGER,
                    created_at TEXT,
                    updated_at TEXT
                );
                CREATE TABLE IF NOT EXISTS accounts.user_bank (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    nick_name TEXT,
                    user_id INTEGER,
                    bank_id INTEGER,
                    active INTEGER,
                    created_at TEXT,
                    updated_at TEXT
                );
                CREATE TABLE IF NOT EXISTS accounts.bank_card (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    bank_id INTEGER,
                    name TEXT,
                    card_type INTEGER,
                    active INTEGER,
                    created_at TEXT,
                    updated_at TEXT,
                    flag_id INTEGER
                );
                CREATE TABLE IF NOT EXISTS accounts.bank_card_type (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    name TEXT,
                    description TEXT,
                    active INTEGER,
                    created_at TEXT,
                    updated_at TEXT
                );
                CREATE TABLE IF NOT EXISTS accounts.bank_card_flag (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    name TEXT,
                    description TEXT,
                    active INTEGER,
                    created_at TEXT,
                    updated_at TEXT
                );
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
                CREATE TABLE IF NOT EXISTS payment.transaction_status (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    name TEXT,
                    description TEXT,
                    active INTEGER,
                    created_at TEXT,
                    updated_at TEXT
                );
                CREATE TABLE IF NOT EXISTS payment.transaction_type (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    name TEXT,
                    description TEXT,
                    active INTEGER,
                    created_at TEXT,
                    updated_at TEXT
                );
                CREATE TABLE IF NOT EXISTS payment.scheduler_type (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    name TEXT,
                    description TEXT,
                    cron_tab TEXT,
                    active INTEGER,
                    created_at TEXT,
                    updated_at TEXT
                );
                CREATE TABLE IF NOT EXISTS payment.transaction_situation (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    name TEXT,
                    description TEXT,
                    active INTEGER,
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
                    pay_date TEXT,
                    amount INTEGER,
                    card_id INTEGER,
                    bank_id INTEGER,
                    transaction_type_id INTEGER,
                    scheduler_id INTEGER,
                    created_at TEXT,
                    updated_at TEXT,
                    transaction_situation_id INTEGER
                );
                CREATE TABLE IF NOT EXISTS accounts.user_bank_card (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    bank_id INTEGER,
                    name TEXT,
                    card_id INTEGER,
                    active INTEGER,
                    user_id INTEGER,
                    expired_at TEXT,
                    created_at TEXT,
                    updated_at TEXT
                );
            ";
            cmd.ExecuteNonQuery();
        }

        return (origin, replica);
    }

    protected BankService CreateBankService(CoreOrigin origin, CoreReplica replica, AuthOrigin? authOrigin = null, AuthReplica? authReplica = null)
    {
        var bankModel = new BankModel(origin, replica);
        var bankTypeModel = new BankTypeModel(origin, replica);
        var bankCardModel = new BankCardModel(origin, replica);
        var bankCardTypeModel = new BankCardTypeModel(origin, replica);
        var bankCardFlagModel = new BankCardFlagModel(origin, replica);

        var dbMock = new Mock<IDatabase>();
        dbMock.Setup(d => d.StringGetAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()))
              .ReturnsAsync(RedisValue.Null);
        dbMock.Setup(d => d.StringSetAsync(It.IsAny<RedisKey>(), It.IsAny<RedisValue>(), It.IsAny<TimeSpan?>(), It.IsAny<When>(), It.IsAny<CommandFlags>()))
              .ReturnsAsync(true);

        var cacheService = MockHelper.CreateMockedCacheService(dbMock);

        return new BankService(bankModel, cacheService, bankTypeModel, bankCardModel, bankCardTypeModel, bankCardFlagModel);
    }

    protected CardService CreateCardService(CoreOrigin origin, CoreReplica replica, AuthOrigin? authOrigin = null, AuthReplica? authReplica = null)
    {
        var bankCardTypeModel = new BankCardTypeModel(origin, replica);
        var bankCardFlagModel = new BankCardFlagModel(origin, replica);

        return new CardService(bankCardTypeModel, bankCardFlagModel);
    }

    protected PaymentService CreatePaymentService(CoreOrigin origin, CoreReplica replica, AuthOrigin? authOrigin = null, AuthReplica? authReplica = null)
    {
        var schedulerTypeModel = new SchedulerTypeModel(origin, replica);
        var transactionModel = new TransactionModel(origin, replica);
        var transactionStatusModel = new TransactionStatusModel(origin, replica);
        var transactionTypeModel = new TransactionTypeModel(origin, replica);
        var userModel = new UserModel(authOrigin!, authReplica!);
        var userBankCardModel = new UserBankCardModel(origin, replica);
        var categoryModel = new CategoryModel(origin, replica);
        var userBankModel = new UserBankModel(origin, replica);
        var transactionSituationModel = new TransactionSituationModel(origin, replica);

        return new PaymentService(
            schedulerTypeModel,
            transactionModel,
            transactionStatusModel,
            transactionTypeModel,
            userModel,
            userBankCardModel,
            categoryModel,
            userBankModel,
            transactionSituationModel
        );
    }

    protected CoreUserService CreateUserService(CoreOrigin origin, CoreReplica replica, AuthOrigin authOrigin, AuthReplica authReplica)
    {
        var userModel = new UserModel(authOrigin, authReplica);
        var userBankModel = new UserBankModel(origin, replica);
        var userBankCardModel = new UserBankCardModel(origin, replica);
        var goalModel = new GoalModel(origin, replica);
        var categoryModel = new CategoryModel(origin, replica);
        var bankModel = new BankModel(origin, replica);
        var bankCardModel = new BankCardModel(origin, replica);
        var transactionModel = new TransactionModel(origin, replica);

        var dbMock = new Mock<IDatabase>();
        dbMock.Setup(d => d.StringGetAsync(It.IsAny<RedisKey>(), It.IsAny<CommandFlags>()))
              .ReturnsAsync(RedisValue.Null);
        dbMock.Setup(d => d.StringSetAsync(It.IsAny<RedisKey>(), It.IsAny<RedisValue>(), It.IsAny<TimeSpan?>(), It.IsAny<When>(), It.IsAny<CommandFlags>()))
              .ReturnsAsync(true);

        var cacheService = MockHelper.CreateMockedCacheService(dbMock);

        return new CoreUserService(
            userModel,
            userBankModel,
            userBankCardModel,
            goalModel,
            categoryModel,
            bankModel,
            cacheService,
            bankCardModel,
            transactionModel
        );
    }

    protected async System.Threading.Tasks.Task SyncCoreToAttachedDatabasesAsync(CoreOrigin context)
    {
        var connection = context.Database.GetDbConnection();
        if (connection.State != System.Data.ConnectionState.Open)
            await connection.OpenAsync();

        using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = @"
                INSERT OR REPLACE INTO accounts.bank SELECT * FROM main.bank;
                INSERT OR REPLACE INTO accounts.bank_type SELECT * FROM main.bank_type;
                INSERT OR REPLACE INTO accounts.user_bank SELECT * FROM main.user_bank;
                INSERT OR REPLACE INTO accounts.bank_card SELECT * FROM main.bank_card;
                INSERT OR REPLACE INTO accounts.bank_card_type SELECT * FROM main.bank_card_type;
                INSERT OR REPLACE INTO accounts.bank_card_flag SELECT * FROM main.bank_card_flag;
                INSERT OR REPLACE INTO accounts.user_bank_card SELECT * FROM main.user_bank_card;
                INSERT OR REPLACE INTO goals.goals SELECT * FROM main.goals;
                INSERT OR REPLACE INTO goals.category SELECT * FROM main.category;
                INSERT OR REPLACE INTO payment.transaction_status SELECT * FROM main.transaction_status;
                INSERT OR REPLACE INTO payment.transaction_type SELECT * FROM main.transaction_type;
                INSERT OR REPLACE INTO payment.scheduler_type SELECT * FROM main.scheduler_type;
                INSERT OR REPLACE INTO payment.transaction_situation SELECT * FROM main.transaction_situation;
                INSERT OR REPLACE INTO payment.""transaction"" SELECT * FROM main.""transaction"";
            ";
            await cmd.ExecuteNonQueryAsync();
        }
    }

    /// <summary>
    /// Writes the test scenario status, HTTP status code, and serialized payload to xUnit test output.
    /// </summary>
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
