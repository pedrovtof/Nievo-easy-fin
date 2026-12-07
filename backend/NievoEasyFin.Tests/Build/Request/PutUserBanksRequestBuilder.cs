using Bogus;
using NievoEasyFin.Application.Interfaces.Request;

namespace NievoEasyFin.Tests.Build.Request;

/// <summary>
/// Fluent request builder for <see cref="PutUserBanksRequest"/>.
/// </summary>
public class PutUserBanksRequestBuilder : PutUserBanksRequest
{
    private readonly Faker _faker = new("pt_BR");

    /// <summary>
    /// Initializes a new instance with valid default values.
    /// </summary>
    public PutUserBanksRequestBuilder()
    {
        SetEmail(_faker.Person.Email);
        BankId = _faker.Random.Int(1, 1000);
        NickName = _faker.Company.CompanyName();
    }

    public PutUserBanksRequestBuilder WithEmail(string email)
    {
        SetEmail(email);
        return this;
    }

    public PutUserBanksRequestBuilder WithBankId(int bankId)
    {
        BankId = bankId;
        return this;
    }

    public PutUserBanksRequestBuilder WithNickName(string nickName)
    {
        NickName = nickName;
        return this;
    }
}
