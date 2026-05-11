using OnOffboardingApi.Shared.Enums;

namespace OnOffboardingApi.Shared.DTOs.Responses;

public class PendingQueueItemResponse
{
    public int CaseResourceId { get; set; }
    public int CaseId { get; set; }
    public CaseType CaseType { get; set; }
    public string EmployeeDisplayName { get; set; } = string.Empty;
    public int ResourceId { get; set; }
    public string ResourceName { get; set; } = string.Empty;
    public DateTime CaseResourceCreatedAt { get; set; }
}
