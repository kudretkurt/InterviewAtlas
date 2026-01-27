using InterviewAtlas.Application.Clients;
using InterviewAtlas.Domain.Entities;
using InterviewAtlas.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace InterviewAtlas.Infrastructure.Services;

internal sealed class ClientService : IClientService
{
    private readonly AppDbContext _db;

    public ClientService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<ClientListItemDto>> GetAllAsync(CancellationToken ct = default)
    {
        return await _db.Clients
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new ClientListItemDto(c.Id, c.Name, c.Industry, c.Description))
            .ToListAsync(ct);
    }

    public async Task<ClientDetailDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _db.Clients
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new ClientDetailDto(c.Id, c.Name, c.Industry, c.Description))
            .SingleOrDefaultAsync(ct);
    }

    public async Task<Guid> CreateAsync(CreateClientRequest request, string? userId, CancellationToken ct = default)
    {
        var entity = new Client
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Industry = request.Industry,
            Description = request.Description,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId
        };

        _db.Clients.Add(entity);
        await _db.SaveChangesAsync(ct);
        return entity.Id;
    }

    public async Task<bool> UpdateAsync(Guid id, UpdateClientRequest request, string? userId,
        CancellationToken ct = default)
    {
        var entity = await _db.Clients.SingleOrDefaultAsync(c => c.Id == id, ct);
        if (entity is null) return false;

        entity.Name = request.Name.Trim();
        entity.Industry = request.Industry;
        entity.Description = request.Description;
        entity.UpdatedAt = DateTime.UtcNow;
        entity.UpdatedBy = userId;

        await _db.SaveChangesAsync(ct);
        return true;
    }
}