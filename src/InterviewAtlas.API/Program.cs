using InterviewAtlas.API.Endpoints;
using InterviewAtlas.API.Extensions;
using InterviewAtlas.Infrastructure;
using InterviewAtlas.Infrastructure.Data;
using Microsoft.AspNetCore.DataProtection;

var builder = WebApplication.CreateBuilder(args);

var dpKeysPath = builder.Environment.IsDevelopment()
    ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "InterviewAtlas",
        "dpkeys")
    : "/var/dpkeys";

builder.Services
    .AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(dpKeysPath));

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddInfrastructure(builder.Configuration);

// NOTE: AddIdentityApiEndpoints already configures the required Identity auth schemes.
// Calling AddIdentityCookies() here would register the same schemes twice.
builder.Services.AddAuthorization();

builder.Services
    .AddIdentityApiEndpoints<ApplicationUser>();

var app = builder.Build();

app.UseApiExceptionHandling();

await app.ApplyMigrationsAsync();
await app.SeedIdentityAsync();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// In docker-compose we typically run HTTP inside the network.
// Avoid redirecting login/auth endpoints to https:// (there's no TLS termination here).
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapIdentityApi<ApplicationUser>();

app.MapApiEndpoints();

app.Run();