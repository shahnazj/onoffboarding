using Microsoft.EntityFrameworkCore;
using OnOffboardingApi.Core.Domain.Entities;
using OnOffboardingApi.Core.Interfaces.Repositories;
using OnOffboardingApi.Infrastructure.Data;

namespace OnOffboardingApi.Infrastructure.Repositories;

public sealed class UserResourceRepository : IUserResourceRepository
{
    private readonly ApplicationDbContext _context;

    public UserResourceRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<int>> GetActiveResourceIdsByUserIdAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await _context.UserResources
            .AsNoTracking()
            .Where(ur => ur.UserId == userId && ur.IsActive)
            .Select(ur => ur.ResourceId)
            .Distinct()
            .ToListAsync(cancellationToken);
    }

    public async Task<UserResource?> GetActiveGrantAsync(int userId, int resourceId, CancellationToken cancellationToken = default)
    {
        return await _context.UserResources
            .FirstOrDefaultAsync(
                ur => ur.UserId == userId && ur.ResourceId == resourceId && ur.IsActive,
                cancellationToken);
    }

    public async Task<UserResource> AddAsync(UserResource userResource, CancellationToken cancellationToken = default)
    {
        _context.UserResources.Add(userResource);
        await _context.SaveChangesAsync(cancellationToken);
        return userResource;
    }

    public async Task UpdateAsync(UserResource userResource, CancellationToken cancellationToken = default)
    {
        _context.UserResources.Update(userResource);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
