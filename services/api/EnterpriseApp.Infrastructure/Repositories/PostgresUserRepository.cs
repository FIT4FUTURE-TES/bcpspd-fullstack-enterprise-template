using EnterpriseApp.Core.Entities;
using EnterpriseApp.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;

namespace EnterpriseApp.Infrastructure.Repositories
{
    public class PostgresUserRepository : IUserRepository
    {
        private readonly IConnectionFactory _connectionFactory;

        public PostgresUserRepository(IConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<User> GetByIdAsync(Guid id)
        {
            var sql = "SELECT * FROM Users WHERE Id = @Id";
            using (IDbConnection db = _connectionFactory.CreateConnection())
            {
                // Dapper works the same way regardless of the underlying ADO.NET connection (SqlConnection or NpgsqlConnection)
                return await db.QuerySingleOrDefaultAsync<User>(sql, new { Id = id });
            }
        }

        public async Task<Guid> AddAsync(User user)
        {
            // PostgreSQL often uses RETURNING clause to get the new ID
            var sql = @"
                INSERT INTO Users (Id, FirstName, LastName, Email, Username, PasswordHash) 
                VALUES (@Id, @FirstName, @LastName, @Email, @Username, @PasswordHash)
                RETURNING Id;";

            if (user.Id == Guid.Empty)
            {
                user.Id = Guid.NewGuid();
            }

            using (IDbConnection db = _connectionFactory.CreateConnection())
            {
                var newId = await db.ExecuteScalarAsync<Guid>(sql, user);
                return newId;
            }
        }

        // --- Boilerplate implementations for remaining methods ---
        public Task<User> GetUserByIdAsync(int id) => throw new NotImplementedException("Use GetByIdAsync(Guid id) for consistency.");
        public Task<User?> GetUserByUsernameAsync(string username) => throw new NotImplementedException("Method not implemented for PostgreSQL.");
        public Task<IEnumerable<User>> GetAllUsersAsync() => throw new NotImplementedException("Method not implemented for PostgreSQL.");
        public Task UpdateUserAsync(User user) => throw new NotImplementedException("Method not implemented for PostgreSQL.");
        public Task DeleteUserAsync(int id) => throw new NotImplementedException("Method not implemented for PostgreSQL.");
        public Task<User> GetByEmailAsync(string email) => throw new NotImplementedException("Method not implemented for PostgreSQL.");
        public Task<IEnumerable<User>> GetAllAsync() => throw new NotImplementedException("Method not implemented for PostgreSQL.");
        public Task<bool> UpdateAsync(User user) => throw new NotImplementedException("Method not implemented for PostgreSQL.");
        public Task<bool> DeleteAsync(Guid id) => throw new NotImplementedException("Method not implemented for PostgreSQL.");
    }
}
