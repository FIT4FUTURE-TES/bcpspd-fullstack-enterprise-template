using Dapper;
using Microsoft.EntityFrameworkCore;
using EnterpriseApp.Core.Entities;
using EnterpriseApp.Core.Interfaces;
using EnterpriseApp.Core.Service_Interfaces;
using EnterpriseApp.Infrastructure.Repositories;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace EnterpriseApp.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly IConnectionFactory _connectionFactory;

        public UserRepository(IConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<User> AddUserAsync(User user)
        {
            // SQL for inserting a new user and returning the generated ID (if applicable, depends on DB)
            // Example for SQL Server (using OUTPUT) or a similar command for Postgres (using RETURNING)
            var sql = @"
                INSERT INTO Users (FirstName, LastName, Email, Username, PasswordHash) 
                OUTPUT INSERTED.Id 
                VALUES (@FirstName, @LastName, @Email, @Username, @PasswordHash);";

            using (IDbConnection connection = _connectionFactory.CreateConnection())
            {
                // Dapper's ExecuteScalarAsync can return the newly generated ID
                // assuming the 'Id' property on the User entity is what you need.
                Guid newId = await connection.ExecuteScalarAsync<Guid>(sql, user);
                user.Id = newId;
                return user;
            }
        }

        public async Task<User?> GetUserByIdAsync(Guid id)
        {
            var sql = "SELECT * FROM Users WHERE Id = @Id";

            using (IDbConnection connection = _connectionFactory.CreateConnection())
            {
                // QuerySingleOrDefaultAsync is perfect for a single record lookup
                return await connection.QuerySingleOrDefaultAsync<User>(sql, new { Id = id });
            }
        }

        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            var sql = "SELECT * FROM Users WHERE Username = @Username";

            using (IDbConnection connection = _connectionFactory.CreateConnection())
            {
                return await connection.QuerySingleOrDefaultAsync<User>(sql, new { Username = username });
            }
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            var sql = "SELECT * FROM Users";

            using (IDbConnection connection = _connectionFactory.CreateConnection())
            {
                // QueryAsync returns a collection of the specified type
                return await connection.QueryAsync<User>(sql);
            }
        }

        public async Task UpdateUserAsync(User user)
        {
            var sql = @"
                UPDATE Users 
                SET FirstName = @FirstName, LastName = @LastName, Email = @Email, Username = @Username
                WHERE Id = @Id;";

            using (IDbConnection connection = _connectionFactory.CreateConnection())
            {
                // ExecuteAsync is used for non-query operations (INSERT, UPDATE, DELETE)
                await connection.ExecuteAsync(sql, user);
            }
        }

        public async Task DeleteUserAsync(Guid id)
        {
            var sql = "DELETE FROM Users WHERE Id = @Id";

            using (IDbConnection connection = _connectionFactory.CreateConnection())
            {
                await connection.ExecuteAsync(sql, new { Id = id });
            }
        }

        public Task<User> GetByIdAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<User> GetByEmailAsync(string email)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<User>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<Guid> AddAsync(User user)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateAsync(User user)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(Guid id)
        {
            throw new NotImplementedException();
        }
    }
}