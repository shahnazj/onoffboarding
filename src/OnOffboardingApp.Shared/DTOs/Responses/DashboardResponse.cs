namespace OnOffboardingApi.Shared.DTOs.Responses;

public class DashboardResponse
{
    public int TotalCases { get; set; }
    public int PendingCases { get; set; }
    public int InProgressCases { get; set; }
    public int CompletedCases { get; set; }

    /// <summary>Omitted for manager portal (scoped dashboard).</summary>
    public int? TotalUsers { get; set; }

    /// <summary>Omitted for manager portal (scoped dashboard).</summary>
    public int? ActiveUsers { get; set; }

    public int TotalResources { get; set; }
}
