using InterviewAtlas.Application.Common;
using InterviewAtlas.Application.InterviewLogs;
using InterviewAtlas.Domain.Entities;
using InterviewAtlas.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace InterviewAtlas.Infrastructure.Services;

internal sealed class InterviewLogService : IInterviewLogService
{
    private readonly AppDbContext _db;

    public InterviewLogService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Guid> CreateAsync(CreateInterviewLogRequest request, string userId,
        CancellationToken ct = default)
    {
        var log = new InterviewLog
        {
            Id = Guid.NewGuid(),
            ClientId = request.ClientId,
            ClientUnitId = request.ClientUnitId,
            CreatedByUserId = userId,
            InterviewDate = request.InterviewDate,
            CandidateLevel = request.CandidateLevel,
            Outcome = request.Outcome,
            ReactionNotes = request.ReactionNotes,
            OverallNotes = request.OverallNotes,
            IsInterviewerAnonymous = request.IsInterviewerAnonymous,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId
        };

        foreach (var q in request.Questions)
            log.Questions.Add(new InterviewQuestion
            {
                Id = Guid.NewGuid(),
                InterviewLogId = log.Id,
                QuestionText = q.QuestionText,
                Category = q.Category,
                Notes = q.Notes,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId
            });

        _db.InterviewLogs.Add(log);
        await _db.SaveChangesAsync(ct);
        return log.Id;
    }

    public async Task<InterviewLogDetailDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _db.InterviewLogs
            .AsNoTracking()
            .Where(l => l.Id == id)
            .Select(l => new InterviewLogDetailDto(
                l.Id,
                l.ClientId,
                l.ClientUnitId,
                l.CreatedByUserId,
                l.InterviewDate,
                l.CandidateLevel,
                l.Outcome,
                l.ReactionNotes,
                l.OverallNotes,
                l.IsInterviewerAnonymous,
                l.Questions
                    .OrderBy(q => q.Id)
                    .Select(q => new InterviewQuestionDto(q.Id, q.QuestionText, q.Category, q.Notes))
                    .ToList()))
            .SingleOrDefaultAsync(ct);
    }

    public async Task<bool> UpdateAsync(Guid id, UpdateInterviewLogRequest request, string userId,
        CancellationToken ct = default)
    {
        var log = await _db.InterviewLogs
            .Include(l => l.Questions)
            .FirstOrDefaultAsync(l => l.Id == id, ct);

        if (log is null) return false;

        log.ClientId = request.ClientId;
        log.ClientUnitId = request.ClientUnitId;
        log.InterviewDate = request.InterviewDate;
        log.CandidateLevel = request.CandidateLevel;
        log.Outcome = request.Outcome;
        log.ReactionNotes = request.ReactionNotes;
        log.OverallNotes = request.OverallNotes;
        log.IsInterviewerAnonymous = request.IsInterviewerAnonymous;
        log.UpdatedAt = DateTime.UtcNow;
        log.UpdatedBy = userId;

        foreach (var q in request.Questions)
        {
            if (q.Id.HasValue)
            {
                var existing = log.Questions.SingleOrDefault(t => t.Id == q.Id);
                if (existing is null)
                {
                    log.Questions.Add(new InterviewQuestion
                    {
                        Id = Guid.NewGuid(),
                        InterviewLogId = log.Id,
                        QuestionText = q.QuestionText,
                        Category = q.Category,
                        Notes = q.Notes,
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = userId
                    });
                    continue;
                }

                existing.QuestionText = q.QuestionText;
                existing.Category = q.Category;
                existing.Notes = q.Notes;
                existing.UpdatedAt = DateTime.UtcNow;
                existing.UpdatedBy = userId;

                continue;
            }

            // New question
            log.Questions.Add(new InterviewQuestion
            {
                Id = Guid.NewGuid(),
                InterviewLogId = log.Id,
                QuestionText = q.QuestionText,
                Category = q.Category,
                Notes = q.Notes,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId
            });
        }

        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var log = await _db.InterviewLogs.SingleOrDefaultAsync(l => l.Id == id, ct);
        if (log is null) return false;

        _db.InterviewLogs.Remove(log);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<PagedResult<InterviewLogSearchItemDto>> SearchAsync(InterviewLogSearchRequest request,
        CancellationToken ct = default)
    {
        var query = _db.InterviewLogs.AsNoTracking().AsQueryable();

        if (request.ClientId is { } clientId)
            query = query.Where(l => l.ClientId == clientId);

        if (request.ClientUnitId is { } unitId)
            query = query.Where(l => l.ClientUnitId == unitId);

        if (request.CandidateLevel is { } level)
            query = query.Where(l => l.CandidateLevel == level);

        if (request.Outcome is { } outcome)
            query = query.Where(l => l.Outcome == outcome);

        if (request.From is { } from)
            query = query.Where(l => l.InterviewDate >= from);

        if (request.To is { } to)
            query = query.Where(l => l.InterviewDate <= to);

        if (request.Category is { } category) query = query.Where(l => l.Questions.Any(q => q.Category == category));

        if (!string.IsNullOrWhiteSpace(request.Keyword))
        {
            var k = request.Keyword.Trim();
            query = query.Where(l =>
                (l.ReactionNotes != null && EF.Functions.ILike(l.ReactionNotes, $"%{k}%")) ||
                (l.OverallNotes != null && EF.Functions.ILike(l.OverallNotes, $"%{k}%")) ||
                l.Questions.Any(q =>
                    EF.Functions.ILike(q.QuestionText, $"%{k}%") ||
                    (q.Notes != null && EF.Functions.ILike(q.Notes, $"%{k}%"))));
        }

        var total = await query.CountAsync(ct);

        var page = request.Page < 1 ? 1 : request.Page;
        var pageSize = request.PageSize is <= 0 or > 200 ? 20 : request.PageSize;

        var items = await query
            .OrderByDescending(l => l.InterviewDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(l => new InterviewLogSearchItemDto(
                l.Id,
                l.ClientId,
                l.ClientUnitId,
                l.InterviewDate,
                l.CandidateLevel,
                l.Outcome,
                l.OverallNotes))
            .ToListAsync(ct);

        return new PagedResult<InterviewLogSearchItemDto>(items, total, page, pageSize);
    }
}
