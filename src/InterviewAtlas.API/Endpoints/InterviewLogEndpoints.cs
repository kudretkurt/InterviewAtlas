using InterviewAtlas.Application.InterviewLogs;
using Microsoft.AspNetCore.Authorization;

namespace InterviewAtlas.API.Endpoints;

public static class InterviewLogEndpoints
{
    public static IEndpointRouteBuilder MapInterviewLogEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/interview-logs", [Authorize] async (
            CreateInterviewLogRequest request,
            IInterviewLogService service,
            HttpContext http,
            CancellationToken ct) =>
        {
            var userId = http.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrWhiteSpace(userId)) return Results.Unauthorized();

            var id = await service.CreateAsync(request, userId, ct);
            return Results.Created($"/api/interview-logs/{id}", new { id });
        });

        app.MapGet("/api/interview-logs/{id:guid}", [Authorize] async (
            Guid id,
            IInterviewLogService service,
            CancellationToken ct) =>
        {
            var item = await service.GetByIdAsync(id, ct);
            return item is null ? Results.NotFound() : Results.Ok(item);
        });

        app.MapPut("/api/interview-logs/{id:guid}", [Authorize] async (
            Guid id,
            UpdateInterviewLogRequest request,
            IInterviewLogService service,
            HttpContext http,
            CancellationToken ct) =>
        {
            var userId = http.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrWhiteSpace(userId)) return Results.Unauthorized();

            var isAdmin = http.User.IsInRole("Admin");
            var ok = await service.UpdateAsync(id, request, userId, isAdmin, ct);
            return ok ? Results.NoContent() : Results.Forbid();
        });

        app.MapDelete("/api/interview-logs/{id:guid}", [Authorize] async (
            Guid id,
            IInterviewLogService service,
            HttpContext http,
            CancellationToken ct) =>
        {
            var userId = http.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrWhiteSpace(userId)) return Results.Unauthorized();

            var isAdmin = http.User.IsInRole("Admin");
            var ok = await service.DeleteAsync(id, userId, isAdmin, ct);
            return ok ? Results.NoContent() : Results.Forbid();
        });

        app.MapGet("/api/interview-logs/search", [Authorize] async (
            [AsParameters] InterviewLogSearchRequest request,
            IInterviewLogService service,
            CancellationToken ct) =>
        {
            var result = await service.SearchAsync(request, ct);
            return Results.Ok(result);
        });

        return app;
    }
}
