using OnOffboardingApi.Shared.Enums;

namespace OnOffboardingApi.Shared.DTOs.Responses;

public class CaseResponse
{
    public int Id { get; set; }
    public int? EmployeeId { get; set; }
    public int CreatedByManagerId { get; set; }
    public int? AssignedCaseAdminId { get; set; }
    /// <summary>Display name when <see cref="AssignedCaseAdminId"/> is set.</summary>
    public string? AssignedCaseAdminName { get; set; }
    public int? LastModifiedByAdminId { get; set; }
    public CaseType CaseType { get; set; }
    public CaseStatus Status { get; set; }
    public string EmployeeFirstName { get; set; } = string.Empty;
    public string EmployeeLastName { get; set; } = string.Empty;
    public string EmployeePersonalIdNumber { get; set; } = string.Empty;
    public string EmployeeEmail { get; set; } = string.Empty;
    public string? EmployeeMobileNumber { get; set; }
    public string Department { get; set; } = string.Empty;
    public Company EmployeeCompany { get; set; }
    public string EmployeeJobTitle { get; set; } = string.Empty;
    public DateTime? EmploymentStartDate { get; set; }
    public DateTime? EmploymentEndDate { get; set; }
    public DateTime StartDate { get; set; }
    public int TotalResourcesCount { get; set; }
    public int CompletedResourcesCount { get; set; }
    public string? AdminNotes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
