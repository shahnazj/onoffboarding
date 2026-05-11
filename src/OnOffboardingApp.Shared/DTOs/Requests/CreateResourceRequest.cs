namespace OnOffboardingApi.Shared.DTOs.Requests;

public class CreateResourceRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Category { get; set; }
    public bool RequiresAdminSetup { get; set; } = true;
    public string? SetupInstructions { get; set; }
    public bool IsActive { get; set; } = true;
    public int DisplayOrder { get; set; }
}
