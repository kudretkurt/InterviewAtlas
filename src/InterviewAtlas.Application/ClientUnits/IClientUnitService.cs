namespace InterviewAtlas.Application.ClientUnits;

public interface IClientUnitService
{
    Task<IReadOnlyList<ClientUnitListItemDto>> GetByClientIdAsync(Guid clientId, CancellationToken ct = default);
    Task<ClientUnitListItemDto?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<Guid> CreateAsync(Guid clientId, CreateClientUnitRequest request, string? userId,
        CancellationToken ct = default);

    Task<bool> UpdateAsync(Guid id, UpdateClientUnitRequest request, string? userId, CancellationToken ct = default);
}