using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MyHealth.Data; // Ensure this matches your namespace
using MyHealth.Model;

var builder = WebApplication.CreateBuilder(args);

// 1. Add Services
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<MyHealthContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddIdentity<ApplicationUser, IdentityRole<int>>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddEntityFrameworkStores<MyHealthContext>()
    .AddDefaultTokenProviders()
    .AddDefaultUI(); // This ensures the Identity UI (Login/Register) still works

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages(); // Required for Identity UI pages

var app = builder.Build();

// 2. Configure Middleware
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();