using InterviewAtlas.Domain.Common;
using InterviewAtlas.Domain.Enums;

namespace InterviewAtlas.Domain.Entities;

public sealed class InterviewLog : AuditableEntity
{
    public Guid Id { get; set; }

    public Guid ClientId { get; set; }
    public Client Client { get; set; } = null!;

    public Guid ClientUnitId { get; set; }
    public ClientUnit ClientUnit { get; set; } = null!;

    public string CreatedByUserId { get; set; } = string.Empty;

    public DateOnly InterviewDate { get; set; }

    public CandidateLevel CandidateLevel { get; set; }
    public InterviewOutcome Outcome { get; set; }

    public string? ReactionNotes { get; set; }
    public string? OverallNotes { get; set; }

    public bool IsInterviewerAnonymous { get; set; } = true;

    public ICollection<InterviewQuestion> Questions { get; set; } = new List<InterviewQuestion>();
}