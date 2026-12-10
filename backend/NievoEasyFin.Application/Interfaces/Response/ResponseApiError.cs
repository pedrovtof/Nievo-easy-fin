using System.Text.Json.Serialization;
using FluentValidation.Results;
using NievoEasyFin.Application.Extensions.Enum;
using NievoEasyFin.Application.Interfaces.Enum;

namespace NievoEasyFin.Application.Interfaces.Response;

/// <summary>
/// Standardized API response template for error outcomes, carrying aligned messages, error count, and enum identifier(s).
/// </summary>
public class ResponseApiError
{
    /// <summary>
    /// Indicates that the request failed with one or more errors.
    /// </summary>
    [JsonPropertyName("error")]
    public bool Error { get; set; } = true;

    /// <summary>
    /// Human-readable error messages aligned in order with <see cref="Code"/>.
    /// </summary>
    [JsonPropertyName("messages")]
    public List<string> Messages { get; set; } = new List<string>();

    /// <summary>
    /// Total number of reported error messages.
    /// </summary>
    [JsonPropertyName("errors")]
    public int Errors { get; set; } = 0;

    /// <summary>
    /// Numeric <see cref="EnumErrosApi"/> identifier(s) aligned in order with <see cref="Messages"/>.
    /// </summary>
    [JsonPropertyName("code")]
    public List<int> Code { get; set; } = new List<int>();

    /// <summary>
    /// Initializes an empty error API response.
    /// </summary>
    public ResponseApiError()
    {
    }

    /// <summary>
    /// Initializes an error API response from a list of messages.
    /// </summary>
    /// <param name="errors">Error messages list.</param>
    public ResponseApiError(List<string> errors)
    {
        Messages = errors ?? new List<string>();
        Errors = Messages.Count;
    }

    /// <summary>
    /// Initializes an error API response from aligned lists of messages and numeric enum codes.
    /// </summary>
    /// <param name="errors">Error messages list.</param>
    /// <param name="codes">Numeric <see cref="EnumErrosApi"/> codes aligned with <paramref name="errors"/>.</param>
    public ResponseApiError(List<string> errors, List<int> codes)
    {
        Messages = errors ?? new List<string>();
        Code = codes ?? new List<int>();
        Errors = Messages.Count;
    }

    /// <summary>
    /// Initializes an error API response from a list of messages mapped to a shared <see cref="EnumErrosApi"/> code.
    /// </summary>
    /// <param name="errors">Error messages list.</param>
    /// <param name="code">Shared enum identifier assigned to each error message.</param>
    public ResponseApiError(List<string> errors, EnumErrosApi code)
    {
        var list = errors?.Where(m => !string.IsNullOrWhiteSpace(m)).ToList() ?? new List<string>();
        if (list.Count == 0)
        {
            list.Add(code.GetDescription());
        }

        Messages = list;
        Code = Enumerable.Repeat((int)code, list.Count).ToList();
        Errors = Messages.Count;
    }

    /// <summary>
    /// Initializes an error API response from a single <see cref="EnumErrosApi"/> entry.
    /// </summary>
    /// <param name="enumError">Enum entry describing the error.</param>
    public ResponseApiError(EnumErrosApi enumError)
    {
        Messages = new List<string> { enumError.GetDescription() };
        Code = new List<int> { (int)enumError };
        Errors = Messages.Count;
    }

    /// <summary>
    /// Initializes an error API response from multiple <see cref="EnumErrosApi"/> entries, preserving order.
    /// </summary>
    /// <param name="enumErrors">Collection of enum entries describing the errors.</param>
    public ResponseApiError(IEnumerable<EnumErrosApi> enumErrors)
    {
        var list = enumErrors?.ToList() ?? new List<EnumErrosApi>();
        Messages = list.Select(e => e.GetDescription()).ToList();
        Code = list.Select(e => (int)e).ToList();
        Errors = Messages.Count;
    }

    /// <summary>
    /// Initializes an error API response from FluentValidation <see cref="ValidationFailure"/> items,
    /// keeping messages and numeric <see cref="EnumErrosApi"/> codes aligned in order.
    /// </summary>
    /// <param name="validationFailures">Validation failures produced by FluentValidation.</param>
    public ResponseApiError(IEnumerable<ValidationFailure> validationFailures)
    {
        var failures = validationFailures?.ToList() ?? new List<ValidationFailure>();
        Messages = new List<string>(failures.Count);
        Code = new List<int>(failures.Count);

        foreach (var failure in failures)
        {
            Messages.Add(failure.ErrorMessage);
            Code.Add(ResolveValidationErrorCode(failure.ErrorCode));
        }

        Errors = Messages.Count;
    }

    /// <summary>
    /// Resolves a FluentValidation error code string into its numeric <see cref="EnumErrosApi"/> identifier.
    /// </summary>
    /// <param name="errorCode">Error code attached to a <see cref="ValidationFailure"/>.</param>
    /// <returns>Numeric <see cref="EnumErrosApi"/> value, or <see cref="EnumErrosApi.API_400_VALIDATION_ERROR"/> when unmapped.</returns>
    private static int ResolveValidationErrorCode(string? errorCode)
    {
        if (string.IsNullOrWhiteSpace(errorCode))
            return (int)EnumErrosApi.API_400_VALIDATION_ERROR;

        if (int.TryParse(errorCode, out int numericCode) && System.Enum.IsDefined(typeof(EnumErrosApi), numericCode))
            return numericCode;

        if (System.Enum.TryParse<EnumErrosApi>(errorCode, ignoreCase: false, out var enumValue))
            return (int)enumValue;

        return (int)EnumErrosApi.API_400_VALIDATION_ERROR;
    }
}
