using System.Text.Json;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NievoEasyFin.Application.Interfaces.Enum;
using NievoEasyFin.Application.Interfaces.Response;
using NievoEasyFin.Application.Middlewares;

namespace NievoEasyFin.Application.Extensions;

/// <summary>
/// Provides reusable ASP.NET Core pipeline helpers ensuring that model-binding errors,
/// authentication/authorization failures, and unhandled exceptions return standardized
/// <see cref="ResponseApiError"/> envelopes containing numeric <see cref="EnumErrosApi"/> codes.
/// </summary>
public static class ApiResponsePipelineExtensions
{
    /// <summary>
    /// Builds a standardized 400 Bad Request result containing <see cref="ResponseApiError"/>
    /// with <see cref="EnumErrosApi.API_400_INVALID_REQUEST_MODEL"/> codes for invalid ASP.NET Core model states.
    /// </summary>
    /// <param name="context">Action context holding model state errors.</param>
    /// <returns>A <see cref="BadRequestObjectResult"/> wrapping <see cref="ResponseApiError"/>.</returns>
    public static IActionResult BuildInvalidModelStateResult(ActionContext context)
    {
        var messages = context.ModelState.Values
            .SelectMany(v => v.Errors)
            .Select(e => !string.IsNullOrWhiteSpace(e.ErrorMessage) ? e.ErrorMessage : e.Exception?.Message)
            .Where(m => !string.IsNullOrWhiteSpace(m))
            .Select(m => m!)
            .ToList();

        var response = new ResponseApiError(messages, EnumErrosApi.API_400_INVALID_REQUEST_MODEL);
        return new BadRequestObjectResult(response);
    }

    /// <summary>
    /// Creates <see cref="JwtBearerEvents"/> handlers that emit standardized <see cref="ResponseApiError"/>
    /// payloads with <see cref="EnumErrosApi.API_401_UNAUTHORIZED"/> and <see cref="EnumErrosApi.API_403_FORBIDDEN"/> codes.
    /// </summary>
    /// <returns>Configured <see cref="JwtBearerEvents"/> instance.</returns>
    public static JwtBearerEvents CreateStandardizedJwtBearerEvents()
    {
        return new JwtBearerEvents
        {
            OnChallenge = async context =>
            {
                context.HandleResponse();
                if (context.Response.HasStarted)
                    return;

                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/json";

                var payload = JsonSerializer.Serialize(new ResponseApiError(EnumErrosApi.API_401_UNAUTHORIZED));
                await context.Response.WriteAsync(payload);
            },
            OnForbidden = async context =>
            {
                if (context.Response.HasStarted)
                    return;

                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                context.Response.ContentType = "application/json";

                var payload = JsonSerializer.Serialize(new ResponseApiError(EnumErrosApi.API_403_FORBIDDEN));
                await context.Response.WriteAsync(payload);
            }
        };
    }

    /// <summary>
    /// Registers <see cref="GlobalExceptionMiddleware"/> in the HTTP request pipeline to catch unhandled
    /// exceptions, log diagnostics server-side, and return a standardized 500 Internal Server Error
    /// <see cref="ResponseApiError"/> envelope carrying <see cref="EnumErrosApi.API_500_INTERNAL_SERVER_ERROR"/>.
    /// </summary>
    /// <param name="app">The application request pipeline builder.</param>
    /// <returns>The updated <see cref="IApplicationBuilder"/>.</returns>
    public static IApplicationBuilder UseGlobalExceptionMiddleware(this IApplicationBuilder app)
    {
        return app.UseMiddleware<GlobalExceptionMiddleware>();
    }

    /// <summary>
    /// Registers middleware that catches unhandled exceptions and returns a standardized 500 Internal Server Error
    /// <see cref="ResponseApiError"/> envelope carrying <see cref="EnumErrosApi.API_500_INTERNAL_SERVER_ERROR"/>.
    /// </summary>
    /// <param name="app">The application request pipeline builder.</param>
    /// <returns>The updated <see cref="IApplicationBuilder"/>.</returns>
    public static IApplicationBuilder UseStandardizedApiExceptionHandler(this IApplicationBuilder app)
    {
        return app.UseGlobalExceptionMiddleware();
    }

    /// <summary>
    /// Writes a standardized 500 Internal Server Error JSON payload using <see cref="ResponseApiError"/>.
    /// </summary>
    /// <param name="context">Current HTTP context.</param>
    public static async Task WriteInternalServerErrorAsync(HttpContext context)
    {
        if (context.Response.HasStarted)
            return;

        context.Response.Clear();
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json";

        var payload = JsonSerializer.Serialize(new ResponseApiError(EnumErrosApi.API_500_INTERNAL_SERVER_ERROR));
        await context.Response.WriteAsync(payload);
    }
}
