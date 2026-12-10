using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NievoEasyFin.Application.Data.Context.Database;
using Microsoft.EntityFrameworkCore;
using Dapper;
using NievoEasyFin.Application.Interfaces.Enum;
using NievoEasyFin.Application.Interfaces.Response;

namespace NievoEasyFin.Core.Controllers.Admin;

/// <summary>
/// Controller responsible for validating server and database health in the Core service.
/// </summary>
[ApiController]
[Route("api/admin/v1/[controller]")]
public class HealthCheckController : ControllerBase
{
    private readonly CoreOrigin _CoreMainNodeDatabase;

    private readonly CoreReplica _CoreReplicaNodeDatabase;

    public HealthCheckController(
        CoreOrigin CoreMainNodeDatabase,
        CoreReplica CoreReplicaNodeDatabase
    )
    {
        _CoreMainNodeDatabase = CoreMainNodeDatabase;
        _CoreReplicaNodeDatabase = CoreReplicaNodeDatabase;
    }

    /// <summary>
    /// Validates whether the Core API server is alive.
    /// </summary>
    /// <response code="200">Returns ALIVE message inside ResponseApiSucess with enum code.</response>
    [HttpGet("")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ResponseApiSucess), StatusCodes.Status200OK)]
    public IActionResult HealthCheck()
    {
        var response = new { message = "Alive" };
        return Ok(new ResponseApiSucess(response, EnumErrosApi.HEALTHCHECK_CORESERVICE_200_ALIVE));
    }

    /// <summary>
    /// Validates whether the Core PostgreSQL main node is reachable.
    /// </summary>
    /// <response code="200">Returns query health result with enum code.</response>
    /// <response code="400">Returns ResponseApiError when main node query yields no result.</response>
    [HttpGet("pgsql:main-node")]
    [Authorize]
    [ProducesResponseType(typeof(ResponseApiSucess), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> HealthCheckDatabasePgsqlMainNodeAsync()
    {
        var connection = _CoreMainNodeDatabase.Database.GetDbConnection();
        var dataFrame = await connection.QueryFirstOrDefaultAsync(
            "select 1 as test_mainNode"
        );

        if (dataFrame == null)
            return BadRequest(new ResponseApiError(EnumErrosApi.HEALTHCHECK_CORESERVICE_400_PGSQL_MAIN_NODE_UNAVAILABLE));

        return Ok(new ResponseApiSucess(dataFrame, EnumErrosApi.HEALTHCHECK_CORESERVICE_200_PGSQL_MAIN_NODE_OK));
    }

    /// <summary>
    /// Validates whether the Core PostgreSQL replica node is reachable.
    /// </summary>
    /// <response code="200">Returns query health result with enum code.</response>
    /// <response code="400">Returns ResponseApiError when replica node query yields no result.</response>
    [HttpGet("pgsql:replica-node")]
    [Authorize]
    [ProducesResponseType(typeof(ResponseApiSucess), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseApiError), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> HealthCheckDatabasePgsqlReplicaNodeAsync()
    {
        var connection = _CoreReplicaNodeDatabase.Database.GetDbConnection();
        var dataFrame = await connection.QueryFirstOrDefaultAsync(
            "select 1 as test_replicaNode"
        );

        if (dataFrame == null)
            return BadRequest(new ResponseApiError(EnumErrosApi.HEALTHCHECK_CORESERVICE_400_PGSQL_REPLICA_NODE_UNAVAILABLE));

        return Ok(new ResponseApiSucess(dataFrame, EnumErrosApi.HEALTHCHECK_CORESERVICE_200_PGSQL_REPLICA_NODE_OK));
    }
}
