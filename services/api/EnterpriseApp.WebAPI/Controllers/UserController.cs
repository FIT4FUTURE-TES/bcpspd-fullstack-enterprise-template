// src/WebAPI/Controllers/UserController.cs

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System;
using EnterpriseApp.Core.Authorization;
using EnterpriseApp.Core.Service_Interfaces;
using EnterpriseApp.Core.Entities;
using EnterpriseApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EnterpriseApp.WebAPI.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize(Policy = AppPolicies.ReadOnlyPlus)]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ApplicationDbContext _db;

        public UserController(IUserService userService, ApplicationDbContext db)
        {
            _userService = userService;
            _db          = db;
        }

        // GET api/v1/user â€” paginated user list, Admin+ only
        [HttpGet]
        [Authorize(Policy = AppPolicies.AdminPlus)]
        public async Task<IActionResult> GetAllUsers([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var query = _db.Users
                .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
                .OrderBy(u => u.CreatedAt);

            var total = await _db.Users.CountAsync();
            var users = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(u => new
                {
                    u.Id,
                    u.Email,
                    u.FirstName,
                    u.LastName,
                    u.IsActive,
                    u.TwoFactorEnabled,
                    u.LockedOutUntil,
                    u.FailedLoginAttempts,
                    u.CreatedAt,
                    IsLockedOut = u.LockedOutUntil != null && u.LockedOutUntil > DateTime.UtcNow,
                    Role = u.UserRoles.Select(ur => ur.Role.Name).FirstOrDefault() ?? "Unknown"
                })
                .ToListAsync();

            return Ok(new { users, total, page, pageSize });
        }

        // POST api/v1/user â€” Admin+ only
        [HttpPost]
        [Authorize(Policy = AppPolicies.AdminPlus)]
        public async Task<IActionResult> CreateUser([FromBody] UserCreationRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var newUser = await _userService.CreateUserAsync(request.Username, request.Email, request.Password);
                return CreatedAtAction(nameof(GetUserByEmail), new { email = newUser.Email }, newUser);
            }
            catch (Exception)
            {
                return StatusCode(500, "An error occurred while creating the user.");
            }
        }

        // GET api/v1/user/{email} â€” Manager+
        [HttpGet("{email}")]
        [Authorize(Policy = AppPolicies.ManagerPlus)]
        public async Task<IActionResult> GetUserByEmail(string email)
        {
            var user = await _userService.GetUserByEmailAsync(email);
            if (user == null)
                return NotFound();
            return Ok(user);
        }

        // PATCH api/v1/user/{id}/status â€” activate or deactivate a user, Admin+
        [HttpPatch("{id:guid}/status")]
        [Authorize(Policy = AppPolicies.AdminPlus)]
        public async Task<IActionResult> SetUserStatus(Guid id, [FromBody] SetUserStatusRequest request)
        {
            var user = await _db.Users.FindAsync(id);
            if (user is null)
                return NotFound(new { message = "User not found." });

            user.IsActive  = request.IsActive;
            user.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            return Ok(new { message = $"User {user.Email} has been {(request.IsActive ? "activated" : "deactivated")}." });
        }

        // PATCH api/v1/user/{id}/role â€” change a user's role, Admin+
        [HttpPatch("{id:guid}/role")]
        [Authorize(Policy = AppPolicies.AdminPlus)]
        public async Task<IActionResult> SetUserRole(Guid id, [FromBody] SetUserRoleRequest request)
        {
            var user = await _db.Users
                .Include(u => u.UserRoles)
                .FirstOrDefaultAsync(u => u.Id == id);
            if (user is null)
                return NotFound(new { message = "User not found." });

            var role = await _db.Roles.FirstOrDefaultAsync(r => r.Name == request.Role);
            if (role is null)
                return BadRequest(new { message = $"Role '{request.Role}' does not exist." });

            _db.UserRoles.RemoveRange(user.UserRoles);
            _db.UserRoles.Add(new UserRole { UserId = id, RoleId = role.Id, AssignedAt = DateTime.UtcNow });
            user.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            return Ok(new { message = $"User {user.Email} role changed to {request.Role}." });
        }

        // POST api/v1/user/{id}/unlock â€” Admin+
        [HttpPost("{id:guid}/unlock")]
        [Authorize(Policy = AppPolicies.AdminPlus)]
        public async Task<IActionResult> UnlockUser(Guid id)
        {
            var user = await _db.Users.FindAsync(id);
            if (user is null)
                return NotFound(new { message = "User not found." });

            user.FailedLoginAttempts = 0;
            user.LockedOutUntil      = null;
            user.UpdatedAt           = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            return Ok(new { message = $"Account for {user.Email} has been unlocked." });
        }

        // GET api/v1/user/{id}/lockout-status â€” Admin+
        [HttpGet("{id:guid}/lockout-status")]
        [Authorize(Policy = AppPolicies.AdminPlus)]
        public async Task<IActionResult> GetLockoutStatus(Guid id)
        {
            var user = await _db.Users.FindAsync(id);
            if (user is null)
                return NotFound(new { message = "User not found." });

            return Ok(new
            {
                userId              = user.Id,
                email               = user.Email,
                isLockedOut         = user.IsLockedOut,
                lockedUntil         = user.LockedOutUntil,
                failedLoginAttempts = user.FailedLoginAttempts
            });
        }
    }

    public class UserCreationRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Email    { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public record SetUserStatusRequest(bool IsActive);
    public record SetUserRoleRequest(string Role);
}


