using System.Text.Json.Serialization;
using NievoEasyFin.Application.Interfaces.Enum;

namespace NievoEasyFin.Application.Interfaces.Response;

/// <summary>
/// Standardized API response template for successful operations, carrying payload data and enum status identifier(s).
/// </summary>
public class ResponseApiSucess
{
    /// <summary>
    /// Indicates that the request completed successfully.
    /// </summary>
    [JsonPropertyName("success")]
    public bool Success { get; set; } = true;

    /// <summary>
    /// Payload returned by the endpoint.
    /// </summary>
    [JsonPropertyName("data")]
    public object? Data { get; set; } = new { };

    /// <summary>
    /// Numeric <see cref="EnumErrosApi"/> identifier(s) associated with the successful response.
    /// </summary>
    [JsonPropertyName("code")]
    public List<int> Code { get; set; } = new List<int>();

    /// <summary>
    /// Initializes an empty successful API response.
    /// </summary>
    public ResponseApiSucess()
    {
    }

    /// <summary>
    /// Initializes a successful API response with the specified payload.
    /// </summary>
    /// <param name="data">Payload object returned by the endpoint.</param>
    public ResponseApiSucess(object? data)
    {
        Data = data;
    }

    /// <summary>
    /// Initializes a successful API response with the specified payload and a single <see cref="EnumErrosApi"/> code.
    /// </summary>
    /// <param name="data">Payload object returned by the endpoint.</param>
    /// <param name="code">Enum value identifying the successful response.</param>
    public ResponseApiSucess(object? data, EnumErrosApi code)
    {
        Data = data;
        Code = new List<int> { (int)code };
    }

    /// <summary>
    /// Initializes a successful API response with the specified payload and multiple <see cref="EnumErrosApi"/> codes.
    /// </summary>
    /// <param name="data">Payload object returned by the endpoint.</param>
    /// <param name="codes">Collection of enum values identifying the successful response.</param>
    public ResponseApiSucess(object? data, IEnumerable<EnumErrosApi> codes)
    {
        Data = data;
        Code = codes?.Select(c => (int)c).ToList() ?? new List<int>();
    }

    /// <summary>
    /// Initializes a successful API response with the specified payload and numeric enum codes.
    /// </summary>
    /// <param name="data">Payload object returned by the endpoint.</param>
    /// <param name="codes">Collection of numeric enum identifiers.</param>
    public ResponseApiSucess(object? data, IEnumerable<int> codes)
    {
        Data = data;
        Code = codes?.ToList() ?? new List<int>();
    }
}
