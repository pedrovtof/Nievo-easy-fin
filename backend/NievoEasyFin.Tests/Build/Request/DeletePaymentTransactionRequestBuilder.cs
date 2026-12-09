using Bogus;
using NievoEasyFin.Application.Interfaces.Request;

namespace NievoEasyFin.Tests.Build.Request;

/// <summary>
/// Fluent request builder for <see cref="DeletePaymentTransactionRequest"/>.
/// </summary>
public class DeletePaymentTransactionRequestBuilder : DeletePaymentTransactionRequest
{
    private readonly Faker _faker = new("pt_BR");

    /// <summary>
    /// Initializes a new instance with valid default values.
    /// </summary>
    public DeletePaymentTransactionRequestBuilder()
    {
        SetEmail(_faker.Person.Email);
        Id = Guid.NewGuid();
    }

    /// <summary>
    /// Sets the authenticated user email claim.
    /// </summary>
    public DeletePaymentTransactionRequestBuilder WithEmail(string email)
    {
        SetEmail(email);
        return this;
    }

    /// <summary>
    /// Sets the payment transaction UUID identifier.
    /// </summary>
    public DeletePaymentTransactionRequestBuilder WithId(Guid id)
    {
        Id = id;
        return this;
    }
}
