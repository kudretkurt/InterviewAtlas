using System.Security.Claims;
using InterviewAtlas.Application.ClientUnits;
using Microsoft.AspNetCore.Authorization;

namespace InterviewAtlas.API.Endpoints;

public static class ClientUnitEndpoints
{
    public static IEndpointRouteBuilder MapClientUnitEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/clients/{clientId:guid}/units", [Authorize] async (
            Guid clientId,
            IClientUnitService service,
            CancellationToken ct) =>
        {
            var items = await service.GetByClientIdAsync(clientId, ct);
            return Results.Ok(items);
        });

        app.MapPost("/api/clients/{clientId:guid}/units", [Authorize(Roles = "Admin")] async (
            Guid clientId,
            CreateClientUnitRequest request,
            IClientUnitService service,
            HttpContext http,
            CancellationToken ct) =>
        {
            var userId = http.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var id = await service.CreateAsync(clientId, request, userId, ct);
            return Results.Created($"/api/units/{id}", new { id });
        });

        app.MapGet("/api/units/{id:guid}", [Authorize]
            async (Guid id, IClientUnitService service, CancellationToken ct) =>
            {
                var item = await service.GetByIdAsync(id, ct);
                return item is null ? Results.NotFound() : Results.Ok(item);
            });

        app.MapPut("/api/units/{id:guid}", [Authorize(Roles = "Admin")] async (
            Guid id,
            UpdateClientUnitRequest request,
            IClientUnitService service,
            HttpContext http,
            CancellationToken ct) =>
        {
            var userId = http.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var ok = await service.UpdateAsync(id, request, userId, ct);
            return ok ? Results.NoContent() : Results.NotFound();
        });

        return app;
    }
}