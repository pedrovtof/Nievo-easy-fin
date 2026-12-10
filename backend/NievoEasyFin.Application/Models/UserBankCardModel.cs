
using System.Text;
using Dapper;
using Microsoft.EntityFrameworkCore;
using NievoEasyFin.Application.Data.Context.Database;
using NievoEasyFin.Application.Data.Entities;
using NievoEasyFin.Application.Data.Views;

namespace NievoEasyFin.Application.Models
{
    public class UserBankCardModel : UserBankCardEntity
    {
        private readonly CoreOrigin _CoreMainNodeDatabase;

        private readonly CoreReplica _CoreReplicaNodeDatabase;

        public UserBankCardModel(CoreOrigin coreMainNodeDatabase, CoreReplica coreReplicaNodeDatabase)
        {
            _CoreMainNodeDatabase = coreMainNodeDatabase;
            _CoreReplicaNodeDatabase = coreReplicaNodeDatabase;
        }

        /// <summary>
        /// Create a user bank card for the current user
        /// </summary>
        /// <param name="bankId">int</param>
        /// <param name="cardId">int</param>
        /// <param name="userId">int</param>
        /// <param name="cardUserName">string</param>
        /// <param name="expireAt">datetime</param>
        /// <returns>UserBankCardEntity</returns>
        public async Task<UserBankCardEntity> CreateUserBankCard(int bankId, int cardId, int userId, string cardUserName, DateTime expireAt)
        {
            UserBankCardEntity userBankCard = new()
            {
                Active = true,
                CardId = cardId,
                BankId = bankId,
                UserId = userId,
                ExpiredAt = DateTime.SpecifyKind(expireAt, DateTimeKind.Unspecified),
                Name = cardUserName,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            await _CoreMainNodeDatabase.UserBankCard.AddAsync(userBankCard);
            await _CoreMainNodeDatabase.SaveChangesAsync();

            return userBankCard;
        }

        /// <summary>
        /// Get a valid card by cardId and userId
        /// </summary>
        /// <param name="card_id"></param>
        /// <param name="user_id"></param>
        /// <returns></returns>
        public async Task<UserBankCardEntity> GetUserBankCardByCardIdAndUserId(int card_id, int user_id)
            => await _CoreReplicaNodeDatabase.UserBankCard.FirstOrDefaultAsync(x => x.CardId == card_id && x.UserId == user_id && x.Active == true);

        /// <summary>
        /// Retrieves an active user bank card by its primary identifier and owning user identifier.
        /// </summary>
        /// <param name="id">User bank card primary identifier.</param>
        /// <param name="userId">Authenticated user identifier.</param>
        /// <returns>The matching active <see cref="UserBankCardEntity"/>, or null if not found.</returns>
        public async Task<UserBankCardEntity?> GetUserBankCardByIdAndUserIdAsync(int id, int userId)
            => await _CoreReplicaNodeDatabase.UserBankCard
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId && x.Active == true);

        /// <summary>
        /// Updates the nickname and expiration date of an active user bank card.
        /// </summary>
        /// <param name="id">User bank card primary identifier.</param>
        /// <param name="userId">Authenticated user identifier.</param>
        /// <param name="cardUserName">New card nickname.</param>
        /// <param name="expireAt">New card expiration date.</param>
        /// <returns>True when at least one active record is updated; otherwise false.</returns>
        public async Task<bool> UpdateUserBankCardAsync(int id, int userId, string cardUserName, DateTime expireAt)
        {
            DateTime normalizedExpireAt = DateTime.SpecifyKind(expireAt, DateTimeKind.Unspecified);

            int rowsAffected = await _CoreMainNodeDatabase.UserBankCard
                .Where(x => x.Id == id && x.UserId == userId && x.Active == true)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.Name, cardUserName)
                    .SetProperty(x => x.ExpiredAt, normalizedExpireAt)
                    .SetProperty(x => x.UpdatedAt, DateTime.Now)
                );

