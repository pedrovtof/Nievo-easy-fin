using System.IO.Pipelines;
using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using NievoEasyFin.Application.Extensions;
using NievoEasyFin.Application.Interfaces.Enum;
using NievoEasyFin.Application.Interfaces.Response;
using NievoEasyFin.Application.Middlewares;
using Xunit.Abstractions;

namespace NievoEasyFin.Tests.API;

/// <summary>
/// Unit and pipeline integration tests validating <see cref="GlobalExceptionMiddleware"/>
/// and its registration in ASP.NET Core request pipelines for Auth and Core services.
/// </summary>
public class GlobalExceptionMiddlewareTest
{
    private const string Generic500Message = "Ops, our system could may be with problems, try again later.";
    private readonly ITestOutputHelper _output;

    public GlobalExceptionMiddlewareTest(ITestOutputHelper output)
    {
        _output = output;
    }

    private void LogPayload(string scenario, int statusCode, object? payload)
    {
        var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions { WriteIndented = true });
        _output.WriteLine($"[PASS] {scenario}");
        _output.WriteLine($"StatusCode: {statusCode}");
        _output.WriteLine($"Content: {json}");
    }

    private static DefaultHttpContext CreateHttpContext(string method = "GET", string path = "/api/public/v1/test")
    {
        var context = new DefaultHttpContext();
        context.Request.Method = method;
        context.Request.Path = path;
        context.Response.Body = new MemoryStream();
        return context;
    }

    private static async Task<ResponseApiError> ReadErrorEnvelopeAsync(HttpContext context)
    {
        context.Response.Body.Position = 0;
        var body = await new StreamReader(context.Response.Body).ReadToEndAsync();
        return JsonSerializer.Deserialize<ResponseApiError>(body)!;
    }

    [Fact(DisplayName = "InvokeAsync passes through downstream response when no exception is thrown")]
    public async Task InvokeAsync_WhenNoExceptionThrown_PassesThroughResponse()
    {
        var loggerMock = new Mock<ILogger<GlobalExceptionMiddleware>>();
        var middleware = new GlobalExceptionMiddleware(
            async ctx =>
            {
                ctx.Response.StatusCode = StatusCodes.Status200OK;
                ctx.Response.ContentType = "application/json";
                await ctx.Response.WriteAsync("{\"success\":true}");
            },
            loggerMock.Object);

        var httpContext = CreateHttpContext();

        await middleware.InvokeAsync(httpContext);

        httpContext.Response.StatusCode.Should().Be(StatusCodes.Status200OK);
        httpContext.Response.Body.Position = 0;
        var body = await new StreamReader(httpContext.Response.Body).ReadToEndAsync();
        body.Should().Be("{\"success\":true}");

        loggerMock.Verify(
            l => l.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.IsAny<It.IsAnyType>(),
                It.IsAny<Exception?>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Never);

        LogPayload(nameof(InvokeAsync_WhenNoExceptionThrown_PassesThroughResponse), httpContext.Response.StatusCode, new { body });
    }

    [Fact(DisplayName = "InvokeAsync returns 500 generic ResponseApiError without leaking internal exception details")]
    public async Task InvokeAsync_WhenUnhandledExceptionThrown_Returns500GenericErrorWithoutLeakingDetails()
    {
        var loggerMock = new Mock<ILogger<GlobalExceptionMiddleware>>();
        var thrownException = new InvalidOperationException("Sensitive internal database detail");
        var middleware = new GlobalExceptionMiddleware(
            _ => throw thrownException,
            loggerMock.Object);

        var httpContext = CreateHttpContext("POST", "/api/public/v1/Payment");

        await middleware.InvokeAsync(httpContext);

        httpContext.Response.StatusCode.Should().Be(StatusCodes.Status500InternalServerError);
        httpContext.Response.ContentType.Should().StartWith("application/json");

        httpContext.Response.Body.Position = 0;
        var rawBody = await new StreamReader(httpContext.Response.Body).ReadToEndAsync();
        rawBody.Should().NotContain("Sensitive internal database detail");

        using var doc = JsonDocument.Parse(rawBody);
        doc.RootElement.GetProperty("error").GetBoolean().Should().BeTrue();
        doc.RootElement.GetProperty("errors").GetInt32().Should().Be(1);
        doc.RootElement.GetProperty("messages").EnumerateArray().Select(e => e.GetString())
            .Should().Equal(Generic500Message);
        doc.RootElement.GetProperty("code").EnumerateArray().Select(e => e.GetInt32())
            .Should().Equal((int)EnumErrosApi.API_500_INTERNAL_SERVER_ERROR);

        loggerMock.Verify(
            l => l.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.IsAny<It.IsAnyType>(),
                thrownException,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);

        httpContext.Response.Body.Position = 0;
        var envelope = await ReadErrorEnvelopeAsync(httpContext);
        LogPayload(nameof(InvokeAsync_WhenUnhandledExceptionThrown_Returns500GenericErrorWithoutLeakingDetails), 500, envelope);
    }

    [Fact(DisplayName = "InvokeAsync logs warning and avoids overwriting response when Response.HasStarted is true")]
    public async Task InvokeAsync_WhenResponseAlreadyStarted_LogsWarningAndDoesNotOverwriteResponse()
    {
        var loggerMock = new Mock<ILogger<GlobalExceptionMiddleware>>();
        var thrownException = new Exception("Failure after response started");
        var middleware = new GlobalExceptionMiddleware(
            _ => throw thrownException,
            loggerMock.Object);

        var features = new FeatureCollection();
        features.Set<IHttpRequestFeature>(new HttpRequestFeature
        {
            Method = "GET",
            Path = "/api/public/v1/User/details"
        });
        features.Set<IHttpResponseFeature>(new StartedHttpResponseFeature());
        features.Set<IHttpResponseBodyFeature>(new StreamResponseBodyFeature(new MemoryStream()));

        var httpContext = new DefaultHttpContext(features);

        Func<Task> act = () => middleware.InvokeAsync(httpContext);
        await act.Should().NotThrowAsync();

        httpContext.Response.HasStarted.Should().BeTrue();

        loggerMock.Verify(
            l => l.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.IsAny<It.IsAnyType>(),
                thrownException,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);

        loggerMock.Verify(
            l => l.Log(
                LogLevel.Warning,
                It.IsAny<EventId>(),
                It.IsAny<It.IsAnyType>(),
                It.IsAny<Exception?>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);

        LogPayload(nameof(InvokeAsync_WhenResponseAlreadyStarted_LogsWarningAndDoesNotOverwriteResponse), httpContext.Response.StatusCode, new { hasStarted = true });
    }

    [Fact(DisplayName = "InvokeAsync skips 500 payload and logs Information when client cancels request")]
    public async Task InvokeAsync_WhenClientCancelsRequest_DoesNotWrite500Response()
    {
        var loggerMock = new Mock<ILogger<GlobalExceptionMiddleware>>();
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        var middleware = new GlobalExceptionMiddleware(
            ctx => throw new OperationCanceledException(ctx.RequestAborted),
            loggerMock.Object);

        var httpContext = CreateHttpContext();
        httpContext.RequestAborted = cts.Token;

        await middleware.InvokeAsync(httpContext);

        httpContext.Response.StatusCode.Should().NotBe(StatusCodes.Status500InternalServerError);
        httpContext.Response.Body.Length.Should().Be(0);

        loggerMock.Verify(
            l => l.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.IsAny<It.IsAnyType>(),
                It.IsAny<Exception?>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Never);

        loggerMock.Verify(
            l => l.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.IsAny<It.IsAnyType>(),
                It.IsAny<OperationCanceledException>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);

        LogPayload(nameof(InvokeAsync_WhenClientCancelsRequest_DoesNotWrite500Response), httpContext.Response.StatusCode, new { cancelled = true });
    }

    [Fact(DisplayName = "InvokeAsync returns 500 generic error when OperationCanceledException occurs without client abort")]
    public async Task InvokeAsync_WhenOperationCanceledWithoutClientAbort_Returns500GenericError()
    {
        var loggerMock = new Mock<ILogger<GlobalExceptionMiddleware>>();
        var middleware = new GlobalExceptionMiddleware(
            _ => throw new OperationCanceledException("Downstream timeout"),
            loggerMock.Object);

        var httpContext = CreateHttpContext();

        await middleware.InvokeAsync(httpContext);

        httpContext.Response.StatusCode.Should().Be(StatusCodes.Status500InternalServerError);
        var envelope = await ReadErrorEnvelopeAsync(httpContext);
        envelope.Error.Should().BeTrue();
        envelope.Errors.Should().Be(1);
        envelope.Messages.Should().Equal(Generic500Message);
        envelope.Code.Should().Equal((int)EnumErrosApi.API_500_INTERNAL_SERVER_ERROR);

        LogPayload(nameof(InvokeAsync_WhenOperationCanceledWithoutClientAbort_Returns500GenericError), 500, envelope);
    }

    [Theory(DisplayName = "Pipeline extensions register GlobalExceptionMiddleware and catch unhandled exceptions")]
    [InlineData(false)]
    [InlineData(true)]
    public async Task UseGlobalExceptionMiddleware_And_UseStandardizedApiExceptionHandler_InPipeline_CatchUnhandledExceptions(bool useLegacyExtension)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        using var serviceProvider = services.BuildServiceProvider();

        var appBuilder = new ApplicationBuilder(serviceProvider);
        if (useLegacyExtension)
            appBuilder.UseStandardizedApiExceptionHandler();
        else
            appBuilder.UseGlobalExceptionMiddleware();

        appBuilder.Run(_ => throw new Exception("Simulated downstream controller failure"));

        var pipeline = appBuilder.Build();
        var httpContext = CreateHttpContext("GET", "/api/public/v1/Bank");

        await pipeline(httpContext);

        httpContext.Response.StatusCode.Should().Be(StatusCodes.Status500InternalServerError);
        httpContext.Response.ContentType.Should().StartWith("application/json");

        var envelope = await ReadErrorEnvelopeAsync(httpContext);
        envelope.Error.Should().BeTrue();
        envelope.Errors.Should().Be(1);
        envelope.Messages.Should().Equal(Generic500Message);
        envelope.Code.Should().Equal((int)EnumErrosApi.API_500_INTERNAL_SERVER_ERROR);

        LogPayload(
            $"{nameof(UseGlobalExceptionMiddleware_And_UseStandardizedApiExceptionHandler_InPipeline_CatchUnhandledExceptions)}(useLegacyExtension={useLegacyExtension})",
            500,
            envelope);
    }

    private sealed class StartedHttpResponseFeature : IHttpResponseFeature
    {
        public int StatusCode { get; set; } = StatusCodes.Status200OK;
        public string? ReasonPhrase { get; set; }
        public IHeaderDictionary Headers { get; set; } = new HeaderDictionary();
        public Stream Body { get; set; } = Stream.Null;
        public bool HasStarted => true;

        public void OnStarting(Func<object, Task> callback, object state)
        {
        }

        public void OnCompleted(Func<object, Task> callback, object state)
        {
        }
    }
}
