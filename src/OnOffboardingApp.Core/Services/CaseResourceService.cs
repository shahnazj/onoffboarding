using OnOffboardingApi.Core.Domain.Entities;
using OnOffboardingApi.Shared.Enums;
using OnOffboardingApi.Core.Exceptions;
using OnOffboardingApi.Core.Interfaces.Repositories;
using OnOffboardingApi.Core.Interfaces.Services;

namespace OnOffboardingApi.Core.Services;

// does the business logic for case resources
public class CaseResourceService : ICaseResourceService
{
    private readonly ICaseResourceRepository _caseResourceRepository;
    private readonly ICaseRepository _caseRepository;
    private readonly IResourceRepository _resourceRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUserResourceRepository _userResourceRepository;

    public CaseResourceService(
        ICaseResourceRepository caseResourceRepository,
        ICaseRepository caseRepository,
        IResourceRepository resourceRepository,
        IUserRepository userRepository,
        IUserResourceRepository userResourceRepository)
    {
        _caseResourceRepository = caseResourceRepository;
        _caseRepository = caseRepository;
        _resourceRepository = resourceRepository;
        _userRepository = userRepository;
        _userResourceRepository = userResourceRepository;
    }

    public async Task<CaseResource?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _caseResourceRepository.GetByIdAsync(id, cancellationToken);
    }

    public async Task<List<CaseResource>> GetByCaseIdAsync(int caseId, CancellationToken cancellationToken = default)
    {
        var caseEntity = await _caseRepository.GetByIdAsync(caseId, cancellationToken);
        if (caseEntity == null)
            throw new NotFoundException("Case not found with id " + caseId);

        return await _caseResourceRepository.GetByCaseIdAsync(caseId, cancellationToken);
    }

    public async Task<List<CaseResource>> GetPendingUnassignedAsync(CancellationToken cancellationToken = default)
    {
        return await _caseResourceRepository.GetPendingUnassignedAsync(cancellationToken);
    }

    public async Task<CaseResource> CreateCaseResourceAsync(CaseResource caseResource, CancellationToken cancellationToken = default)
    {
        var caseEntity = await _caseRepository.GetByIdAsync(caseResource.CaseId, cancellationToken);
        if (caseEntity == null)
            throw new NotFoundException("Case not found with id " + caseResource.CaseId);

        var resource = await _resourceRepository.GetByIdAsync(caseResource.ResourceId, cancellationToken);
        if (resource == null)
            throw new NotFoundException("Resource not found with id " + caseResource.ResourceId);

        caseResource.Status = CaseResourceStatus.Pending;
        caseResource.CreatedAt = DateTime.UtcNow;

        var created = await _caseResourceRepository.AddAsync(caseResource, cancellationToken);
        await SyncCaseFromResourcesAsync(caseResource.CaseId, cancellationToken);
        return created;
    }

    public async Task UpdateCaseResourceAsync(CaseResource caseResource, int? actingUserId, CancellationToken cancellationToken = default)
    {
        // Must mutate this instance: GetByIdAsync returns a tracked entity; calling Update() on a second
        // instance with the same key causes EF "already being tracked" errors.
        var existing = await _caseResourceRepository.GetByIdAsync(caseResource.Id, cancellationToken);
        if (existing == null)
            throw new NotFoundException("CaseResource not found with id " + caseResource.Id);

        var parentCase = existing.Case ?? await _caseRepository.GetByIdAsync(existing.CaseId, cancellationToken);
        if (parentCase == null)
            throw new NotFoundException("Case not found with id " + existing.CaseId);

        if (IsClosedCaseResource(existing.Status, parentCase.CaseType))
        {
            var closedLabel = parentCase.CaseType == CaseType.Onboarding
                ? "Granted or Can't be granted"
                : "Revoked or Can't be revoked";
            throw new ValidationException(
                $"This checklist item is closed ({closedLabel}) and cannot be changed.");
        }

        EnsureStatusAllowedForCaseType(caseResource.Status, parentCase.CaseType);

        existing.Status = caseResource.Status;
        existing.AssignedToAdminId = caseResource.AssignedToAdminId;
        existing.CompletedByAdminId = caseResource.CompletedByAdminId;
        existing.Notes = caseResource.Notes;

        if (actingUserId.HasValue)
        {
            if (existing.Status == CaseResourceStatus.InProgress && !existing.AssignedToAdminId.HasValue)
                existing.AssignedToAdminId = actingUserId;
            if (IsClosedCaseResource(existing.Status, parentCase.CaseType) && !existing.CompletedByAdminId.HasValue)
                existing.CompletedByAdminId = actingUserId;
        }

        var willTerminal = IsClosedCaseResource(existing.Status, parentCase.CaseType);

        if (willTerminal)
            existing.CompletedAt = DateTime.UtcNow;
        else
            existing.CompletedAt = null;

        existing.UpdatedAt = DateTime.UtcNow;

        await _caseResourceRepository.UpdateAsync(existing, cancellationToken);

        if (willTerminal && ShouldApplyUserResourceChange(parentCase.CaseType, existing.Status))
            await ApplyUserResourceForCompletedStepAsync(parentCase, existing, cancellationToken);

        await SyncCaseFromResourcesAsync(existing.CaseId, cancellationToken);
    }

    /// <summary>
    /// Onboarding + <see cref="CaseResourceStatus.Granted"/>: create active grant.
    /// Offboarding + <see cref="CaseResourceStatus.Revoked"/>: revoke matching active grant.
    /// </summary>
    private async Task ApplyUserResourceForCompletedStepAsync(
        Case parentCase,
        CaseResource completedRow,
        CancellationToken cancellationToken)
    {
        var employeeUserId = await ResolveEmployeeUserIdAsync(parentCase, cancellationToken);
        if (!employeeUserId.HasValue || !completedRow.CompletedByAdminId.HasValue)
            return;

        var adminId = completedRow.CompletedByAdminId.Value;

        if (parentCase.CaseType == CaseType.Onboarding)
        {
            if (completedRow.Status != CaseResourceStatus.Granted)
                return;

            var existingGrant = await _userResourceRepository.GetActiveGrantAsync(
                employeeUserId.Value, completedRow.ResourceId, cancellationToken);
            if (existingGrant != null)
                return;

            await _userResourceRepository.AddAsync(new UserResource
            {
                UserId = employeeUserId.Value,
                ResourceId = completedRow.ResourceId,
                GrantedByCaseId = parentCase.Id,
                GrantedByAdminId = adminId,
                GrantedAt = DateTime.UtcNow,
                IsActive = true,
                Notes = completedRow.Notes,
            }, cancellationToken);
        }
        else if (parentCase.CaseType == CaseType.Offboarding)
        {
            if (completedRow.Status != CaseResourceStatus.Revoked)
                return;

            var grant = await _userResourceRepository.GetActiveGrantAsync(
                employeeUserId.Value, completedRow.ResourceId, cancellationToken);
            if (grant == null)
                return;

            grant.RevokedByCaseId = parentCase.Id;
            grant.RevokedByAdminId = adminId;
            grant.RevokedAt = DateTime.UtcNow;
            grant.IsActive = false;
            if (!string.IsNullOrWhiteSpace(completedRow.Notes))
                grant.Notes = completedRow.Notes;

            await _userResourceRepository.UpdateAsync(grant, cancellationToken);
        }
    }

    private static bool ShouldApplyUserResourceChange(CaseType caseType, CaseResourceStatus terminalStatus) =>
        (caseType == CaseType.Onboarding && terminalStatus == CaseResourceStatus.Granted)
        || (caseType == CaseType.Offboarding && terminalStatus == CaseResourceStatus.Revoked);

    private static bool IsClosedCaseResource(CaseResourceStatus status, CaseType caseType) =>
        caseType == CaseType.Onboarding
            ? status is CaseResourceStatus.Granted or CaseResourceStatus.CantBeGranted
            : status is CaseResourceStatus.Revoked or CaseResourceStatus.CantBeRevoked;

    private static bool CountsTowardCaseCompleted(CaseResourceStatus status, CaseType caseType) =>
        IsClosedCaseResource(status, caseType);

    private static void EnsureStatusAllowedForCaseType(CaseResourceStatus status, CaseType caseType)
    {
        switch (status)
        {
            case CaseResourceStatus.Pending:
            case CaseResourceStatus.InProgress:
                return;
            case CaseResourceStatus.Granted:
            case CaseResourceStatus.CantBeGranted:
                if (caseType != CaseType.Onboarding)
                    throw new ValidationException(
                        "Granted and Can't be granted can only be used on onboarding cases.");
                return;
            case CaseResourceStatus.Revoked:
            case CaseResourceStatus.CantBeRevoked:
                if (caseType != CaseType.Offboarding)
                    throw new ValidationException(
                        "Revoked and Can't be revoked can only be used on offboarding cases.");
                return;
            default:
                throw new ValidationException("Unknown case resource status.");
        }
    }

    private async Task<int?> ResolveEmployeeUserIdAsync(Case caseEntity, CancellationToken cancellationToken)
    {
        if (caseEntity.EmployeeId.HasValue && caseEntity.EmployeeId.Value > 0)
            return caseEntity.EmployeeId.Value;

        if (string.IsNullOrWhiteSpace(caseEntity.EmployeeEmail))
            return null;

        var normalized = caseEntity.EmployeeEmail.Trim();
        var user = await _userRepository.GetByEmailAsync(normalized, cancellationToken);
        return user?.Id;
    }

    public async Task DeleteCaseResourceAsync(int id, CancellationToken cancellationToken = default)
    {
        var existing = await _caseResourceRepository.GetByIdAsync(id, cancellationToken);
        if (existing == null)
            throw new NotFoundException("CaseResource not found with id " + id);

        var parentCase = existing.Case ?? await _caseRepository.GetByIdAsync(existing.CaseId, cancellationToken);
        if (parentCase == null)
            throw new NotFoundException("Case not found with id " + existing.CaseId);

        if (IsClosedCaseResource(existing.Status, parentCase.CaseType))
        {
            var closedLabel = parentCase.CaseType == CaseType.Onboarding
                ? "Granted or Can't be granted"
                : "Revoked or Can't be revoked";
            throw new ValidationException(
                $"This checklist item is closed ({closedLabel}) and cannot be removed.");
        }

        var caseId = existing.CaseId;
        await _caseResourceRepository.DeleteAsync(id, cancellationToken);
        await SyncCaseFromResourcesAsync(caseId, cancellationToken);
    }

    private async Task SyncCaseFromResourcesAsync(int caseId, CancellationToken cancellationToken)
    {
        var caseEntity = await _caseRepository.GetByIdAsync(caseId, cancellationToken);
        if (caseEntity == null)
            return;

        var list = await _caseResourceRepository.GetByCaseIdAsync(caseId, cancellationToken);
        caseEntity.TotalResourcesCount = list.Count;
        var done = list.Count(r => CountsTowardCaseCompleted(r.Status, caseEntity.CaseType));
        caseEntity.CompletedResourcesCount = done;

        if (list.Count == 0)
        {
            caseEntity.Status = CaseStatus.Pending;
            caseEntity.CompletedAt = null;
            await _caseRepository.UpdateAsync(caseEntity, cancellationToken);
            return;
        }

        if (done == list.Count)
        {
            caseEntity.Status = CaseStatus.Completed;
            caseEntity.CompletedAt ??= DateTime.UtcNow;
            await _caseRepository.UpdateAsync(caseEntity, cancellationToken);
            return;
        }

        caseEntity.CompletedAt = null;
        if (list.Any(r => r.Status != CaseResourceStatus.Pending))
            caseEntity.Status = CaseStatus.InProgress;
        else
            caseEntity.Status = CaseStatus.Pending;

        await _caseRepository.UpdateAsync(caseEntity, cancellationToken);
    }

}
