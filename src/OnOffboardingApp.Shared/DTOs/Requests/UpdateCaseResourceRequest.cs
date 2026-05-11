using OnOffboardingApi.Shared.Enums;

namespace OnOffboardingApi.Shared.DTOs.Requests;

public class UpdateCaseResourceRequest
{
    public CaseResourceStatus Status { get; set; }
    public int? AssignedToAdminId { get; set; }
    public int? CompletedByAdminId { get; set; }
    public string? Notes { get; set; }
}
