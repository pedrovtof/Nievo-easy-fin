using NievoEasyFin.Application.Data.Context.Database;
using NievoEasyFin.Application.Data.Entities;
using Microsoft.EntityFrameworkCore;
using NievoEasyFin.Application.Data.Views;
using System.Text;
using Dapper;

namespace NievoEasyFin.Application.Models
{
    public class GoalModel : GoalEntity
    {
        private readonly CoreOrigin _CoreMainNodeDatabase;

        private readonly CoreReplica? _CoreReplicaNodeDatabase;

        public GoalModel(CoreOrigin coreMainNodeDatabase, CoreReplica? coreReplicaNodeDatabase)
        {
            _CoreMainNodeDatabase = coreMainNodeDatabase;
            _CoreReplicaNodeDatabase = coreReplicaNodeDatabase;
        }

        /// <summary>
        /// Get a valid goal
        /// </summary>
        /// <param name="userId">User</param>
        /// <param name="goalName">Name of the goal</param>
        /// <returns>GoalEntity</returns>
        public async Task<GoalEntity> GetGoalValidByUserAndName(int userId, string goalName)
            => await _CoreReplicaNodeDatabase.Goal.FirstOrDefaultAsync(x => x.UserId == userId && x.Active == true && x.Name == goalName);

        /// <summary>
        /// Retrieves an active goal by identifier and owning user.
        /// </summary>
        /// <param name="goalId">Goal identifier.</param>
        /// <param name="userId">Authenticated user identifier.</param>
        /// <returns>The matching active <see cref="GoalEntity"/>, or null if not found.</returns>
        public async Task<GoalEntity?> GetGoalValidByIdAndUserIdAsync(int goalId, int userId)
            => await _CoreReplicaNodeDatabase.Goal.FirstOrDefaultAsync(x => x.Id == goalId && x.UserId == userId && x.Active == true);

        /// <summary>
        /// Retrieves an active goal by user and name excluding a specific goal identifier.
        /// </summary>
        /// <param name="userId">Authenticated user identifier.</param>
        /// <param name="goalName">Goal name to check for duplicates.</param>
        /// <param name="excludeGoalId">Goal identifier to exclude from the check.</param>
        /// <returns>The conflicting active <see cref="GoalEntity"/>, or null if none exists.</returns>
        public async Task<GoalEntity?> GetGoalValidByUserAndNameExcludingIdAsync(int userId, string goalName, int excludeGoalId)
            => await _CoreReplicaNodeDatabase.Goal.FirstOrDefaultAsync(x => x.UserId == userId && x.Active == true && x.Name == goalName && x.Id != excludeGoalId);

        /// <summary>
        /// Updates the mutable fields of an active user goal without altering its active status.
        /// </summary>
        /// <param name="goalId">Goal identifier.</param>
        /// <param name="userId">Authenticated user identifier.</param>
        /// <param name="name">Updated goal name.</param>
        /// <param name="description">Updated goal description.</param>
        /// <param name="amount">Updated target amount or percentage value.</param>
        /// <param name="isPercent">Indicates whether amount represents a percentage.</param>
        /// <param name="expireAt">Updated goal expiration date.</param>
        /// <returns>True when at least one active record is updated; otherwise false.</returns>
        public async Task<bool> UpdateGoalAsync(
            int goalId,
            int userId,
            string name,
            string? description,
            int amount,
            bool isPercent,
            DateTime expireAt
        )
        {
            DateTime normalizedExpireAt = DateTime.SpecifyKind(expireAt.Date, DateTimeKind.Unspecified);

            int rowsAffected = await _CoreMainNodeDatabase.Goal
                .Where(x => x.Id == goalId && x.UserId == userId && x.Active == true)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.Name, name)
                    .SetProperty(x => x.Description, description)
                    .SetProperty(x => x.Amount, amount)
                    .SetProperty(x => x.IsPercent, isPercent)
                    .SetProperty(x => x.ExpireAt, normalizedExpireAt)
                    .SetProperty(x => x.UpdatedAt, DateTime.Now)
                );

            return rowsAffected > 0;
        }

        /// <summary>
        /// Inactivates an active financial goal for the owning user.
        /// </summary>
        /// <param name="goalId">Goal identifier.</param>
        /// <param name="userId">Authenticated user identifier.</param>
        /// <returns>True when the active goal record is inactivated; otherwise false.</returns>
        public async Task<bool> InactivateGoalAsync(int goalId, int userId)
        {
            DateTime now = DateTime.Now;

            int rowsAffected = await _CoreMainNodeDatabase.Goal
                .Where(x => x.Id == goalId && x.UserId == userId && x.Active == true)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.Active, false)
                    .SetProperty(x => x.UpdatedAt, now)
                );

            return rowsAffected > 0;
        }

        /// <summary>
        /// Create new goal for a user
        /// </summary>
        /// <param name="name">Name</param>
        /// <param name="description">Description</param>
        /// <param name="userId">User Id</param>
        /// <param name="amount">Amount</param>
        /// <param name="isPercent">Is percent</param>
        /// <param name="expiredAt">expired at</param>
        /// <returns>GoalEntity</returns>
        public async Task<GoalEntity> CreateGoal(
            string name,
            string description,
            int userId,
            int amount,
            bool isPercent,
            DateTime expiredAt
        )
        {
            GoalEntity goal = new GoalEntity()
            {
                Name = name,
                Description = description,
                UserId = userId,
                Amount = amount,
                IsPercent = isPercent,
                Active = true,
                ExpireAt = expiredAt,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            await _CoreMainNodeDatabase.Goal.AddAsync(goal);
            await _CoreMainNodeDatabase.SaveChangesAsync();

            return goal;
        }

        public async Task<(List<UserGoalView>, int)> GetUserGoal(int userId, bool active, int page, int pageSize)
        {
            List<UserGoalView> items = new();
            StringBuilder query = new();
            DynamicParameters param = new();

            query.Append(@"
                select 
                    g.id as Id,
                    g.name as Name,
                    g.description as Description,
                    g.active as Active,
                    g.amount as Amount,
                    g.is_percent as IsPercent,
                    g.expire_at as ExpireAt,
                    g.created_at as CreatedAt,
                    g.updated_at as UpdatedAt,
                    count(*) over() as Records
                from goals.goals g
                where g.user_id = @userId
                and g.active  = @active
            ");

            param.Add("userId", userId);
            param.Add("active", active);

            query.Append(@"
                order by g.id
                limit @limit
                offset @offset
            ");

            param.Add("limit", pageSize);
            param.Add("offset", (page - 1) * pageSize);

            var connection = _CoreReplicaNodeDatabase.Database.GetDbConnection();
            items.AddRange(
                await connection.QueryAsync<UserGoalView>(
                    query.ToString(),
                    param
                )
            );

            return (items, items.Any() ? items.FirstOrDefault().Records : 0);
        }
    }
}
