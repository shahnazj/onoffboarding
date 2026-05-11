using OnOffboardingApi.Core.Domain.Entities;

namespace OnOffboardingApi.Core.Interfaces.Repositories;

// repository for case resources (the link between a case and its resources)
public interface ICaseResourceRepository
{
    Task<CaseResource?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<CaseResource>> GetByCaseIdAsync(int caseId, CancellationToken cancellationToken = default);

    /// <summary>Checklist rows waiting to be claimed (pending and unassigned).</summary>
    Task<List<CaseResource>> GetPendingUnassignedAsync(CancellationToken cancellationToken = default);

    Task<CaseResource> AddAsync(CaseResource caseResource, CancellationToken cancellationToken = default);
    Task UpdateAsync(CaseResource caseResource, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
