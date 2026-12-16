using Microsoft.AspNetCore.Mvc;

namespace NievoEasyFin.Application.Interfaces.Request;

/// <summary>
/// Query contract for retrieving the authenticated user's monthly payment summary balance.
/// Accepts strictly <c>page</c>, <c>page_size</c>, <c>from_date</c>, and <c>to_date</c> query parameters.
/// </summary>
public class GetPaymentSummaryBalanceRequest : PaginationClaimRequestBase
{
    private readonly HashSet<string> AllowedQueryParameters = new(StringComparer.OrdinalIgnoreCase)
    {
        "page",
        "page_size",
        "from_date",
        "to_date"
    };

    private List<string> UnexpectedQueryParameters = new();

    /// <summary>
    /// Inclusive start date for filtering payment transactions (<c>from_date</c>).
    /// </summary>
    [FromQuery(Name = "from_date")]
    public DateTime? FromDate { get; set; }

    /// <summary>
    /// Inclusive end date for filtering payment transactions (<c>to_date</c>).
    /// </summary>
    [FromQuery(Name = "to_date")]
    public DateTime? ToDate { get; set; }

    /// <summary>
    /// Returns the collection of unexpected query parameter keys received on the HTTP request.
    /// </summary>
    /// <returns>Read-only list of unsupported query parameter names.</returns>
    public IReadOnlyList<string> GetUnexpectedQueryParameters()
        => UnexpectedQueryParameters;

    /// <summary>
    /// Extracts and stores any query parameter keys outside the allowed set
    /// (<c>page</c>, <c>page_size</c>, <c>from_date</c>, <c>to_date</c>).
    /// </summary>
    /// <param name="queryKeys">Query string keys received on the incoming HTTP request.</param>
    public void SetUnexpectedQueryParameters(IEnumerable<string>? queryKeys)
    {
        UnexpectedQueryParameters = queryKeys?
            .Where(key => !string.IsNullOrWhiteSpace(key) && !AllowedQueryParameters.Contains(key))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList() ?? new List<string>();
    }
}
