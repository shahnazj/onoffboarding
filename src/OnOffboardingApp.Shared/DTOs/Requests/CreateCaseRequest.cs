using OnOffboardingApi.Shared.Enums;

namespace OnOffboardingApi.Shared.DTOs.Requests;

public class CreateCaseRequest
{
    public int? EmployeeId { get; set; }

    /// <summary>Admin who will process the case. Required for managers; optional for admins (defaults to self).</summary>
    public int? AssignedCaseAdminId { get; set; }

    /// <summary>Ignored by the API; the authenticated user must be the creating manager.</summary>
    public int CreatedByManagerId { get; set; }

    public CaseType CaseType { get; set; }

    /// <summary>Catalog resource IDs to provision (onboarding) or revoke (offboarding). Offboarding: omit or empty to use all active user grants.</summary>
    public List<int> ResourceIds { get; set; } = new();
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
}
