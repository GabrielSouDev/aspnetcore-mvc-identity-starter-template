using IManager.Web.Data.Persistence;
using IManager.Web.Models.Entities.User;
using IManager.Web.Models.ViewModels.Account;
using Microsoft.AspNetCore.Identity;

namespace IManager.Web.Extensions;

public static class InitializeExtensions
{
    public static async Task Initialize(this WebApplication app)
    {
        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();

            var adminRequest = app.Configuration.GetSection("AdminUser").Get<RegisterViewModel>()
                ?? throw new Exception("AdminUser config not found");

            await db.SeedDataAsync(userManager, roleManager, adminRequest);
        }
    }
}