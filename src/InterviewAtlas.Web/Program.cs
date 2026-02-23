using System.Net;
using InterviewAtlas.Web.Api;
using InterviewAtlas.Web.Components;
using InterviewAtlas.Web.Diagnostics;
using Microsoft.AspNetCore.Components.Server.Circuits;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Options;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

// Surface Blazor Server event/circuit failures in logs and error UI (especially useful when a click seems to do nothing)
builder.Services.AddServerSideBlazor().AddCircuitOptions(o => o.DetailedErrors = builder.Environment.IsDevelopment());

var dpKeysPath = builder.Environment.IsDevelopment()
    ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "InterviewAtlas",
        "dpkeys")
    : "/var/dpkeys";

builder.Services
    .AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(dpKeysPath));

builder.Services.AddOptions<ApiOptions>()
    .Bind(builder.Configuration.GetSection(ApiOptions.SectionName))
    .Validate(o => !string.IsNullOrWhiteSpace(o.BaseUrl), "Api:BaseUrl is required");

builder.Services.AddTransient<CookieDelegatingHandler>();

builder.Services.AddHttpClient<ApiClient>((sp, http) =>
    {
        var options = sp.GetRequiredService<IOptions<ApiOptions>>().Value;
        http.BaseAddress = new Uri(options.BaseUrl);
    })
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
    {
        UseCookies = true,
        CookieContainer = new CookieContainer(),
        AllowAutoRedirect = false
    });

builder.Services.AddScoped<AuthState>();
builder.Services.AddMudServices();

// Blazor Server circuit diagnostics (helps debug why onclick doesn't reach server)
builder.Services.AddSingleton<CircuitHandler, BlazorCircuitLogger>();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

app.Logger.LogInformation("Web starting. Environment={Env}. DataProtectionKeysPath={DpKeysPath}",
    app.Environment.EnvironmentName, dpKeysPath);

if (app.Environment.IsDevelopment()) app.UseDeveloperExceptionPage();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", true);
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.Use(async (ctx, next) =>
{
    if (ctx.Request.Path.StartsWithSegments("/_blazor"))
        app.Logger.LogInformation("Incoming /_blazor request: {Method} {Path}", ctx.Request.Method, ctx.Request.Path);
    await next();
});


app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
