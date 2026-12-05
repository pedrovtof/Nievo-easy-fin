using Bogus;
using NievoEasyFin.Application.Interfaces.Request;

namespace NievoEasyFin.Tests.Build.Request;

/// <summary>
/// Fluent builder for <see cref="PatchUserRequest"/>.
/// </summary>
public class PatchUserRequestBuilder : PatchUserRequest
{
    private readonly Faker _faker = new Faker("pt_BR");

    /// <summary>
    /// Initializes a new instance of <see cref="PatchUserRequestBuilder"/> with valid defaults.
    /// </summary>
    public PatchUserRequestBuilder()
    {
        SetEmail(_faker.Person.Email);
        FullName = _faker.Person.FullName;
        Phone = 11988887777;
        BudgetAlert = true;
    }

    /// <summary>
    /// Sets a custom email on the request.
    /// </summary>
    /// <param name="email">Email string to assign.</param>
    /// <returns>The current builder instance.</returns>
    public PatchUserRequestBuilder WithEmail(string email)
    {
        SetEmail(email);
        return this;
    }

    /// <summary>
    /// Sets a custom full name on the request.
    /// </summary>
    /// <param name="fullName">Full name string to assign.</param>
    /// <returns>The current builder instance.</returns>
    public PatchUserRequestBuilder WithFullName(string fullName)
    {
        FullName = fullName;
        return this;
    }

    /// <summary>
    /// Sets a custom phone on the request.
    /// </summary>
    /// <param name="phone">Phone number to assign (or null).</param>
    /// <returns>The current builder instance.</returns>
    public PatchUserRequestBuilder WithPhone(long? phone)
    {
        Phone = phone;
        return this;
    }

    /// <summary>
    /// Sets a custom budget alert flag on the request.
    /// </summary>
    /// <param name="budgetAlert">Boolean flag to assign.</param>
    /// <returns>The current builder instance.</returns>
    public PatchUserRequestBuilder WithBudgetAlert(bool budgetAlert)
    {
        BudgetAlert = budgetAlert;
        return this;
    }
}
