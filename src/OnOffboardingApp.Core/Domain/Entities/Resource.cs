namespace OnOffboardingApi.Core.Domain.Entities;

public class Resource
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Category { get; set; }
    public bool RequiresAdminSetup { get; set; } = true;
    public string? SetupInstructions { get; set; }
    public bool IsActive { get; set; } = true;
    public int DisplayOrder { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public virtual ICollection<CaseResource> CaseResources { get; set; } = new List<CaseResource>();
    public virtual ICollection<UserResource> UserResources { get; set; } = new List<UserResource>();
}