using OnOffboardingApi.Shared.Enums;

namespace OnOffboardingApi.Shared.DTOs.Responses;

public class CaseResourceResponse
{
    public int Id { get; set; }
    public int CaseId { get; set; }
    public int ResourceId { get; set; }
    public string ResourceName { get; set; } = string.Empty;
    public int? AssignedToAdminId { get; set; }
    public int? CompletedByAdminId { get; set; }
    public CaseResourceStatus Status { get; set; }
    public string? Notes { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
