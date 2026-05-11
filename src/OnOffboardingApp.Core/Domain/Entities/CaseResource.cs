using OnOffboardingApi.Shared.Enums;

namespace OnOffboardingApi.Core.Domain.Entities;

public class CaseResource
{
    public int Id { get; set; }
    public int CaseId { get; set; }
    public int ResourceId { get; set; }
    public int? AssignedToAdminId { get; set; }
    public int? CompletedByAdminId { get; set; }
    public CaseResourceStatus Status { get; set; }
    public string? Notes { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public virtual Case Case { get; set; } = null!;
    public virtual Resource Resource { get; set; } = null!;
    public virtual User? AssignedToAdmin { get; set; }
    public virtual User? CompletedByAdmin { get; set; }
}