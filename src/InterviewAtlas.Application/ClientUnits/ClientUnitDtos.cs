namespace InterviewAtlas.Application.ClientUnits;

public sealed record ClientUnitListItemDto(
    Guid Id,
    Guid ClientId,
    string? TeamName,
    string? PositionName);

public sealed record CreateClientUnitRequest(
    string? TeamName,
    string? PositionName);

public sealed record UpdateClientUnitRequest(
    string? TeamName,
    string? PositionName);