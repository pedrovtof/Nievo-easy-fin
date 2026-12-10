using System.Text;
using Dapper;
using Microsoft.EntityFrameworkCore;
using NievoEasyFin.Application.Data.Context.Database;
using NievoEasyFin.Application.Data.Entities;
using NievoEasyFin.Application.Data.Views;

namespace NievoEasyFin.Application.Models
{
    public class UserBankModel : UserBankEntity
    {
        private readonly CoreOrigin _CoreMainNodeDatabase;

        private readonly CoreReplica _CoreReplicaNodeDatabase;

        public UserBankModel(CoreOrigin coreMainNodeDatabase, CoreReplica coreReplicaNodeDatabase)
        {
            _CoreMainNodeDatabase = coreMainNodeDatabase;
            _CoreReplicaNodeDatabase = coreReplicaNodeDatabase;
        }

        /// <summary>
        /// Search for a User Bank active
        /// </summary>
        /// <param name="userId">int</param>
        /// <param name="bankId">int</param>
        /// <returns>UserBankEntity</returns>
        public async Task<UserBankEntity> GetUserBankByUserAndBankAsync(int userId, int bankId)
            => await _CoreReplicaNodeDatabase.UserBank.FirstOrDefaultAsync(x => x.UserId == userId && x.BankId == bankId && x.Active == true);

        /// <summary>
        /// Retrieves an active user bank account by its primary identifier and owning user identifier.
        /// </summary>
        /// <param name="id">User bank primary identifier.</param>
        /// <param name="userId">Authenticated user identifier.</param>
        /// <returns>The matching active <see cref="UserBankEntity"/>, or null if not found.</returns>
        public async Task<UserBankEntity?> GetUserBankByIdAndUserIdAsync(int id, int userId)
            => await _CoreReplicaNodeDatabase.UserBank
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId && x.Active == true);

        /// <summary>
        /// Checks whether the user still has an active user bank account linked to the specified catalog bank.
        /// </summary>
        /// <param name="userId">Authenticated user identifier.</param>
        /// <param name="bankId">Catalog bank identifier.</param>
        /// <returns>True when at least one active user bank account exists for the bank; otherwise false.</returns>
        public async Task<bool> HasActiveUserBankByUserAndBankAsync(int userId, int bankId)
            => await _CoreMainNodeDatabase.UserBank
                .AsNoTracking()
                .AnyAsync(x => x.UserId == userId && x.BankId == bankId && x.Active == true);

        /// <summary>
        /// Search for all user banks active
        /// </summary>
        /// <param name="userId">int</param>
        /// <returns></returns>
        public async Task<List<UserBanksView>> GetUserBankByUserAsync(int userId)
        {
            StringBuilder query = new();
            DynamicParameters param = new();
            List<UserBanksView> userBanks = new();

            query.Append(@"
                select
                    b.name as Name,
                    b.bank_type as BankType,
                    ub.nick_name as NickName,
                    bt.name as BankTypeName
                from accounts.user_bank ub
                    inner join accounts.bank b
                        on ub.bank_id = b.id
                    inner join accounts.bank_type bt
                        on b.bank_type = bt.id
                where
                    ub.user_id = @userId
                    and ub.active = @Active
                    and b.active = @Active
                    and bt.active = @Active
                order by ub.id;
            ");

            param.Add("userId", userId);
            param.Add("Active", true);

            var connection = _CoreReplicaNodeDatabase.Database.GetDbConnection();

            userBanks.AddRange(
                await connection.QueryAsync<UserBanksView>(
                    query.ToString(),
                    param
                )
            );

            return userBanks;
        }

        /// <summary>
        /// Method to create a new user linked to a bank
        /// </summary>
        /// <param name="userId">int</param>
        /// <param name="nickname">string</param>
        /// <param name="bankId">int</param>
        /// <returns>UserBankEntity</returns>
        public async Task<UserBankEntity> CreateUserBankAsync(int userId, string nickname, int bankId)
        {
            UserBankEntity userBank = new()
            {
                UserId = userId,
                NickName = nickname,
                Active = true,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                BankId = bankId
            };

            await _CoreMainNodeDatabase.UserBank.AddAsync(userBank);
            await _CoreMainNodeDatabase.SaveChangesAsync();

            return userBank;
        }

        /// <summary>
        /// Updates the nickname of an active user bank account.
        /// </summary>
        /// <param name="userId">Authenticated user identifier.</param>
        /// <param name="bankId">Bank identifier.</param>
        /// <param name="nickName">New nickname for the user bank account.</param>
        /// <returns>True when at least one active record is updated; otherwise false.</returns>
        public async Task<bool> UpdateUserBankAsync(int userId, int bankId, string nickName)
        {
            int rowsAffected = await _CoreMainNodeDatabase.UserBank
                .Where(x => x.UserId == userId && x.BankId == bankId && x.Active == true)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.NickName, nickName)
                    .SetProperty(x => x.UpdatedAt, DateTime.Now)
                );

            return rowsAffected > 0;
        }

        /// <summary>
        /// Retrieves all active user bank accounts matching the owning user and nickname.
        /// </summary>
        /// <param name="userId">Authenticated user identifier.</param>
        /// <param name="nickName">User bank account nickname.</param>
        /// <returns>List of matching active <see cref="UserBankEntity"/> records.</returns>
        public async Task<List<UserBankEntity>> GetActiveUserBanksByUserAndNickNameAsync(int userId, string nickName)
            => await _CoreReplicaNodeDatabase.UserBank
                .AsNoTracking()
                .Where(x => x.UserId == userId && x.NickName == nickName && x.Active == true)
                .ToListAsync();

        /// <summary>
        /// Inactivates the specified active user bank account record for the owning user.
        /// </summary>
        /// <param name="userId">Authenticated user identifier.</param>
        /// <param name="userBankId">Identifier of the user bank record to inactivate.</param>
        /// <returns>True when an active record is inactivated; otherwise false.</returns>
        public async Task<bool> InactivateUserBanksByIdAsync(int userId, int userBankId)
        {
            if (userBankId <= 0)
                return false;

            DateTime now = DateTime.Now;

            int rowsAffected = await _CoreMainNodeDatabase.UserBank
                .Where(x => x.UserId == userId && x.Id == userBankId && x.Active == true)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.Active, false)
                    .SetProperty(x => x.UpdatedAt, now)
                );

            return rowsAffected > 0;
        }
    }
}
