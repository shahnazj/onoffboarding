using OnOffboardingApi.Core.Domain.Entities;

namespace OnOffboardingApi.Core.Interfaces.Repositories;

public interface IUserResourceRepository
{
    /// <summary>Distinct resource IDs the user still has active access to (for offboarding case creation).</summary>
    Task<List<int>> GetActiveResourceIdsByUserIdAsync(int userId, CancellationToken cancellationToken = default);

    Task<UserResource?> GetActiveGrantAsync(int userId, int resourceId, CancellationToken cancellationToken = default);

    Task<UserResource> AddAsync(UserResource userResource, CancellationToken cancellationToken = default);

    Task UpdateAsync(UserResource userResource, CancellationToken cancellationToken = default);
}
