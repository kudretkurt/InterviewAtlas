using InterviewAtlas.Application.ClientUnits;
using InterviewAtlas.Domain.Entities;
using InterviewAtlas.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace InterviewAtlas.Infrastructure.Services;

internal sealed class ClientUnitService : IClientUnitService
{
    private readonly AppDbContext _db;

    public ClientUnitService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<ClientUnitListItemDto>> GetByClientIdAsync(Guid clientId,
        CancellationToken ct = default)
    {
        return await _db.ClientUnits
            .AsNoTracking()
            .Where(u => u.ClientId == clientId)
            .OrderBy(u => u.TeamName)
            .ThenBy(u => u.PositionName)
            .ThenBy(u => u.Id)
            .Select(u => new ClientUnitListItemDto(u.Id, u.ClientId, u.TeamName, u.PositionName))
            .ToListAsync(ct);
    }

    public async Task<ClientUnitListItemDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _db.ClientUnits
            .AsNoTracking()
            .Where(u => u.Id == id)
            .Select(u => new ClientUnitListItemDto(u.Id, u.ClientId, u.TeamName, u.PositionName))
            .SingleOrDefaultAsync(ct);
    }

    public async Task<Guid> CreateAsync(Guid clientId, CreateClientUnitRequest request, string? userId,
        CancellationToken ct = default)
    {
        var entity = new ClientUnit
        {
            Id = Guid.NewGuid(),
            ClientId = clientId,
            TeamName = request.TeamName,
            PositionName = request.PositionName,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId
        };

        _db.ClientUnits.Add(entity);
        await _db.SaveChangesAsync(ct);
        return entity.Id;
    }

    public async Task<bool> UpdateAsync(Guid id, UpdateClientUnitRequest request, string? userId,
        CancellationToken ct = default)
    {
        var entity = await _db.ClientUnits.SingleOrDefaultAsync(u => u.Id == id, ct);
        if (entity is null) return false;

        entity.TeamName = request.TeamName;
        entity.PositionName = request.PositionName;
        entity.UpdatedAt = DateTime.UtcNow;
        entity.UpdatedBy = userId;

        await _db.SaveChangesAsync(ct);
        return true;
    }
}