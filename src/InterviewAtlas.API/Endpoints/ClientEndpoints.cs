using InterviewAtlas.Application.Clients;
using Microsoft.AspNetCore.Authorization;

namespace InterviewAtlas.API.Endpoints;

public static class ClientEndpoints
{
    public static IEndpointRouteBuilder MapClientEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/clients");

        group.MapGet("/", [Authorize] async (IClientService service, CancellationToken ct) =>
        {
            var items = await service.GetAllAsync(ct);
            return Results.Ok(items);
        });

        group.MapGet("/{id:guid}", [Authorize] async (Guid id, IClientService service, CancellationToken ct) =>
        {
            var item = await service.GetByIdAsync(id, ct);
            return item is null ? Results.NotFound() : Results.Ok(item);
        });

        group.MapPost("/", [Authorize(Roles = "Admin")] async (
            CreateClientRequest request,
            IClientService service,
            HttpContext http,
            CancellationToken ct) =>
        {
            var userId = http.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var id = await service.CreateAsync(request, userId, ct);
            return Results.Created($"/api/clients/{id}", new { id });
        });

        group.MapPut("/{id:guid}", [Authorize(Roles = "Admin")] async (
            Guid id,
            UpdateClientRequest request,
            IClientService service,
            HttpContext http,
            CancellationToken ct) =>
        {
            var userId = http.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var ok = await service.UpdateAsync(id, request, userId, ct);
            return ok ? Results.NoContent() : Results.NotFound();
        });

        return app;
    }
}
