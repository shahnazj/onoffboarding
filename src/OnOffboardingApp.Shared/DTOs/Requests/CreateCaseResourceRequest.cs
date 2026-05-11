namespace OnOffboardingApi.Shared.DTOs.Requests;

public class CreateCaseResourceRequest
{
    public int CaseId { get; set; }
    public int ResourceId { get; set; }
    public int? AssignedToAdminId { get; set; }
    public string? Notes { get; set; }
}
