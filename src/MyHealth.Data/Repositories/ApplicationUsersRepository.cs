using Microsoft.AspNetCore.Identity;
using MyHealth.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore; // Added for ToListAsync

namespace MyHealth.Data.Repositories
{
    public class ApplicationUsersRepository
    {
        private readonly MyHealthContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ApplicationUsersRepository(MyHealthContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Changed to nullable return because user might not exist
        public async Task<ApplicationUser?> GetAsync(string username)
        {
            var user = await GetByUserNameAsync(username);
            return user != null ? Build(user) : null;
        }

        public async Task<ApplicationUser?> GetByUserNameAsync(string username)
        {
            return await _userManager.FindByNameAsync(username);
        }

        // FIXED: Only ONE public GetByIdAsync that takes an 'int'
        public async Task<ApplicationUser?> GetByIdAsync(int id)
        {
            // Identity's FindByIdAsync ALWAYS takes a string, so we convert here
            return await _userManager.FindByIdAsync(id.ToString());
        }

        public async Task<IEnumerable<ApplicationUser>> GetAsync(int pageSize, int pageCount)
        {
            var adminUsers = await _userManager.GetUsersForClaimAsync(new Claim("ManageUsers", "Allowed"));
            var tenantManagerUsers = await _userManager.GetUsersForClaimAsync(new Claim("ManageTenants", "Allowed"));

            var users = _context.Users
                .Where(u => tenantManagerUsers.Contains(u) && !adminUsers.Contains(u))
                .OrderBy(p => p.UserName)
                .Skip(pageSize * pageCount)
                .Take(pageSize)
                .ToList();

            return users.Select(u => Build(u)).ToList();
        }

        public async Task<bool> AddTenantManagerAsync(ApplicationUser user, string password)
        {
            var newUser = await AddInternalAsync(user, password);
            if (newUser != null)
                return await SetTenantManagerRole(newUser);

            return false;
        }

        public async Task<bool> AddAsync(ApplicationUser user, string password)
        {
            var newUser = await AddInternalAsync(user, password);
            return newUser != null;
        }

        private async Task<ApplicationUser?> AddInternalAsync(ApplicationUser user, string password)
        {
            var result = await _userManager.CreateAsync(user, password);
            return result.Succeeded ? user : null;
        }

        public async Task<bool> SetTenantManagerRole(ApplicationUser user)
        {
            var result = await _userManager.AddClaimAsync(user, new Claim("ManageTenants", "Allowed"));
            return result.Succeeded;
        }

        public async Task<bool> UpdateAsync(ApplicationUser user)
        {
            // This now calls the public GetByIdAsync(int id) correctly
            var existingUser = await GetByIdAsync(user.Id);

            if (existingUser == null) return false;

            existingUser.FirstName = user.FirstName;
            existingUser.LastName = user.LastName;
            existingUser.Email = user.Email;
            existingUser.UserName = user.UserName;
            existingUser.TenantId = user.TenantId;

            var updateResult = await _userManager.UpdateAsync(existingUser);
            return updateResult.Succeeded;
        }

        public async Task<bool> DeleteAsync(string username)
        {
            var user = await GetByUserNameAsync(username);
            if (user != null)
            {
                var result = await _userManager.DeleteAsync(user);
                return result.Succeeded;
            }
            return false;
        }

        public async Task<bool> ChangePassword(ApplicationUser user, string password)
        {
            await _userManager.RemovePasswordAsync(user);
            var result = await _userManager.AddPasswordAsync(user, password);
            return result.Succeeded;
        }

        private ApplicationUser Build(ApplicationUser user)
        {
            // Standard mapping logic
            return new ApplicationUser
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                UserName = user.UserName,
                TenantId = user.TenantId
            };
        }
    }
}