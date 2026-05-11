using OnOffboardingApi.Core.Domain.Entities;

namespace OnOffboardingApi.Core.Interfaces.Services;

// service for case resource stuff
// a case resource is when a resource (like Office 365) is assigned to a case (like an onboarding)
public interface ICaseResourceService
{
    Task<CaseResource?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<CaseResource>> GetByCaseIdAsync(int caseId, CancellationToken cancellationToken = default);
    Task<List<CaseResource>> GetPendingUnassignedAsync(CancellationToken cancellationToken = default);
    Task<CaseResource> CreateCaseResourceAsync(CaseResource caseResource, CancellationToken cancellationToken = default);

    /// <param name="actingUserId">SQL user id of the caller; used to fill AssignedTo/CompletedBy when omitted.</param>
    Task UpdateCaseResourceAsync(CaseResource caseResource, int? actingUserId, CancellationToken cancellationToken = default);

    Task DeleteCaseResourceAsync(int id, CancellationToken cancellationToken = default);
}