            return rowsAffected > 0;
        }

        /// <summary>
        /// Inactivates a single active user bank card for the owning user.
        /// </summary>
        /// <param name="id">User bank card primary identifier.</param>
        /// <param name="userId">Authenticated user identifier.</param>
        /// <returns>True when the active card record is inactivated; otherwise false.</returns>
        public async Task<bool> InactivateUserBankCardAsync(int id, int userId)
        {
            DateTime now = DateTime.Now;

            int rowsAffected = await _CoreMainNodeDatabase.UserBankCard
                .Where(x => x.Id == id && x.UserId == userId && x.Active == true)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.Active, false)
                    .SetProperty(x => x.UpdatedAt, now)
                );

            return rowsAffected > 0;
        }

        /// <summary>
        /// Retrieves the identifiers of all active user bank cards linked to the specified bank for a user.
        /// </summary>
        /// <param name="userId">Authenticated user identifier.</param>
        /// <param name="bankId">Catalog bank identifier whose active user cards should be collected.</param>
        /// <returns>List of active user bank card identifiers.</returns>
        public async Task<List<int>> GetActiveUserBankCardIdsByUserAndBankIdsAsync(int userId, int bankId)
        {
            if (bankId <= 0)
                return new List<int>();

            return await _CoreReplicaNodeDatabase.UserBankCard
                .AsNoTracking()
                .Where(x => x.UserId == userId && x.BankId == bankId && x.Active == true)
                .Select(x => x.Id)
                .ToListAsync();
        }

        /// <summary>
        /// Inactivates all active user bank cards whose identifiers are contained in the provided list.
        /// </summary>
        /// <param name="userId">Authenticated user identifier.</param>
        /// <param name="userBankCardIds">Identifiers of user bank card records to inactivate.</param>
        /// <returns>Number of affected user bank card records.</returns>
        public async Task<int> InactivateUserBankCardsByIdsAsync(int userId, List<int> userBankCardIds)
        {
            if (userBankCardIds.Count == 0)
                return 0;

            DateTime now = DateTime.Now;

            return await _CoreMainNodeDatabase.UserBankCard
                .Where(x => x.UserId == userId && userBankCardIds.Contains(x.Id) && x.Active == true)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.Active, false)
                    .SetProperty(x => x.UpdatedAt, now)
                );
        }

        /// <summary>
        /// Search for a list of user bank card
        /// </summary>
        /// <param name="page">int</param>
        /// <param name="pageSize">int</param>
        /// <param name="bankId">int</param>
        /// <param name="userId">int</param>
        /// <param name="active">bool</param>
        /// <param name="flag">string</param>
        /// <returns>UserBankCardView</returns>
        public async Task<(List<UserBankCardView>, int)> GetUserBankCard(int page, int pageSize, int? bankId, int userId, bool active, string? flag)
        {
            List<UserBankCardView> items = new();
            StringBuilder query = new();
            DynamicParameters param = new();

            query.Append(@"
                select 
                    ubc.id as UserBankCardId,
                    ubc.name  as UserBankCardName,
                    ubc.active  as Active,
                    ubc.expired_at as ExpiredAt,
                    b.name as BankName,
                    bc.name as BankCardName,
                    bct.name  as BankCardType,
                    bcf.name as BankCardFlag,
                    count(*) over() as Records
                from accounts.user_bank_card ubc
                    inner join accounts.bank b 
                        on ubc.bank_id = b.id 
                    inner join accounts.bank_card bc 
                        on ubc.card_id = bc.id 
                            and ubc.bank_id  = bc.bank_id
                    inner join accounts.bank_card_type bct 
                        on bc.card_type = bct.id 
                    inner join accounts.bank_card_flag bcf 
    	                on bc.flag_id = bcf.id 
                where  ubc.user_id = @userId
                    and ubc.active = @active
                    and b.active = true
                    and bc.active = true
                    and bct.active = true
                    and bcf.active = true
            ");

            param.Add("userId", userId);

            param.Add("active", active);

            if (bankId != null)
            {
                query.Append("and b.id = @bankId ");
                param.Add("bankId", bankId);
            }

            if (flag != null)
            {
                query.Append("and bcf.name = @flag ");
                param.Add("flag", flag);
            }

            query.Append(@"
                order by ubc.id
                limit @limit
                offset @offset
            ");

            param.Add("limit", pageSize);
            param.Add("offset", (page - 1) * pageSize);

            var connection = _CoreReplicaNodeDatabase.Database.GetDbConnection();
            items.AddRange(
                await connection.QueryAsync<UserBankCardView>(
                    query.ToString(),
                    param
                )
            );

            return (items, items.Any() ? items.FirstOrDefault().Records : 0);
        }
    }
}
