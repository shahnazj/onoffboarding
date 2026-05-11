using OnOffboardingApi.Core.Domain.Entities;

namespace OnOffboardingApi.Core.Interfaces.Repositories;

// repository for resources (like IT resources that get provisioned)
public interface IResourceRepository
{
    Task<Resource?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<Resource>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Resource> AddAsync(Resource resource, CancellationToken cancellationToken = default);
    Task UpdateAsync(Resource resource, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
