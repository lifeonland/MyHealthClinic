using Microsoft.AspNetCore.Identity;

namespace MyHealth.Model
{
    public class ApplicationUser : IdentityUser<int>
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public int TenantId { get; set; } // Required for the multi-tenant logic in this app
    }
}