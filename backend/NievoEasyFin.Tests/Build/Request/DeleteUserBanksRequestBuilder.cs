using Bogus;
using NievoEasyFin.Application.Interfaces.Request;

namespace NievoEasyFin.Tests.Build.Request;

/// <summary>
/// Fluent request builder for <see cref="DeleteUserBanksRequest"/>.
/// </summary>
public class DeleteUserBanksRequestBuilder : DeleteUserBanksRequest
{
    private readonly Faker _faker = new("pt_BR");

    /// <summary>
    /// Initializes a new instance with valid default values.
    /// </summary>
    public DeleteUserBanksRequestBuilder()
    {
        SetEmail(_faker.Person.Email);
        BankName = _faker.Company.CompanyName();
    }

    /// <summary>
    /// Sets the authenticated user email claim.
    /// </summary>
    public DeleteUserBanksRequestBuilder WithEmail(string email)
    {
        SetEmail(email);
        return this;
    }

    /// <summary>
    /// Sets the user bank nickname filter.
    /// </summary>
    public DeleteUserBanksRequestBuilder WithBankName(string bankName)
    {
        BankName = bankName;
        return this;
    }
}
