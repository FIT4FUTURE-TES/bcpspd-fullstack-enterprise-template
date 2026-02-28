// src/Core/Services/IUserService.cs

using System;
using System.Threading.Tasks;
using EnterpriseApp.Core.Entities;

namespace EnterpriseApp.Core.Service_Interfaces
{
    /// <summary>
    /// Defines the contract for user-related business logic.
    /// </summary>
    public interface IUserService
    {
        Task<User> CreateUserAsync(string username, string email, string password);
        Task<User> GetUserByEmailAsync(string email);
        Task<bool> ValidateUserCredentialsAsync(string email, string password);
    }
}
