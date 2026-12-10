using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NievoEasyFin.Application.Data.Context.Database;
using Microsoft.EntityFrameworkCore;
using Dapper;
using NievoEasyFin.Application.Extensions.Enum;
using NievoEasyFin.Application.Interfaces.Enum;
using NievoEasyFin.Application.Interfaces.Response;
using NievoEasyFin.Application.Models;
using NievoEasyFin.Application.Services.Cache;

namespace NievoEasyFin.Auth.Controllers.Admin;

/// <summary>
/// Controller responsible for validating server, database, cache, and SMTP health in the Auth service.
/// </summary>
[ApiController]
[Route("api/admin/v1/[controller]")]
public class HealthCheckController : ControllerBase
{
    private readonly AuthOrigin _AuthMainNodeDatabase;

    private readonly AuthReplica _AuthReplicaNodeDatabase;

    private readonly AuthDbCacheService _AuthMainCacheNodeDatabase;

    private readonly SmtpModel _smtpModel;

    public HealthCheckController(
        AuthOrigin AuthMainNodeDatabase,
        AuthReplica AuthReplicaNodeDatabase,
        AuthDbCacheService AuthMainCacheNodeDatabase,
        SmtpModel? smtpModel = null
    )
    {
        _AuthMainNodeDatabase = AuthMainNodeDatabase;
        _AuthReplicaNodeDatabase = AuthReplicaNodeDatabase;
        _AuthMainCacheNodeDatabase = AuthMainCacheNodeDatabase;
        _smtpModel = smtpModel ?? new SmtpModel();
    }

    /// <summary>
    /// Validates whether the Auth API server is alive.
    /// </summary>
    /// <response code="200">Returns ALIVE message inside ResponseApiSucess with enum code.</response>
    [HttpGet("")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ResponseApiSucess), StatusCodes.Status200OK)]
    public IActionResult HealthCheck()
    {
        var response = new { message = "Alive" };
        return Ok(new ResponseApiSucess(response, EnumErrosApi.HEALTHCHECK_AUTHSERVICE_200_ALIVE));
    }

    /// <summary>
    /// Validates whether the Auth PostgreSQL main node is reachable.
    /// </summary>
    /// <response code="200">Returns query health result with enum code.</response>
    /// <response code="400">Returns ResponseApiError when main node query yields no result.</response>
    [HttpGet("pgsql:main-node")]
    [Authorize]
    [ProducesResponseType(typeof(ResponseApiSucess), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> HealthCheckDatabasePgsqlMainNodeAsync()
    {
        var connection = _AuthMainNodeDatabase.Database.GetDbConnection();
        var dataFrame = await connection.QueryFirstOrDefaultAsync(
            "select 1 as test_mainNode"
        );

        if (dataFrame == null)
            return BadRequest(new ResponseApiError(EnumErrosApi.HEALTHCHECK_AUTHSERVICE_400_PGSQL_MAIN_NODE_UNAVAILABLE));

        return Ok(new ResponseApiSucess(dataFrame, EnumErrosApi.HEALTHCHECK_AUTHSERVICE_200_PGSQL_MAIN_NODE_OK));
    }

    /// <summary>
    /// Validates whether the Auth PostgreSQL replica node is reachable.
    /// </summary>
    /// <response code="200">Returns query health result with enum code.</response>
    /// <response code="400">Returns ResponseApiError when replica node query yields no result.</response>
    [HttpGet("pgsql:replica-node")]
    [Authorize]
    [ProducesResponseType(typeof(ResponseApiSucess), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> HealthCheckDatabasePgsqlReplicaNodeAsync()
    {
        var connection = _AuthReplicaNodeDatabase.Database.GetDbConnection();
        var dataFrame = await connection.QueryFirstOrDefaultAsync(
            "select 1 as test_replicaNode"
        );

        if (dataFrame == null)
            return BadRequest(new ResponseApiError(EnumErrosApi.HEALTHCHECK_AUTHSERVICE_400_PGSQL_REPLICA_NODE_UNAVAILABLE));

        return Ok(new ResponseApiSucess(dataFrame, EnumErrosApi.HEALTHCHECK_AUTHSERVICE_200_PGSQL_REPLICA_NODE_OK));
    }

    /// <summary>
    /// Validates whether the Auth Redis cache main node is reachable.
    /// </summary>
    /// <response code="200">Returns cached test value with enum code.</response>
    /// <response code="400">Returns ResponseApiError when cache write/read fails.</response>
    [HttpGet("cache:main-node")]
    [Authorize]
    [ProducesResponseType(typeof(ResponseApiSucess), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> HealthCheckDatabaseCacheMainNodeAsync()
    {
        var createTest = await _AuthMainCacheNodeDatabase.TestCacheServiceAsync("test", "example");
        if (createTest == null)
            return BadRequest(new ResponseApiError(EnumErrosApi.HEALTHCHECK_AUTHSERVICE_400_CACHE_MAIN_NODE_UNAVAILABLE));

        return Ok(new ResponseApiSucess(createTest, EnumErrosApi.HEALTHCHECK_AUTHSERVICE_200_CACHE_MAIN_NODE_OK));
    }

    /// <summary>
    /// Validates SMTP email dispatch by sending a test message to the specified email address.
    /// </summary>
    /// <remarks>
    /// Sample request:
    /// 
    ///     POST v1/HealthCheck/smtp
    ///     Body =>  "Joe.Black@example.com"
    ///     
    /// </remarks>
    /// <response code="200">Returns confirmation envelope with enum code.</response>
    [HttpPost("smtp")]
    [Authorize]
    [ProducesResponseType(typeof(ResponseApiSucess), StatusCodes.Status200OK)]
    public async Task<IActionResult> HealthCheckSmtpSendEmailAsync([FromBody]
        string email
    )
    {
        await _smtpModel.TestSendEmailAsync(email);
        return Ok(new ResponseApiSucess(
            EnumErrosApi.HEALTHCHECK_AUTHSERVICE_200_SMTP_SENT.GetDescription(),
            EnumErrosApi.HEALTHCHECK_AUTHSERVICE_200_SMTP_SENT
        ));
    }
}
