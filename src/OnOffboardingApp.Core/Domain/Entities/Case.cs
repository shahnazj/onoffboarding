using OnOffboardingApi.Shared.Enums;
namespace OnOffboardingApi.Core.Domain.Entities;

public class Case
{
    public int Id { get; set; }

    public int? EmployeeId { get; set; }
    public int CreatedByManagerId { get; set; }
    /// <summary>Primary admin responsible for processing this case (chosen by manager at create, reassignable by admins).</summary>
    public int? AssignedCaseAdminId { get; set; }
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
    public virtual User? Employee { get; set; }
    public virtual User CreatedByManager { get; set; } = null!;
    public virtual User? AssignedCaseAdmin { get; set; }
    public virtual User? LastModifiedByAdmin { get; set; }
    public virtual ICollection<CaseResource> CaseResources { get; set; } = new List<CaseResource>();
}