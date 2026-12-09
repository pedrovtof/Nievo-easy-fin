using NievoEasyFin.Application.Data.Context.Database;
using NievoEasyFin.Application.Data.Entities;
using Microsoft.EntityFrameworkCore;
using NievoEasyFin.Application.Data.Views;
using System.Text;
using Dapper;

namespace NievoEasyFin.Application.Models
{
    public class CategoryModel : CategoryEntity
    {
        private readonly CoreOrigin _CoreMainNodeDatabase;

        private readonly CoreReplica? _CoreReplicaNodeDatabase;

        public CategoryModel(CoreOrigin coreMainNodeDatabase, CoreReplica? coreReplicaNodeDatabase)
        {
            _CoreMainNodeDatabase = coreMainNodeDatabase;
            _CoreReplicaNodeDatabase = coreReplicaNodeDatabase;
        }

        /// <summary>
        /// Find a valid category by id
        /// </summary>
        /// <param name="categoryId">int</param>
        /// <returns>CategoryEntity</returns>
        public async Task<CategoryEntity> GetCategoryValidById(int categoryId)
            => await _CoreReplicaNodeDatabase.Category.FirstOrDefaultAsync(x => x.Id == categoryId && x.Active == true);

        /// <summary>
        /// Find a valid category by user and name
        /// </summary>
        /// <param name="name">int</param>
        /// <param name="userId">int</param>
        /// <returns>CategoryEntity</returns>
        public async Task<CategoryEntity> GetCategoryValidByNameAndUserId(string name, int userId)
            => await _CoreReplicaNodeDatabase.Category.FirstOrDefaultAsync(x => x.UserId == userId && x.Active == true && x.Name == name);

        /// <summary>
        /// Retrieves an active category by identifier and owning user.
        /// </summary>
        /// <param name="categoryId">Category identifier.</param>
        /// <param name="userId">Authenticated user identifier.</param>
        /// <returns>The matching active <see cref="CategoryEntity"/>, or null if not found.</returns>
        public async Task<CategoryEntity?> GetCategoryValidByIdAndUserIdAsync(int categoryId, int userId)
            => await _CoreReplicaNodeDatabase.Category.FirstOrDefaultAsync(x => x.Id == categoryId && x.UserId == userId && x.Active == true);

        /// <summary>
        /// Retrieves an active category by name and owning user excluding a specific category identifier.
        /// </summary>
        /// <param name="name">Category name to check for duplicates.</param>
        /// <param name="userId">Authenticated user identifier.</param>
        /// <param name="excludeCategoryId">Category identifier to exclude from the check.</param>
        /// <returns>The conflicting active <see cref="CategoryEntity"/>, or null if none exists.</returns>
        public async Task<CategoryEntity?> GetCategoryValidByNameAndUserIdExcludingIdAsync(string name, int userId, int excludeCategoryId)
            => await _CoreReplicaNodeDatabase.Category.FirstOrDefaultAsync(x => x.UserId == userId && x.Active == true && x.Name == name && x.Id != excludeCategoryId);

        /// <summary>
        /// Retrieves a map of active category identifiers to their parent category identifiers for a user, enabling cycle detection in a single query.
        /// </summary>
        /// <param name="userId">Authenticated user identifier.</param>
        /// <returns>Dictionary mapping each active category ID to its optional parent category ID.</returns>
        public async Task<Dictionary<int, int?>> GetActiveCategoryParentMapByUserIdAsync(int userId)
            => await _CoreReplicaNodeDatabase.Category
                .AsNoTracking()
                .Where(x => x.UserId == userId && x.Active == true)
                .Select(x => new { x.Id, x.ParentCategory })
                .ToDictionaryAsync(x => x.Id, x => x.ParentCategory);

