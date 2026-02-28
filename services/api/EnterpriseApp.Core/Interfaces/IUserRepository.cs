// src/Core/Repositories/IUserRepository.cs

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EnterpriseApp.Core.Entities;

namespace EnterpriseApp.Core.Interfaces
{
    /// <summary>
    /// Defines the contract for user data access.
    /// This interface follows the Repository Pattern, abstracting the data source.
    /// </summary>
    public interface IUserRepository
    {
        Task<User> GetByIdAsync(Guid id);
        Task<User> GetByEmailAsync(string email);
        Task<IEnumerable<User>> GetAllAsync();
        Task<Guid> AddAsync(User user);
        Task<bool> UpdateAsync(User user);
        Task<bool> DeleteAsync(Guid id);
    }
}
