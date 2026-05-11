namespace OnOffboardingApi.Shared.DTOs.Requests;

/// <summary>
/// App-owned fields. Email and Entra roles sync from the directory on sign-in.
/// First/last name and other profile fields here are maintained by admins (not overwritten from Entra after save).
/// </summary>
public class AdminUpdateUserRequest
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Department { get; set; }
    public bool IsActive { get; set; } = true;
    public string? JobTitle { get; set; }
    public string? MobilePhone { get; set; }
    public string? PersonalIdNumber { get; set; }
}