        /// <summary>
        /// Updates the mutable fields of an active user category without altering its active status.
        /// </summary>
        /// <param name="categoryId">Category identifier.</param>
        /// <param name="userId">Authenticated user identifier.</param>
        /// <param name="name">Updated category name.</param>
        /// <param name="description">Updated category description.</param>
        /// <param name="goalId">Updated linked goal identifier, or null when linked to a parent category.</param>
        /// <param name="parentCategory">Updated parent category identifier, or null when linked to a goal.</param>
        /// <returns>True when at least one active record is updated; otherwise false.</returns>
        public async Task<bool> UpdateCategoryAsync(
            int categoryId,
            int userId,
            string name,
            string? description,
            int? goalId,
            int? parentCategory
        )
        {
            int rowsAffected = await _CoreMainNodeDatabase.Category
                .Where(x => x.Id == categoryId && x.UserId == userId && x.Active == true)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.Name, name)
                    .SetProperty(x => x.Description, description)
                    .SetProperty(x => x.GoalId, goalId)
                    .SetProperty(x => x.ParentCategory, parentCategory)
                    .SetProperty(x => x.UpdatedAt, DateTime.Now)
                );

            return rowsAffected > 0;
        }

        /// <summary>
        /// Retrieves all active category hierarchy nodes for a user in a single query for subtree traversal.
        /// </summary>
        /// <param name="userId">Authenticated user identifier.</param>
        /// <returns>List of tuples containing each active category ID, linked goal ID, and parent category ID.</returns>
        public async Task<List<(int Id, int? GoalId, int? ParentCategory)>> GetActiveCategoryHierarchyNodesByUserIdAsync(int userId)
        {
            var nodes = await _CoreReplicaNodeDatabase.Category
                .AsNoTracking()
                .Where(x => x.UserId == userId && x.Active == true)
                .Select(x => new { x.Id, x.GoalId, x.ParentCategory })
                .ToListAsync();

            return nodes.Select(x => (x.Id, x.GoalId, x.ParentCategory)).ToList();
        }

        /// <summary>
        /// Inactivates all active user categories whose identifiers are contained in the provided list.
        /// </summary>
        /// <param name="userId">Authenticated user identifier.</param>
        /// <param name="categoryIds">Identifiers of categories to inactivate.</param>
        /// <returns>Number of affected category records.</returns>
        public async Task<int> InactivateCategoriesByIdsAsync(int userId, List<int> categoryIds)
        {
            if (categoryIds.Count == 0)
                return 0;

            DateTime now = DateTime.Now;

            return await _CoreMainNodeDatabase.Category
                .Where(x => x.UserId == userId && categoryIds.Contains(x.Id) && x.Active == true)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.Active, false)
                    .SetProperty(x => x.UpdatedAt, now)
                );
        }

        /// <summary>
        /// Create a category
        /// </summary>
        /// <param name="name">str</param>
        /// <param name="description">str</param>
        /// <param name="userId">int</param>
        /// <param name="parentCategory">int</param>
        /// <param name="goal">int</param>
        /// <returns>CategoryEntity</returns>
        public async Task<CategoryEntity> CreateCategory(
            string name,
            string description,
            int userId,
            int? parentCategory,
            int? goal
        )
        {
            CategoryEntity category = new()
            {
                Name = name,
                Description = description,
                UserId = userId,
                ParentCategory = parentCategory,
                GoalId = goal,
                Active = true,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            await _CoreMainNodeDatabase.Category.AddAsync(category);
            await _CoreMainNodeDatabase.SaveChangesAsync();

            return category;
        }

        public async Task<(List<UserCategoryView>, int)> GetUserCategory(int userId, bool active, int page, int pageSize)
        {
            List<UserCategoryView> items = new();
            StringBuilder query = new();
            DynamicParameters param = new();

            query.Append(@"
                select 
                    c.id as Id,
                    c.name as Name,
                    c.description as Description,
                    c.active as Active,
                    c.parent_category as ParentCategory,
                    g.name as GoalName,
                    g.description as GoalDescription,
                    c.created_at as CreatedAt,
                    c.updated_at as UpdatedAt,
                    count(*) over() as Records
                from goals.category c
                    left join goals.goals g
                        on c.goal_id = g.id
                where c.user_id = @userId
                and c.active = @active
            ");

            param.Add("userId", userId);
            param.Add("active", active);

            query.Append(@"
                order by c.id
                limit @limit
                offset @offset
            ");

            param.Add("limit", pageSize);
            param.Add("offset", (page - 1) * pageSize);

            var connection = _CoreReplicaNodeDatabase.Database.GetDbConnection();
            items.AddRange(
                await connection.QueryAsync<UserCategoryView>(
                    query.ToString(),
                    param
                )
            );

            return (items, items.Any() ? items.FirstOrDefault().Records : 0);
        }
    }
}
