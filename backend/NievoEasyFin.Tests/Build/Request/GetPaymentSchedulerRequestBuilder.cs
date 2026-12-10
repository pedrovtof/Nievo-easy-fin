using NievoEasyFin.Application.Interfaces.Request;

namespace NievoEasyFin.Tests.Build.Request;

/// <summary>
/// Fluent builder for <see cref="GetPaymentSchedulerRequest"/>.
/// </summary>
public class GetPaymentSchedulerRequestBuilder : GetPaymentSchedulerRequest
{
    /// <summary>
    /// Initializes a new instance with valid default pagination parameters.
    /// </summary>
    public GetPaymentSchedulerRequestBuilder()
    {
        Page = 1;
        PageSize = 10;
    }

    /// <summary>
    /// Sets the requested page number.
    /// </summary>
    /// <param name="page">The page number to assign.</param>
    public GetPaymentSchedulerRequestBuilder WithPage(int page)
    {
        Page = page;
        return this;
    }

    /// <summary>
    /// Sets the requested number of records per page.
    /// </summary>
    /// <param name="pageSize">The page size to assign.</param>
    public GetPaymentSchedulerRequestBuilder WithPageSize(int pageSize)
    {
        PageSize = pageSize;
        return this;
    }

    /// <summary>
    /// Sets an invalid page number to trigger pagination validation errors.
    /// </summary>
    public GetPaymentSchedulerRequestBuilder WithInvalidPage()
    {
        Page = 0;
        return this;
    }

    /// <summary>
    /// Sets an invalid page size below the minimum allowed value.
    /// </summary>
    public GetPaymentSchedulerRequestBuilder WithInvalidPageSize()
    {
        PageSize = 0;
        return this;
    }

    /// <summary>
    /// Sets an invalid page size exceeding the maximum allowed limit of 50 records.
    /// </summary>
    public GetPaymentSchedulerRequestBuilder WithPageSizeAboveLimit()
    {
        PageSize = 51;
        return this;
    }
}
