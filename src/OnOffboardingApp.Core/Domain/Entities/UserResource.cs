namespace OnOffboardingApi.Core.Domain.Entities;

public class UserResource
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ResourceId { get; set; }
    public int? GrantedByCaseId { get; set; }
    public int? GrantedByAdminId { get; set; }
    public int? RevokedByCaseId { get; set; }
    public int? RevokedByAdminId { get; set; }
    public DateTime GrantedAt { get; set; }
    public DateTime? RevokedAt { get; set; }
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }
    public virtual User User { get; set; } = null!;
    public virtual Resource Resource { get; set; } = null!;
    public virtual Case? GrantedByCase { get; set; }
    public virtual User? GrantedByAdmin { get; set; }
    public virtual Case? RevokedByCase { get; set; }
    public virtual User? RevokedByAdmin { get; set; }
}