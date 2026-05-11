using Microsoft.EntityFrameworkCore;
using OnOffboardingApi.Core.Domain.Entities;
using OnOffboardingApi.Shared.Enums;
using OnOffboardingApi.Core.Interfaces.Repositories;
using OnOffboardingApi.Infrastructure.Data;

namespace OnOffboardingApi.Infrastructure.Repositories;

// the real implementation of ICaseRepository. uses the db context
public class CaseRepository : ICaseRepository
{
    private readonly ApplicationDbContext _context;

    public CaseRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Case?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Cases
            .Include(c => c.AssignedCaseAdmin)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<List<Case>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Cases
            .Include(c => c.AssignedCaseAdmin)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Case>> GetAllAssignedToCaseAdminAsync(int caseAdminUserId, CancellationToken cancellationToken = default)
    {
        return await _context.Cases
            .Include(c => c.AssignedCaseAdmin)
            .Where(c => c.AssignedCaseAdminId == caseAdminUserId)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Case>> GetCasesForEmployeeAsync(int employeeUserId, string? employeeEmail, CancellationToken cancellationToken = default)
    {
        var norm = string.IsNullOrWhiteSpace(employeeEmail) ? null : employeeEmail.Trim().ToLowerInvariant();

        return await _context.Cases
            .Include(c => c.AssignedCaseAdmin)
            .Where(c =>
                (c.EmployeeId.HasValue && c.EmployeeId.Value == employeeUserId)
                || (norm != null && c.EmployeeEmail != null && c.EmployeeEmail.Trim().ToLower() == norm))
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Case>> GetCasesCreatedByManagerAsync(int managerUserId, CancellationToken cancellationToken = default)
    {
        return await _context.Cases
            .Include(c => c.AssignedCaseAdmin)
            .Where(c => c.CreatedByManagerId == managerUserId)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Case>> GetByStatusAsync(CaseStatus status, CancellationToken cancellationToken = default)
    {
        return await _context.Cases
            .Where(c => c.Status == status)
            .ToListAsync(cancellationToken);
    }

    public async Task<Case> AddAsync(Case caseEntity, CancellationToken cancellationToken = default)
    {
        _context.Cases.Add(caseEntity);
        await _context.SaveChangesAsync(cancellationToken);
        return caseEntity;
    }

    public async Task UpdateAsync(Case caseEntity, CancellationToken cancellationToken = default)
    {
        if (_context.Entry(caseEntity).State == EntityState.Detached)
            _context.Cases.Update(caseEntity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var caseEntity = await _context.Cases
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        if (caseEntity != null)
        {
            _context.Cases.Remove(caseEntity);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
