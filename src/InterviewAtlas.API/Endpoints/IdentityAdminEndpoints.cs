using InterviewAtlas.Application.IdentityAdmin;
using Microsoft.AspNetCore.Authorization;

namespace InterviewAtlas.API.Endpoints;

public static class IdentityAdminEndpoints
{
    public static IEndpointRouteBuilder MapIdentityAdminEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/admin/identity").RequireAuthorization(new AuthorizeAttribute { Roles = "Admin" });

        group.MapGet("/roles", async (IIdentityAdminService service, CancellationToken ct) =>
        {
            var items = await service.GetRolesAsync(ct);
            return Results.Ok(items);
        });

        group.MapPost("/roles", async (CreateRoleRequest request, IIdentityAdminService service, CancellationToken ct) =>
        {
            var role = await service.CreateRoleAsync(request, ct);
            return Results.Created($"/api/admin/identity/roles/{role.Id}", role);
        });

        group.MapGet("/users", async (IIdentityAdminService service, CancellationToken ct) =>
        {
            var users = await service.GetUsersAsync(ct);
            return Results.Ok(users);
        });

        group.MapGet("/users/{userId}", async (string userId, IIdentityAdminService service, CancellationToken ct) =>
        {
            var item = await service.GetUserRoleAssignmentAsync(userId, ct);
            return item is null ? Results.NotFound() : Results.Ok(item);
        });

        group.MapPut("/users/{userId}/roles", async (string userId, UpdateUserRolesRequest request,
            IIdentityAdminService service, CancellationToken ct) =>
        {
            var ok = await service.UpdateUserRolesAsync(userId, request, ct);
            return ok ? Results.NoContent() : Results.NotFound();
        });

        group.MapGet("/roles/{roleId}/claims", async (string roleId, IIdentityAdminService service,
            CancellationToken ct) =>
        {
            var claims = await service.GetRoleClaimsAsync(roleId, ct);
            return claims is null ? Results.NotFound() : Results.Ok(claims);
        });

        group.MapPost("/roles/{roleId}/claims", async (string roleId, CreateRoleClaimRequest request,
            IIdentityAdminService service, CancellationToken ct) =>
        {
            var claim = await service.AddRoleClaimAsync(roleId, request, ct);
            return claim is null
                ? Results.NotFound()
                : Results.Created($"/api/admin/identity/roles/{roleId}/claims/{claim.Id}", claim);
        });

        group.MapDelete("/roles/{roleId}/claims/{claimId:int}", async (string roleId, int claimId,
            IIdentityAdminService service, CancellationToken ct) =>
        {
            var ok = await service.RemoveRoleClaimAsync(roleId, claimId, ct);
            return ok ? Results.NoContent() : Results.NotFound();
        });

        return app;
    }
}
