using Microsoft.EntityFrameworkCore;
using NievoEasyFin.Application.Data.Context.Database;
using NievoEasyFin.Application.Data.Entities;
using NievoEasyFin.Application.Interfaces.Enum;

namespace NievoEasyFin.Application.Models;

/// <summary>
/// Read-only Analytics model for querying user identity data exclusively from <see cref="AuthReplica"/>.
/// </summary>
public class AnalyticsUserModel : UserEntity
{
    private readonly AuthReplica _authReplicaNodeDatabase;

    /// <summary>
    /// Initializes a new instance of <see cref="AnalyticsUserModel"/> bound strictly to the Auth read-replica context.
    /// </summary>
    /// <param name="authReplicaNodeDatabase">Auth PostgreSQL read-replica database context.</param>
    public AnalyticsUserModel(AuthReplica authReplicaNodeDatabase)
    {
        _authReplicaNodeDatabase = authReplicaNodeDatabase;
    }

    /// <summary>
    /// Retrieves an active user by email address from the Auth read-replica database without change tracking.
    /// </summary>
    /// <param name="email">User email address extracted from the authenticated JWT token.</param>
    /// <param name="statusId">Required user status identifier, defaulting to <see cref="EnumUserStatus.ACTIVE"/>.</param>
    /// <returns>The matching <see cref="UserEntity"/> when active; otherwise <see langword="null"/>.</returns>
    public async Task<UserEntity?> GetActiveUserByEmailAsync(string email, int statusId = (int)EnumUserStatus.ACTIVE)
        => await _authReplicaNodeDatabase.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Email == email && x.StatusId == statusId);
}
