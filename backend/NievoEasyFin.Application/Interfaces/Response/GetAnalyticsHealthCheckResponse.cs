using System.Text.Json.Serialization;

namespace NievoEasyFin.Application.Interfaces.Response;

/// <summary>
/// Response contract for the Analytics service health check endpoint.
/// </summary>
public class GetAnalyticsHealthCheckResponse
{
    /// <summary>
    /// Health status message indicating the Analytics API service is alive.
    /// </summary>
    [JsonPropertyName("message")]
    public string Message { get; set; } = "Alive";

    /// <summary>
    /// Initializes a new instance of <see cref="GetAnalyticsHealthCheckResponse"/> with the default alive status.
    /// </summary>
    public GetAnalyticsHealthCheckResponse()
    {
    }

    /// <summary>
    /// Initializes a new instance of <see cref="GetAnalyticsHealthCheckResponse"/> with a specified status message.
    /// </summary>
    /// <param name="message">Health status message returned by the endpoint.</param>
    public GetAnalyticsHealthCheckResponse(string message)
    {
        Message = message;
    }
}
