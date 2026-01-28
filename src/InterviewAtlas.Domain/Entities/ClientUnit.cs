using InterviewAtlas.Domain.Common;

namespace InterviewAtlas.Domain.Entities;

public sealed class ClientUnit : AuditableEntity
{
    public Guid Id { get; set; }

    public Guid ClientId { get; set; }
    public Client Client { get; set; } = null!;


    public string? TeamName { get; set; }
    public string? PositionName { get; set; }

    public ICollection<InterviewLog> InterviewLogs { get; set; } = new List<InterviewLog>();
}