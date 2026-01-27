using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace InterviewAtlas.Infrastructure.Data;

public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider rootServices, IConfiguration configuration)
    {
        var envName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
            ?? Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT")
            ?? "Production";

        if (!string.Equals(envName, "Development", StringComparison.OrdinalIgnoreCase))
            return;

        await using var scope = rootServices.CreateAsyncScope();

        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        const string adminRole = "Admin";
        const string memberRole = "Member";

        foreach (var role in new[] { adminRole, memberRole })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        var adminEmail = configuration["Seed:AdminEmail"] ?? "admin@local";
        var adminPassword = configuration["Seed:AdminPassword"] ?? "Admin123$";

        var existing = await userManager.FindByEmailAsync(adminEmail);
        if (existing is null)
        {
            var user = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(user, adminPassword);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, adminRole);
            }
        }
        else
        {
            if (!await userManager.IsInRoleAsync(existing, adminRole))
                await userManager.AddToRoleAsync(existing, adminRole);
        }
    }
}
