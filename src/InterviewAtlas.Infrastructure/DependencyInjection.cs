using InterviewAtlas.Application.Clients;
using InterviewAtlas.Application.ClientUnits;
using InterviewAtlas.Application.IdentityAdmin;
using InterviewAtlas.Application.InterviewLogs;
using InterviewAtlas.Infrastructure.Data;
using InterviewAtlas.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace InterviewAtlas.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default")
                               ?? throw new InvalidOperationException("Connection string 'Default' not found.");


        services.AddDbContext<AppDbContext>(opt =>
        {
            opt.UseNpgsql(connectionString);
            opt.EnableSensitiveDataLogging();
            opt.EnableDetailedErrors();
            opt.LogTo(Console.WriteLine, LogLevel.Information);
        });

        services
            .AddIdentityCore<ApplicationUser>(options => { options.User.RequireUniqueEmail = true; })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<AppDbContext>();

        services
            .AddScoped<IClientService, ClientService>()
            .AddScoped<IClientUnitService, ClientUnitService>()
            .AddScoped<IInterviewLogService, InterviewLogService>()
            .AddScoped<IIdentityAdminService, IdentityAdminService>();

        return services;
    }
}
