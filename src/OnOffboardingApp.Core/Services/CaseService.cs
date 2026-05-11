using OnOffboardingApi.Core.Domain.Entities;
using OnOffboardingApi.Core.Exceptions;
using OnOffboardingApi.Core.Interfaces.Repositories;
using OnOffboardingApi.Core.Interfaces.Services;
using OnOffboardingApi.Core.Validators;
using OnOffboardingApi.Shared.Enums;

namespace OnOffboardingApi.Core.Services;

// does the business logic for cases. uses the repository and validator
public class CaseService : ICaseService
{
    private readonly ICaseRepository _caseRepository;
    private readonly ICaseResourceRepository _caseResourceRepository;
    private readonly IResourceRepository _resourceRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUserResourceRepository _userResourceRepository;

    public CaseService(
        ICaseRepository caseRepository,
        ICaseResourceRepository caseResourceRepository,
        IResourceRepository resourceRepository,
        IUserRepository userRepository,
        IUserResourceRepository userResourceRepository)
    {
        _caseRepository = caseRepository;
        _caseResourceRepository = caseResourceRepository;
        _resourceRepository = resourceRepository;
        _userRepository = userRepository;
        _userResourceRepository = userResourceRepository;
    }

    public async Task<Case?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _caseRepository.GetByIdAsync(id, cancellationToken);
    }

    public async Task<List<Case>> GetAllCasesAsync(CancellationToken cancellationToken = default)
    {
        return await _caseRepository.GetAllAsync(cancellationToken);
    }

    public async Task<List<Case>> GetCasesAssignedToCaseAdminAsync(int caseAdminUserId, CancellationToken cancellationToken = default)
    {
        return await _caseRepository.GetAllAssignedToCaseAdminAsync(caseAdminUserId, cancellationToken);
    }

    public async Task<List<Case>> GetCasesForEmployeeAsync(int employeeUserId, string? employeeEmail, CancellationToken cancellationToken = default)
    {
        return await _caseRepository.GetCasesForEmployeeAsync(employeeUserId, employeeEmail, cancellationToken);
    }

    public async Task<List<Case>> GetCasesCreatedByManagerAsync(int managerUserId, CancellationToken cancellationToken = default)
    {
        return await _caseRepository.GetCasesCreatedByManagerAsync(managerUserId, cancellationToken);
    }

    public async Task<Case> CreateCaseAsync(Case newCase, CancellationToken cancellationToken = default)
    {
        CaseValidator.Validate(newCase);

        newCase.CreatedAt = DateTime.UtcNow;
        newCase.TotalResourcesCount = 0;
        newCase.CompletedResourcesCount = 0;

        return await _caseRepository.AddAsync(newCase, cancellationToken);
    }

    public async Task<Case> CreateCaseWithResourcesAsync(
        Case newCase,
        IReadOnlyList<int> resourceIds,
        CancellationToken cancellationToken = default)
    {
        var distinctIds = resourceIds.Where(id => id > 0).Distinct().ToList();

        if (newCase.CaseType == CaseType.Offboarding)
        {
            if (!newCase.EmployeeId.HasValue || newCase.EmployeeId.Value <= 0)
                throw new ValidationException("Offboarding requires an employee.");

            if (!newCase.EmploymentEndDate.HasValue)
                throw new ValidationException("Employment end date is required for offboarding.");

            var manager = await _userRepository.GetByIdAsync(newCase.CreatedByManagerId, cancellationToken);
            if (manager == null)
                throw new NotFoundException("Creating manager not found with id " + newCase.CreatedByManagerId);

            var employee = await _userRepository.GetByIdAsync(newCase.EmployeeId.Value, cancellationToken);
            if (employee == null)
                throw new NotFoundException("Employee user not found with id " + newCase.EmployeeId.Value);

            if (!employee.IsActive)
                throw new ValidationException("Selected employee is not active.");

            if (!HasEmployeeRole(employee.Role))
                throw new ValidationException("Selected user is not an employee.");

            if (!IsAdminRole(manager.Role))
            {
                if (NormalizeDepartment(manager.Department) == null)
                    throw new ValidationException(
                        "Your profile has no department. Ask an administrator to set it before creating an offboarding case.");

                if (!DepartmentEquals(manager.Department, employee.Department))
                    throw new ValidationException("Selected employee is not in your department.");
            }

            if (string.IsNullOrWhiteSpace(newCase.EmployeeFirstName))
                newCase.EmployeeFirstName = employee.FirstName;
            if (string.IsNullOrWhiteSpace(newCase.EmployeeLastName))
                newCase.EmployeeLastName = employee.LastName;
            if (string.IsNullOrWhiteSpace(newCase.EmployeeEmail))
                newCase.EmployeeEmail = employee.Email;
            if (string.IsNullOrWhiteSpace(newCase.Department) && !string.IsNullOrWhiteSpace(employee.Department))
                newCase.Department = employee.Department!;

            if (distinctIds.Count == 0)
                distinctIds = await _userResourceRepository.GetActiveResourceIdsByUserIdAsync(employee.Id, cancellationToken);
        }
        else
        {
            if (newCase.EmployeeId.HasValue && newCase.EmployeeId.Value > 0)
            {
                var manager = await _userRepository.GetByIdAsync(newCase.CreatedByManagerId, cancellationToken);
                if (manager == null)
                    throw new NotFoundException("Creating manager not found with id " + newCase.CreatedByManagerId);

                var employee = await _userRepository.GetByIdAsync(newCase.EmployeeId.Value, cancellationToken);
                if (employee == null)
                    throw new NotFoundException("Employee user not found with id " + newCase.EmployeeId.Value);

                if (!employee.IsActive)
                    throw new ValidationException("Selected employee is not active.");

                if (!HasEmployeeRole(employee.Role))
                    throw new ValidationException("Selected user is not an employee.");

                if (!IsAdminRole(manager.Role))
                {
                    if (NormalizeDepartment(manager.Department) == null)
                        throw new ValidationException(
                            "Your profile has no department. Ask an administrator to set it before linking an employee user.");

                    if (!DepartmentEquals(manager.Department, employee.Department))
                        throw new ValidationException("Selected employee is not in your department.");
                }

                if (string.IsNullOrWhiteSpace(newCase.EmployeeFirstName))
                    newCase.EmployeeFirstName = employee.FirstName;
                if (string.IsNullOrWhiteSpace(newCase.EmployeeLastName))
                    newCase.EmployeeLastName = employee.LastName;
                if (string.IsNullOrWhiteSpace(newCase.EmployeeEmail))
                    newCase.EmployeeEmail = employee.Email;
                if (string.IsNullOrWhiteSpace(newCase.Department) && !string.IsNullOrWhiteSpace(employee.Department))
                    newCase.Department = employee.Department!;
            }
            else
            {
                newCase.EmployeeId = null;
            }
        }

        CaseValidator.ValidateResourceCountForCreate(newCase.CaseType, distinctIds.Count);

        foreach (var rid in distinctIds)
        {
            var resource = await _resourceRepository.GetByIdAsync(rid, cancellationToken);
            if (resource == null)
                throw new ValidationException($"Unknown resource id: {rid}");
        }

        var creator = await _userRepository.GetByIdAsync(newCase.CreatedByManagerId, cancellationToken);
        if (creator == null)
            throw new NotFoundException("Creating user not found with id " + newCase.CreatedByManagerId);

        if (!IsAdminRole(creator.Role))
        {
            if (!newCase.AssignedCaseAdminId.HasValue || newCase.AssignedCaseAdminId.Value <= 0)
                throw new ValidationException("Choose a case admin.");
        }
        else
        {
            if (!newCase.AssignedCaseAdminId.HasValue || newCase.AssignedCaseAdminId.Value <= 0)
                newCase.AssignedCaseAdminId = creator.Id;
        }

        var caseAdmin = await _userRepository.GetByIdAsync(newCase.AssignedCaseAdminId!.Value, cancellationToken);
        if (caseAdmin == null || !caseAdmin.IsActive || !IsAdminRole(caseAdmin.Role))
            throw new ValidationException("Case admin must be an active user with the Admin role.");

        CaseValidator.Validate(newCase);

        newCase.Status = CaseStatus.Pending;
        newCase.CreatedAt = DateTime.UtcNow;
        newCase.TotalResourcesCount = distinctIds.Count;
        newCase.CompletedResourcesCount = 0;
        newCase.CompletedAt = null;

        var saved = await _caseRepository.AddAsync(newCase, cancellationToken);

        foreach (var rid in distinctIds)
        {
            var cr = new CaseResource
            {
                CaseId = saved.Id,
                ResourceId = rid,
                Status = CaseResourceStatus.Pending,
                CreatedAt = DateTime.UtcNow,
            };
            await _caseResourceRepository.AddAsync(cr, cancellationToken);
        }

        return await _caseRepository.GetByIdAsync(saved.Id, cancellationToken) ?? saved;
    }

    private static bool IsAdminRole(string? role) =>
        RoleParts(role).Any(p => p.Equals("Admin", StringComparison.OrdinalIgnoreCase));

    private static bool HasEmployeeRole(string? role) =>
        RoleParts(role).Any(p => p.Equals("Employee", StringComparison.OrdinalIgnoreCase));

    private static IEnumerable<string> RoleParts(string? role) =>
        (role ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    private static string? NormalizeDepartment(string? d) =>
        string.IsNullOrWhiteSpace(d) ? null : d.Trim();

    private static bool DepartmentEquals(string? a, string? b) =>
        string.Equals(NormalizeDepartment(a), NormalizeDepartment(b), StringComparison.OrdinalIgnoreCase);

    public async Task UpdateCaseAsync(Case delta, CancellationToken cancellationToken = default)
    {
        var existing = await _caseRepository.GetByIdAsync(delta.Id, cancellationToken);
        if (existing == null)
            throw new NotFoundException("Case not found with id " + delta.Id);

        existing.CaseType = delta.CaseType;
        existing.Status = delta.Status;
        existing.EmployeeFirstName = delta.EmployeeFirstName;
        existing.EmployeeLastName = delta.EmployeeLastName;
        existing.EmployeePersonalIdNumber = delta.EmployeePersonalIdNumber;
        existing.EmployeeEmail = delta.EmployeeEmail;
        existing.EmployeeMobileNumber = delta.EmployeeMobileNumber;
        existing.Department = delta.Department;
        existing.EmployeeCompany = delta.EmployeeCompany;
        existing.EmployeeJobTitle = delta.EmployeeJobTitle;
        existing.EmploymentStartDate = delta.EmploymentStartDate;
        existing.EmploymentEndDate = delta.EmploymentEndDate;
        existing.StartDate = delta.StartDate;
        existing.AdminNotes = delta.AdminNotes;
        existing.LastModifiedByAdminId = delta.LastModifiedByAdminId;
        existing.AssignedCaseAdminId = delta.AssignedCaseAdminId;

        if (existing.AssignedCaseAdminId.HasValue)
        {
            var a = await _userRepository.GetByIdAsync(existing.AssignedCaseAdminId.Value, cancellationToken);
            if (a == null || !a.IsActive || !IsAdminRole(a.Role))
                throw new ValidationException("Case admin must be an active user with the Admin role.");
        }

        existing.UpdatedAt = DateTime.UtcNow;
        CaseValidator.Validate(existing);
        await _caseRepository.UpdateAsync(existing, cancellationToken);
    }

    public async Task<Case?> TransitionPendingCaseToInProgressWhenOpenedByAdminAsync(
        int caseId,
        int adminUserId,
        CancellationToken cancellationToken = default)
    {
        var c = await _caseRepository.GetByIdAsync(caseId, cancellationToken);
        if (c == null || c.Status != CaseStatus.Pending)
            return c;

        c.Status = CaseStatus.InProgress;
        c.LastModifiedByAdminId = adminUserId;
        c.UpdatedAt = DateTime.UtcNow;
        CaseValidator.Validate(c);
        await _caseRepository.UpdateAsync(c, cancellationToken);
        return await _caseRepository.GetByIdAsync(caseId, cancellationToken);
    }

    public async Task DeleteCaseAsync(int id, CancellationToken cancellationToken = default)
    {
        var existing = await _caseRepository.GetByIdAsync(id, cancellationToken);
        if (existing == null)
            throw new NotFoundException("Case not found with id " + id);

        await _caseRepository.DeleteAsync(id, cancellationToken);
    }
}
