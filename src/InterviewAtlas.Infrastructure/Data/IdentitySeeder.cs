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
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));

        // Admin user
        var adminEmail = configuration["Seed:AdminEmail"] ?? "admin@local";
        var adminPassword = configuration["Seed:AdminPassword"] ?? "Admin123$";

        var admin = await userManager.FindByEmailAsync(adminEmail);
        if (admin is null)
        {
            admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(admin, adminPassword);
            if (result.Succeeded) await userManager.AddToRoleAsync(admin, adminRole);
        }
        else
        {
            if (!await userManager.IsInRoleAsync(admin, adminRole))
                await userManager.AddToRoleAsync(admin, adminRole);
        }

        // Member user
        var memberEmail = configuration["Seed:MemberEmail"] ?? "member@local";
        var memberPassword = configuration["Seed:MemberPassword"] ?? "Member123$";

        var member = await userManager.FindByEmailAsync(memberEmail);
        if (member is null)
        {
            member = new ApplicationUser
            {
                UserName = memberEmail,
                Email = memberEmail,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(member, memberPassword);
            if (result.Succeeded) await userManager.AddToRoleAsync(member, memberRole);
        }
        else
        {
            if (!await userManager.IsInRoleAsync(member, memberRole))
                await userManager.AddToRoleAsync(member, memberRole);
        }
    }
}