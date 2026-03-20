using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyHealth.Data;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using MyHealth.Model;
using System.Collections.Generic;
using System.Security.Claims;
using MyHealth.Data.Repositories;
using System;
using MyHealth.API.Validators;

namespace MyHealth.API.Controllers
{
    // Structs are fine, but in .NET 8, 'record' is often used for DTOs. 
    // Kept as structs to match your existing logic.
    public struct ApplicationUserAddRequest
    {
        public ApplicationUser user { get; set; }
        public string? password { get; set; }
    }

    public struct ApplicationUserResponse
    {
        public bool status { get; set; }
        public string? message { get; set; }
    }

    [ResponseCache(Duration = 0, NoStore = true, VaryByHeader = "*")]
    [Route("api/[controller]")]
    [ApiController] // Added for better API behavior in .NET 8
    [Authorize]
    public class UsersController : ControllerBase // Changed from Controller to ControllerBase
    {
        private readonly ApplicationUsersRepository _applicationUsersRepository;
        private readonly MyHealthContext _Context;
        private readonly ApplicationUserValidators _userValidators;
        private readonly List<string> _allowedClaims;

        public UsersController(
            ApplicationUsersRepository applicationUsersRepository,
            ApplicationUserValidators userValidators,
            MyHealthContext context)
        {
            _applicationUsersRepository = applicationUsersRepository;
            _Context = context;
            _userValidators = userValidators;

            _allowedClaims = new List<string> { "ManageUsers", "ManageTenants" };
        }

        [HttpGet]
        [Authorize(Roles = "Admin")] // Standardized Role check
        public async Task<IEnumerable<ApplicationUser>> Get(int pageSize, int pageCount)
        {
            return await _applicationUsersRepository.GetAsync(pageSize, pageCount);
        }

        [HttpGet("{username}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApplicationUser>> GetAsync(string username)
        {
            var user = await _applicationUsersRepository.GetAsync(username);
            if (user == null) return NotFound();
            return Ok(user);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ApplicationUserResponse> AddAsync([FromBody] ApplicationUserAddRequest request)
        {
            if (request.user == null) return GetResponse(false, "User data is missing");

            if (!await _userValidators.ValidatePasswordAsync(request.user, request.password ?? ""))
                return GetResponse(false, _userValidators.InvalidPasswordMessage);

            if (!await _userValidators.ValidateUserName(request.user.UserName ?? ""))
                return GetResponse(false, _userValidators.InvalidUserNameMessage);

            var result = await _applicationUsersRepository.AddTenantManagerAsync(request.user, request.password ?? "");

            return GetResponse(result);
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        public async Task<ApplicationUserResponse> UpdateAsync([FromBody] ApplicationUserAddRequest request)
        {
            if (request.user == null) return GetResponse(false, "User data is missing");

            // FIX: Ensure ID is an int. We call GetByIdAsync(int)
            var user = await _applicationUsersRepository.GetByIdAsync(request.user.Id);

            if (user == null)
                return GetResponse(false, "User not found");

            if (request.password != null && !await _userValidators.ValidatePasswordAsync(request.user, request.password))
                return GetResponse(false, _userValidators.InvalidPasswordMessage);

            if (user.UserName != request.user.UserName && !await _userValidators.ValidateUserName(request.user.UserName ?? ""))
                return GetResponse(false, _userValidators.InvalidUserNameMessage);

            var result = await _applicationUsersRepository.UpdateAsync(request.user);

            if (!result)
                return GetResponse(false, "Update failed");

            if (!string.IsNullOrEmpty(request.password))
            {
                var passwordChangeResult = await _applicationUsersRepository.ChangePassword(user, request.password);
                if (!passwordChangeResult)
                    return GetResponse(false, "Password change failed");
            }

            return GetResponse(true);
        }

        [HttpDelete("{username}")]
        [Authorize(Roles = "Admin")]
        public async Task<ApplicationUserResponse> DeleteAsync(string username)
        {
            var result = await _applicationUsersRepository.DeleteAsync(username);
            return GetResponse(result);
        }

        [HttpGet("current/avatar")]
        public FileContentResult GetCurrentUserAvatar()
        {
            // Placeholder: In production, fetch the actual user's avatar
            var avatarBase64 = "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg==";
            return File(Convert.FromBase64String(avatarBase64), "image/png");
        }

        [HttpGet("current/user")]
        public async Task<string?> GetCurrentUserAsync()
        {
            return await _Context.Users
                .Where(u => u.UserName == User.Identity!.Name)
                .Select(u => u.UserName)
                .FirstOrDefaultAsync();
        }

        [HttpGet("current/claims")]
        public IActionResult GetCurrentClaimsAsync()
        {
            var claims = new Dictionary<string, bool>();

            foreach (Claim claim in User.Claims)
            {
                if (_allowedClaims.Contains(claim.Type))
                {
                    // Case-insensitive check for "Allowed"
                    claims[claim.Type] = string.Equals(claim.Value, "Allowed", StringComparison.OrdinalIgnoreCase);
                }
            }

            return Ok(claims);
        }

        [HttpGet("current/tenant")]
        public async Task<int?> GetCurrentTenantAsync()
        {
            return await _Context.Users
                .Where(u => u.UserName == User.Identity!.Name)
                .Select(u => u.TenantId)
                .FirstOrDefaultAsync();
        }

        private ApplicationUserResponse GetResponse(bool status, string? message = null)
        {
            return new ApplicationUserResponse
            {
                status = status,
                message = message
            };
        }
    }
}