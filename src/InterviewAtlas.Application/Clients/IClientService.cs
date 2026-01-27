namespace InterviewAtlas.Application.Clients;

public interface IClientService
{
    Task<IReadOnlyList<ClientListItemDto>> GetAllAsync(CancellationToken ct = default);
    Task<ClientDetailDto?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Guid> CreateAsync(CreateClientRequest request, string? userId, CancellationToken ct = default);
    Task<bool> UpdateAsync(Guid id, UpdateClientRequest request, string? userId, CancellationToken ct = default);
}
