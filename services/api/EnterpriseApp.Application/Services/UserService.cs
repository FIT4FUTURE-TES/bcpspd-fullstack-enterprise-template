// src/Application/Services/UserService.cs

using System;
using System.Threading.Tasks;
using EnterpriseApp.Core.Entities;
using EnterpriseApp.Core.Interfaces;
using EnterpriseApp.Core.Service_Interfaces;

namespace EnterpriseApp.Application.Services
{
    /// <summary>
    /// Implements the core business logic for user management.
    /// This service depends on the IUserRepository interface, not a concrete implementation.
    /// </summary>
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User> CreateUserAsync(string username, string email, string password)
        {
            // TODO: Implement password hashing logic before saving to the repository
            var user = new User
            {
                Email = email,
                FirstName = username, // Using username as FirstName for now
                LastName = string.Empty,
                PasswordHash = "TODO: HASHED_PASSWORD_HERE",
                IsActive = true,
                EmailVerified = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _userRepository.AddAsync(user);
            return user;
        }

        public async Task<User> GetUserByEmailAsync(string email)
        {
            return await _userRepository.GetByEmailAsync(email);
        }

        public async Task<bool> ValidateUserCredentialsAsync(string email, string password)
        {
            var user = await _userRepository.GetByEmailAsync(email);
            if (user == null)
            {
                return false;
            }

            // TODO: Implement password verification logic here
            return true;
        }
    }
}
