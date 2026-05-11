using OnOffboardingApi.Core.Domain.Entities;
using OnOffboardingApi.Core.Exceptions;
using OnOffboardingApi.Core.Interfaces.Repositories;
using OnOffboardingApi.Core.Interfaces.Services;
using OnOffboardingApi.Core.Validators;

namespace OnOffboardingApi.Core.Services;

// does the business logic for resources. same pattern as CaseService and UserService
public class ResourceService : IResourceService
{
    private readonly IResourceRepository _resourceRepository;

    public ResourceService(IResourceRepository resourceRepository)
    {
        _resourceRepository = resourceRepository;
    }

    public async Task<Resource?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _resourceRepository.GetByIdAsync(id, cancellationToken);
    }

    public async Task<List<Resource>> GetAllResourcesAsync(CancellationToken cancellationToken = default)
    {
        return await _resourceRepository.GetAllAsync(cancellationToken);
    }

    public async Task<Resource> CreateResourceAsync(Resource resource, CancellationToken cancellationToken = default)
    {
        // validate first
        ResourceValidator.Validate(resource);

        resource.CreatedAt = DateTime.UtcNow;

        return await _resourceRepository.AddAsync(resource, cancellationToken);
    }

    public async Task UpdateResourceAsync(Resource resource, CancellationToken cancellationToken = default)
    {
        ResourceValidator.Validate(resource);

        var existing = await _resourceRepository.GetByIdAsync(resource.Id, cancellationToken);
        if (existing == null)
            throw new NotFoundException("Resource not found with id " + resource.Id);

        resource.UpdatedAt = DateTime.UtcNow;
        await _resourceRepository.UpdateAsync(resource, cancellationToken);
    }

    public async Task DeleteResourceAsync(int id, CancellationToken cancellationToken = default)
    {
        var existing = await _resourceRepository.GetByIdAsync(id, cancellationToken);
        if (existing == null)
            throw new NotFoundException("Resource not found with id " + id);

        await _resourceRepository.DeleteAsync(id, cancellationToken);
    }
}
