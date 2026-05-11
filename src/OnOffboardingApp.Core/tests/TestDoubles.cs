using OnOffboardingApi.Core.Domain.Entities;
using OnOffboardingApi.Core.Interfaces.Repositories;
using OnOffboardingApi.Shared.Enums;

namespace OnOffboardingApp.Core.Tests;

internal sealed class FakeUserRepository : IUserRepository
{
    private readonly List<User> _users;
    public int UpdateCallCount { get; private set; }

    public FakeUserRepository(IEnumerable<User>? users = null)
    {
        _users = users?.ToList() ?? new List<User>();
    }

    public Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => Task.FromResult(_users.FirstOrDefault(u => u.Id == id));

    public Task<List<User>> GetAllAsync(CancellationToken cancellationToken = default)
        => Task.FromResult(_users.ToList());

    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        => Task.FromResult(_users.FirstOrDefault(u => string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase)));

    public Task<User?> GetByEntraObjectIdAsync(string entraObjectId, CancellationToken cancellationToken = default)
        => Task.FromResult(_users.FirstOrDefault(u => string.Equals(u.EntraIdObjectId, entraObjectId, StringComparison.OrdinalIgnoreCase)));

    public Task<User> AddAsync(User user, CancellationToken cancellationToken = default)
    {
        _users.Add(user);
        return Task.FromResult(user);
    }

    public Task UpdateAsync(User user, CancellationToken cancellationToken = default)
    {
        UpdateCallCount++;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        _users.RemoveAll(u => u.Id == id);
        return Task.CompletedTask;
    }
}

internal sealed class FakeCaseRepository : ICaseRepository
{
    private readonly List<Case> _cases;
    public int UpdateCallCount { get; private set; }
    public Case? LastAddedCase { get; private set; }

    public FakeCaseRepository(IEnumerable<Case>? cases = null)
    {
        _cases = cases?.ToList() ?? new List<Case>();
    }

    public Task<Case?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => Task.FromResult(_cases.FirstOrDefault(c => c.Id == id));

    public Task<List<Case>> GetAllAsync(CancellationToken cancellationToken = default)
        => Task.FromResult(_cases.ToList());

    public Task<List<Case>> GetAllAssignedToCaseAdminAsync(int caseAdminUserId, CancellationToken cancellationToken = default)
        => Task.FromResult(_cases.Where(c => c.AssignedCaseAdminId == caseAdminUserId).ToList());

    public Task<List<Case>> GetCasesForEmployeeAsync(int employeeUserId, string? employeeEmail, CancellationToken cancellationToken = default)
        => Task.FromResult(_cases.Where(c => c.EmployeeId == employeeUserId || string.Equals(c.EmployeeEmail, employeeEmail, StringComparison.OrdinalIgnoreCase)).ToList());

    public Task<List<Case>> GetCasesCreatedByManagerAsync(int managerUserId, CancellationToken cancellationToken = default)
        => Task.FromResult(_cases.Where(c => c.CreatedByManagerId == managerUserId).ToList());

    public Task<List<Case>> GetByStatusAsync(CaseStatus status, CancellationToken cancellationToken = default)
        => Task.FromResult(_cases.Where(c => c.Status == status).ToList());

    public Task<Case> AddAsync(Case caseEntity, CancellationToken cancellationToken = default)
    {
        if (caseEntity.Id == 0)
            caseEntity.Id = _cases.Count == 0 ? 1 : _cases.Max(c => c.Id) + 1;
        _cases.Add(caseEntity);
        LastAddedCase = caseEntity;
        return Task.FromResult(caseEntity);
    }

    public Task UpdateAsync(Case caseEntity, CancellationToken cancellationToken = default)
    {
        UpdateCallCount++;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        _cases.RemoveAll(c => c.Id == id);
        return Task.CompletedTask;
    }
}

internal sealed class FakeResourceRepository : IResourceRepository
{
    private readonly List<Resource> _resources;

    public FakeResourceRepository(IEnumerable<Resource>? resources = null)
    {
        _resources = resources?.ToList() ?? new List<Resource>();
    }

    public Task<Resource?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => Task.FromResult(_resources.FirstOrDefault(r => r.Id == id));

    public Task<List<Resource>> GetAllAsync(CancellationToken cancellationToken = default)
        => Task.FromResult(_resources.ToList());

    public Task<Resource> AddAsync(Resource resource, CancellationToken cancellationToken = default)
    {
        _resources.Add(resource);
        return Task.FromResult(resource);
    }

    public Task UpdateAsync(Resource resource, CancellationToken cancellationToken = default) => Task.CompletedTask;

    public Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        _resources.RemoveAll(r => r.Id == id);
        return Task.CompletedTask;
    }
}

internal sealed class FakeCaseResourceRepository : ICaseResourceRepository
{
    private readonly List<CaseResource> _rows;
    public int UpdateCallCount { get; private set; }
    public int AddCallCount { get; private set; }

    public FakeCaseResourceRepository(IEnumerable<CaseResource>? rows = null)
    {
        _rows = rows?.ToList() ?? new List<CaseResource>();
    }

    public Task<CaseResource?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => Task.FromResult(_rows.FirstOrDefault(r => r.Id == id));

    public Task<List<CaseResource>> GetByCaseIdAsync(int caseId, CancellationToken cancellationToken = default)
        => Task.FromResult(_rows.Where(r => r.CaseId == caseId).ToList());

    public Task<List<CaseResource>> GetPendingUnassignedAsync(CancellationToken cancellationToken = default)
        => Task.FromResult(_rows.Where(r => r.Status == CaseResourceStatus.Pending && !r.AssignedToAdminId.HasValue).ToList());

    public Task<CaseResource> AddAsync(CaseResource caseResource, CancellationToken cancellationToken = default)
    {
        AddCallCount++;
        if (caseResource.Id == 0)
            caseResource.Id = _rows.Count == 0 ? 1 : _rows.Max(r => r.Id) + 1;
        _rows.Add(caseResource);
        return Task.FromResult(caseResource);
    }

    public Task UpdateAsync(CaseResource caseResource, CancellationToken cancellationToken = default)
    {
        UpdateCallCount++;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        _rows.RemoveAll(r => r.Id == id);
        return Task.CompletedTask;
    }
}

internal sealed class FakeUserResourceRepository : IUserResourceRepository
{
    private readonly List<UserResource> _rows;
    public int UpdateCallCount { get; private set; }
    public int AddCallCount { get; private set; }
    public UserResource? LastAdded { get; private set; }

    public FakeUserResourceRepository(IEnumerable<UserResource>? rows = null)
    {
        _rows = rows?.ToList() ?? new List<UserResource>();
    }

    public Task<List<int>> GetActiveResourceIdsByUserIdAsync(int userId, CancellationToken cancellationToken = default)
        => Task.FromResult(_rows.Where(r => r.UserId == userId && r.IsActive).Select(r => r.ResourceId).Distinct().ToList());

    public Task<UserResource?> GetActiveGrantAsync(int userId, int resourceId, CancellationToken cancellationToken = default)
        => Task.FromResult(_rows.FirstOrDefault(r => r.UserId == userId && r.ResourceId == resourceId && r.IsActive));

    public Task<UserResource> AddAsync(UserResource userResource, CancellationToken cancellationToken = default)
    {
        AddCallCount++;
        LastAdded = userResource;
        _rows.Add(userResource);
        return Task.FromResult(userResource);
    }

    public Task UpdateAsync(UserResource userResource, CancellationToken cancellationToken = default)
    {
        UpdateCallCount++;
        return Task.CompletedTask;
    }
}
