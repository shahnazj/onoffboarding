using OnOffboardingApi.Core.Domain.Entities;

namespace OnOffboardingApi.Core.Interfaces.Services;

// service for case business logic. uses the case repository
public interface ICaseService
{
    Task<Case?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<Case>> GetAllCasesAsync(CancellationToken cancellationToken = default);

    /// <summary>Case admins (Admin without Manager) use this for the case list.</summary>
    Task<List<Case>> GetCasesAssignedToCaseAdminAsync(int caseAdminUserId, CancellationToken cancellationToken = default);

    /// <summary>Employees only: cases where they are the subject employee.</summary>
    Task<List<Case>> GetCasesForEmployeeAsync(int employeeUserId, string? employeeEmail, CancellationToken cancellationToken = default);

    /// <summary>Managers (without Admin): cases they created.</summary>
    Task<List<Case>> GetCasesCreatedByManagerAsync(int managerUserId, CancellationToken cancellationToken = default);
    Task<Case> CreateCaseAsync(Case newCase, CancellationToken cancellationToken = default);

    /// <summary>
    /// Manager flow: creates a pending case and one <see cref="CaseResource"/> per selected catalog resource
    /// (onboarding), or per employee active grants / selected IDs (offboarding).
    /// </summary>
    Task<Case> CreateCaseWithResourcesAsync(Case newCase, IReadOnlyList<int> resourceIds, CancellationToken cancellationToken = default);

    Task UpdateCaseAsync(Case caseEntity, CancellationToken cancellationToken = default);
    Task DeleteCaseAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>When an admin opens a case that is still Pending, move it to In progress.</summary>
    Task<Case?> TransitionPendingCaseToInProgressWhenOpenedByAdminAsync(int caseId, int adminUserId, CancellationToken cancellationToken = default);
}
