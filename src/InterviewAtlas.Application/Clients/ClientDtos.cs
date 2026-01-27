namespace InterviewAtlas.Application.Clients;

public sealed record ClientListItemDto(
    Guid Id,
    string Name,
    string? Industry,
    string? Description);

public sealed record ClientDetailDto(
    Guid Id,
    string Name,
    string? Industry,
    string? Description);

public sealed record CreateClientRequest(
    string Name,
    string? Industry,
    string? Description);

public sealed record UpdateClientRequest(
    string Name,
    string? Industry,
    string? Description);
