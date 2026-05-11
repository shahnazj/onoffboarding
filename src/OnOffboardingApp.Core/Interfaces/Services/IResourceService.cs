using OnOffboardingApi.Core.Domain.Entities;

namespace OnOffboardingApi.Core.Interfaces.Services;

// service for resource business logic. follows the same pattern as ICaseService and IUserService
public interface IResourceService
{
    Task<Resource?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<Resource>> GetAllResourcesAsync(CancellationToken cancellationToken = default);
    Task<Resource> CreateResourceAsync(Resource resource, CancellationToken cancellationToken = default);
    Task UpdateResourceAsync(Resource resource, CancellationToken cancellationToken = default);
    Task DeleteResourceAsync(int id, CancellationToken cancellationToken = default);
}
