using Microsoft.EntityFrameworkCore;
using OnOffboardingApi.Core.Domain.Entities;
using OnOffboardingApi.Core.Interfaces.Repositories;
using OnOffboardingApi.Infrastructure.Data;
using OnOffboardingApi.Shared.Enums;

namespace OnOffboardingApi.Infrastructure.Repositories;

// the real implementation of ICaseResourceRepository
public class CaseResourceRepository : ICaseResourceRepository
{
    private readonly ApplicationDbContext _context;

    public CaseResourceRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<CaseResource?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.CaseResources
            .Include(cr => cr.Resource)
            .Include(cr => cr.Case)
            .FirstOrDefaultAsync(cr => cr.Id == id, cancellationToken);
    }

    public async Task<List<CaseResource>> GetByCaseIdAsync(int caseId, CancellationToken cancellationToken = default)
    {
        return await _context.CaseResources
            .Include(cr => cr.Resource)
            .Where(cr => cr.CaseId == caseId)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<CaseResource>> GetPendingUnassignedAsync(CancellationToken cancellationToken = default)
    {
        return await _context.CaseResources
            .Include(cr => cr.Resource)
            .Include(cr => cr.Case)
            .Where(cr => cr.Status == CaseResourceStatus.Pending && cr.AssignedToAdminId == null)
            .OrderBy(cr => cr.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<CaseResource> AddAsync(CaseResource caseResource, CancellationToken cancellationToken = default)
    {
        _context.CaseResources.Add(caseResource);
        await _context.SaveChangesAsync(cancellationToken);
        return caseResource;
    }

    public async Task UpdateAsync(CaseResource caseResource, CancellationToken cancellationToken = default)
    {
        if (_context.Entry(caseResource).State == EntityState.Detached)
            _context.CaseResources.Update(caseResource);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var caseResource = await _context.CaseResources
            .FirstOrDefaultAsync(cr => cr.Id == id, cancellationToken);

        if (caseResource != null)
        {
            _context.CaseResources.Remove(caseResource);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
