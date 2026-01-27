using InterviewAtlas.Domain.Common;
using InterviewAtlas.Domain.Enums;

namespace InterviewAtlas.Domain.Entities;

public sealed class InterviewQuestion : AuditableEntity
{
    public Guid Id { get; set; }

    public Guid InterviewLogId { get; set; }
    public InterviewLog InterviewLog { get; set; } = null!;

    public string QuestionText { get; set; } = string.Empty;

    public QuestionCategory Category { get; set; }
    public QuestionDifficulty? Difficulty { get; set; }

    public string? Notes { get; set; }
}
