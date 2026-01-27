using InterviewAtlas.Domain.Enums;

namespace InterviewAtlas.Application.ClientUnits;

public sealed record ClientUnitListItemDto(
    Guid Id,
    Guid ClientId,
    string Name,
    UnitType? UnitType,
    string? Description);

public sealed record CreateClientUnitRequest(
    string Name,
    UnitType? UnitType,
    string? Description);

public sealed record UpdateClientUnitRequest(
    string Name,
    UnitType? UnitType,
    string? Description);
