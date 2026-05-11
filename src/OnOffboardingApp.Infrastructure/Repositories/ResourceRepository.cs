using Microsoft.EntityFrameworkCore;
using OnOffboardingApi.Core.Domain.Entities;
using OnOffboardingApi.Core.Interfaces.Repositories;
using OnOffboardingApi.Infrastructure.Data;

namespace OnOffboardingApi.Infrastructure.Repositories;

// the real implementation of IResourceRepository. note: db has DbSet named Resource (singular)
public class ResourceRepository : IResourceRepository
{
    private readonly ApplicationDbContext _context;

    public ResourceRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Resource?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Resource
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }

    public async Task<List<Resource>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Resource
            .ToListAsync(cancellationToken);
    }

    public async Task<Resource> AddAsync(Resource resource, CancellationToken cancellationToken = default)
    {
        _context.Resource.Add(resource);
        await _context.SaveChangesAsync(cancellationToken);
        return resource;
    }

    public async Task UpdateAsync(Resource resource, CancellationToken cancellationToken = default)
    {
        _context.Resource.Update(resource);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var resource = await _context.Resource
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

        if (resource != null)
        {
            _context.Resource.Remove(resource);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
