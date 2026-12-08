using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using SportsStore.Core.Entities.Identity;

namespace SportsStore.Infrastructure.Data
{
    public static class IdentitySeed
    {
        public static async Task SeedAsync(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager, IConfiguration configuration)
        {
            foreach (var role in new[] { Roles.Admin, Roles.Customer })
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            var adminEmail = configuration["AdminUser:Email"];
            var adminPassword = configuration["AdminUser:Password"];

            if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(adminPassword))
                return;

            if (await userManager.FindByEmailAsync(adminEmail) != null)
                return;

            var adminUser = new AppUser {
                DisplayName = "Admin",
                Email = adminEmail,
                UserName = adminEmail
            };

            var result = await userManager.CreateAsync(adminUser, adminPassword);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Admin seed failed: {errors}");
            }

            await userManager.AddToRoleAsync(adminUser, Roles.Admin);
        }
    }
}
