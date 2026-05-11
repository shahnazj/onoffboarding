using OnOffboardingApi.Core.Domain.Entities;
using OnOffboardingApi.Shared.Enums;

namespace OnOffboardingApi.Core.Interfaces.Repositories;

// repository for cases. the infrastructure layer will implement this
public interface ICaseRepository
{
    Task<Case?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<Case>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Cases where this user is the assigned case admin.</summary>
    Task<List<Case>> GetAllAssignedToCaseAdminAsync(int caseAdminUserId, CancellationToken cancellationToken = default);

    /// <summary>Cases where this user is the employee subject (<see cref="Case.EmployeeId"/> or email match).</summary>
    Task<List<Case>> GetCasesForEmployeeAsync(int employeeUserId, string? employeeEmail, CancellationToken cancellationToken = default);

    /// <summary>Cases created by this manager (<see cref="Case.CreatedByManagerId"/>).</summary>
    Task<List<Case>> GetCasesCreatedByManagerAsync(int managerUserId, CancellationToken cancellationToken = default);
    Task<List<Case>> GetByStatusAsync(CaseStatus status, CancellationToken cancellationToken = default);
    Task<Case> AddAsync(Case caseEntity, CancellationToken cancellationToken = default);
    Task UpdateAsync(Case caseEntity, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
