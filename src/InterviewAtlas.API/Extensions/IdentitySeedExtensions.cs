using InterviewAtlas.Infrastructure.Data;

namespace InterviewAtlas.API.Extensions;

public static class IdentitySeedExtensions
{
    public static async Task SeedIdentityAsync(this WebApplication app)
    {
        await IdentitySeeder.SeedAsync(app.Services, app.Configuration);
    }
}
