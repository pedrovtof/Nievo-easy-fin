using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using NievoEasyFin.Application.Extensions;
using NievoEasyFin.Application.Interfaces.Response;

namespace NievoEasyFin.Application.Middlewares;

/// <summary>
/// Global ASP.NET Core exception-handling middleware shared by Auth and Core services.
/// Catches unhandled exceptions, logs full diagnostic details server-side, and returns
/// a standardized <see cref="ResponseApiError"/> 500 payload without leaking internal details.
/// </summary>
public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="GlobalExceptionMiddleware"/> class.
    /// </summary>
    /// <param name="next">The next middleware delegate in the HTTP request pipeline.</param>
    /// <param name="logger">Structured logger used to record server-side diagnostics.</param>
    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        ArgumentNullException.ThrowIfNull(next);
        ArgumentNullException.ThrowIfNull(logger);

        _next = next;
        _logger = logger;
    }

    /// <summary>
    /// Processes the incoming HTTP request and intercepts any unhandled exception thrown downstream.
    /// </summary>
    /// <param name="context">Current HTTP request context.</param>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (OperationCanceledException ex) when (context.RequestAborted.IsCancellationRequested)
        {
            _logger.LogInformation(
                ex,
                "Request {Method} {Path} was cancelled by the client. TraceId: {TraceId}",
                context.Request.Method,
                context.Request.Path,
                context.TraceIdentifier);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Unhandled exception while processing {Method} {Path}. TraceId: {TraceId}",
                context.Request.Method,
                context.Request.Path,
                context.TraceIdentifier);

            if (context.Response.HasStarted)
            {
                _logger.LogWarning(
                    "Cannot write standardized 500 error response because the response has already started for {Method} {Path}. TraceId: {TraceId}",
                    context.Request.Method,
                    context.Request.Path,
                    context.TraceIdentifier);
                return;
            }

            await ApiResponsePipelineExtensions.WriteInternalServerErrorAsync(context);
        }
    }
}
