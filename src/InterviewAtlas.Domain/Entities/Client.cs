using InterviewAtlas.Domain.Common;

namespace InterviewAtlas.Domain.Entities;

public sealed class Client : AuditableEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Industry { get; set; }
    public string? Description { get; set; }

    public ICollection<ClientUnit> Units { get; set; } = new List<ClientUnit>();
    public ICollection<InterviewLog> InterviewLogs { get; set; } = new List<InterviewLog>();
}
