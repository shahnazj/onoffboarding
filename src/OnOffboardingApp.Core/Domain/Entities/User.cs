using System.Collections;
using System.ComponentModel.DataAnnotations;

namespace OnOffboardingApi.Core.Domain.Entities;

public class User
{

    public int Id { get; set; }
    public string EntraIdObjectId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    /// <summary>Optional — maintained by admins (User edit), not overwritten from Entra.</summary>
    public string? JobTitle { get; set; }

    /// <summary>Optional — maintained by admins (User edit), not overwritten from Entra.</summary>
    public string? MobilePhone { get; set; }

    /// <summary>Optional national ID or similar — maintained by admins only.</summary>
    public string? PersonalIdNumber { get; set; }

    public string Role { get; set; } = string.Empty;
    public string? Department { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<Case> CasesAsEmployee { get; set; } = new List<Case>();

    public virtual ICollection<Case> CasesAsManager { get; set; } = new List<Case>();

    public virtual ICollection<CaseResource> ResourcesAssignedToMe { get; set; } = new List<CaseResource>();
    public virtual ICollection<CaseResource> ResourcesCompletedByMe { get; set; } = new List<CaseResource>();
    public virtual ICollection<UserResource> AccessGrantedByMe { get; set; } = new List<UserResource>();
    public virtual ICollection<UserResource> AccessRevokedByMe { get; set; } = new List<UserResource>();

    public virtual ICollection<UserResource> UserResources { get; set; } = new List<UserResource>();
    public virtual ICollection<AuditTrail> AuditTrails { get; set; } = new List<AuditTrail>();
}