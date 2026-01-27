using InterviewAtlas.Domain.Common;
using InterviewAtlas.Domain.Enums;

namespace InterviewAtlas.Domain.Entities;

public sealed class ClientUnit : AuditableEntity
{
    public Guid Id { get; set; }

    public Guid ClientId { get; set; }
    public Client Client { get; set; } = null!;

    public string Name { get; set; } = string.Empty;
    public UnitType? UnitType { get; set; }
    public string? Description { get; set; }

    public ICollection<InterviewLog> InterviewLogs { get; set; } = new List<InterviewLog>();
}
