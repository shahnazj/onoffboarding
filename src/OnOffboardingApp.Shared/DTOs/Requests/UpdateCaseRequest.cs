using OnOffboardingApi.Shared.Enums;

namespace OnOffboardingApi.Shared.DTOs.Requests;

public class UpdateCaseRequest
{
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
    public string? AdminNotes { get; set; }
    public int? AssignedCaseAdminId { get; set; }
    public int? LastModifiedByAdminId { get; set; }
}
