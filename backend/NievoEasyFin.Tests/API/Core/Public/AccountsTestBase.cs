using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using NievoEasyFin.Application.Extensions.Enum;
using NievoEasyFin.Application.Interfaces.Enum;
using NievoEasyFin.Application.Interfaces.Response;
using NievoEasyFin.Application.Interfaces.Services;
using NievoEasyFin.Application.Services.Security;
using NievoEasyFin.Core.Controllers.Public;
using NSubstitute;
using Xunit.Abstractions;

namespace NievoEasyFin.Tests.API.Core.Public;

/// <summary>
/// Base class for all AccountsController tests.
/// Provides shared mock service, controller instance, and helper methods
/// to reduce boilerplate across test classes.
/// </summary>
public abstract class AccountsTestBase
{
    protected readonly ICoreUserService MockService;
    protected readonly UserController Controller;
    protected readonly ITestOutputHelper Output;
    protected readonly JsonWebTokenService JwtService;

    protected AccountsTestBase(ITestOutputHelper output)
    {
        Output = output;
        MockService = Substitute.For<ICoreUserService>();

        JwtService = new JsonWebTokenService(null!);
        Controller = new UserController(MockService, JwtService);
    }

    /// <summary>
    /// Creates a BadRequestObjectResult containing a ResponseApiError with the given enum error description and numeric code.
    /// </summary>
    protected static BadRequestObjectResult BuildBadRequest(EnumErrosApi enumError)
    {
        var response = new ResponseApiError(enumError);
        return new BadRequestObjectResult(response);
    }

    /// <summary>
    /// Creates a NotFoundObjectResult containing a ResponseApiError with the given enum error descriptions and numeric codes.
    /// </summary>
    protected static NotFoundObjectResult BuildNotFound(params EnumErrosApi[] enumErrors)
    {
        var response = new ResponseApiError(enumErrors);
        return new NotFoundObjectResult(response);
    }

    /// <summary>
    /// Creates an OkObjectResult containing a ResponseApiSucess with the given data.
    /// </summary>
    protected static OkObjectResult BuildOk(object data)
    {
        var response = new ResponseApiSucess(data);
        return new OkObjectResult(response);
    }

    /// <summary>
    /// Creates an OkObjectResult containing a ResponseApiSucess with the given data and enum status code.
    /// </summary>
    protected static OkObjectResult BuildOk(object data, EnumErrosApi code)
    {
        var response = new ResponseApiSucess(data, code);
        return new OkObjectResult(response);
    }

    /// <summary>
    /// Writes the test scenario status, HTTP status code, and serialized payload to xUnit test output.
    /// </summary>
    protected void LogTestResult(string scenario, IActionResult result, bool passed)
    {
        var objectResult = result as ObjectResult;
        var statusCode = objectResult?.StatusCode ?? (result as StatusCodeResult)?.StatusCode;
        var payloadJson = JsonSerializer.Serialize(
            objectResult?.Value,
            new JsonSerializerOptions { WriteIndented = true }
        );

        Output.WriteLine($"[{(passed ? "PASS" : "FAIL")}] {scenario}");
        Output.WriteLine($"StatusCode: {statusCode}");
        Output.WriteLine($"Content: {payloadJson}");
    }
}
