using InterviewAtlas.Application.Common;

namespace InterviewAtlas.Application.InterviewLogs;

public interface IInterviewLogService
{
    Task<Guid> CreateAsync(CreateInterviewLogRequest request, string userId, CancellationToken ct = default);
    Task<InterviewLogDetailDto?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<bool> UpdateAsync(Guid id, UpdateInterviewLogRequest request, string userId, bool isAdmin,
        CancellationToken ct = default);

    Task<bool> DeleteAsync(Guid id, string userId, bool isAdmin, CancellationToken ct = default);

    Task<PagedResult<InterviewLogSearchItemDto>> SearchAsync(InterviewLogSearchRequest request,
        CancellationToken ct = default);
}