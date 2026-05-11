using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnOffboardingApi.API.Authorization;
using OnOffboardingApi.Shared.DTOs.Requests;
using OnOffboardingApi.Shared.DTOs.Responses;
using OnOffboardingApi.Core.Domain.Entities;
using OnOffboardingApi.Core.Interfaces.Services;

namespace OnOffboardingApi.API.Controllers;

// handles HTTP requests for case resources
// a case resource is basically a resource that is assigned to a specific case
// for example: "Office 365" assigned to "John's onboarding case"
[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "AnyRole")]
public class CaseResourcesController : ControllerBase
{
    private readonly ICaseResourceService _caseResourceService;
    private readonly ICaseService _caseService;
    private readonly IUserService _userService;
    private readonly IMapper _mapper;

    public CaseResourcesController(
        ICaseResourceService caseResourceService,
        ICaseService caseService,
        IUserService userService,
        IMapper mapper)
    {
        _caseResourceService = caseResourceService;
        _caseService = caseService;
        _userService = userService;
        _mapper = mapper;
    }

    /// <summary>Admins may only access case resources for cases they are assigned as case admin.</summary>
    private async Task<ActionResult?> ForbidAdminUnlessOwnsCaseAsync(Case caseEntity, CancellationToken cancellationToken)
    {
        if (!AppRoleHelpers.IsCaseAdminScopedOperator(User))
            return null;

        var actorId = await EntraUserResolver.TryGetUserIdAsync(User, _userService, cancellationToken);
        if (!actorId.HasValue)
            return Unauthorized();

        if (caseEntity.AssignedCaseAdminId != actorId.Value)
            return Forbid();

        return null;
    }

    /// <summary>Managers (without Admin) may only read checklist rows for cases they created.</summary>
    private async Task<ActionResult?> ForbidManagerUnlessCreatedCaseAsync(Case caseEntity, CancellationToken cancellationToken)
    {
        if (!AppRoleHelpers.IsManagerPortalOnly(User))
            return null;

        var actorId = await EntraUserResolver.TryGetUserIdAsync(User, _userService, cancellationToken);
        if (!actorId.HasValue)
            return Unauthorized();

        if (caseEntity.CreatedByManagerId != actorId.Value)
            return Forbid();

        return null;
    }

    /// <summary>Employees may only read checklist rows for their own case.</summary>
    private async Task<ActionResult?> ForbidEmployeeUnlessOwnCaseAsync(Case caseEntity, CancellationToken cancellationToken)
    {
        if (!AppRoleHelpers.IsEmployeePortalOnly(User))
            return null;

        var actorId = await EntraUserResolver.TryGetUserIdAsync(User, _userService, cancellationToken);
        if (!actorId.HasValue)
            return Unauthorized();

        var actor = await _userService.GetByIdAsync(actorId.Value, cancellationToken);
        if (actor == null)
            return Unauthorized();

        if (!EmployeeCaseOwnership.Matches(caseEntity, actor))
            return Forbid();

        return null;
    }

    // GET api/caseresources/pending-queue
    [HttpGet("pending-queue")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult<List<PendingQueueItemResponse>>> GetPendingQueue(CancellationToken cancellationToken)
    {
        var rows = await _caseResourceService.GetPendingUnassignedAsync(cancellationToken);
        if (AppRoleHelpers.IsCaseAdminScopedOperator(User))
        {
            var actorId = await EntraUserResolver.TryGetUserIdAsync(User, _userService, cancellationToken);
            if (!actorId.HasValue)
                return Unauthorized();
            rows = rows.Where(r => r.Case.AssignedCaseAdminId == actorId.Value).ToList();
        }

        var response = rows.Select(cr => new PendingQueueItemResponse
        {
            CaseResourceId = cr.Id,
            CaseId = cr.CaseId,
            CaseType = cr.Case.CaseType,
            EmployeeDisplayName = $"{cr.Case.EmployeeFirstName} {cr.Case.EmployeeLastName}".Trim(),
            ResourceId = cr.ResourceId,
            ResourceName = cr.Resource?.Name ?? "",
            CaseResourceCreatedAt = cr.CreatedAt,
        }).ToList();
        return Ok(response);
    }

    // GET api/caseresources/by-case/5
    // gets all resources for a specific case
    [HttpGet("by-case/{caseId}")]
    public async Task<ActionResult<List<CaseResourceResponse>>> GetByCaseId(int caseId, CancellationToken cancellationToken)
    {
        var parentCase = await _caseService.GetByIdAsync(caseId, cancellationToken);
        if (parentCase == null)
            return NotFound();

        var denied = await ForbidAdminUnlessOwnsCaseAsync(parentCase, cancellationToken);
        if (denied != null)
            return denied;

        var deniedEmp = await ForbidEmployeeUnlessOwnCaseAsync(parentCase, cancellationToken);
        if (deniedEmp != null)
            return deniedEmp;

        var deniedMgr = await ForbidManagerUnlessCreatedCaseAsync(parentCase, cancellationToken);
        if (deniedMgr != null)
            return deniedMgr;

        var caseResources = await _caseResourceService.GetByCaseIdAsync(caseId, cancellationToken);
        var response = _mapper.Map<List<CaseResourceResponse>>(caseResources);
        return Ok(response);
    }

    // GET api/caseresources/5
    // gets a single case resource by id
    [HttpGet("{id}")]
    public async Task<ActionResult<CaseResourceResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var caseResource = await _caseResourceService.GetByIdAsync(id, cancellationToken);

        if (caseResource == null)
        {
            return NotFound();
        }

        if (caseResource.Case == null)
            return NotFound();

        var denied = await ForbidAdminUnlessOwnsCaseAsync(caseResource.Case, cancellationToken);
        if (denied != null)
            return denied;

        var deniedEmp = await ForbidEmployeeUnlessOwnCaseAsync(caseResource.Case, cancellationToken);
        if (deniedEmp != null)
            return deniedEmp;

        var deniedMgr = await ForbidManagerUnlessCreatedCaseAsync(caseResource.Case, cancellationToken);
        if (deniedMgr != null)
            return deniedMgr;

        var response = _mapper.Map<CaseResourceResponse>(caseResource);
        return Ok(response);
    }

    // POST api/caseresources
    // adds a resource to a case
    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult<CaseResourceResponse>> Create(
        [FromBody] CreateCaseResourceRequest request,
        CancellationToken cancellationToken)
    {
        var parentCase = await _caseService.GetByIdAsync(request.CaseId, cancellationToken);
        if (parentCase == null)
            return NotFound();

        var denied = await ForbidAdminUnlessOwnsCaseAsync(parentCase, cancellationToken);
        if (denied != null)
            return denied;

        var caseResource = _mapper.Map<CaseResource>(request);
        var created = await _caseResourceService.CreateCaseResourceAsync(caseResource, cancellationToken);
        var response = _mapper.Map<CaseResourceResponse>(created);

        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    // PUT api/caseresources/5
    // updates a case resource (like changing its status)
    [HttpPut("{id}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult> Update(
        int id,
        [FromBody] UpdateCaseResourceRequest request,
        CancellationToken cancellationToken)
    {
        var oid = User.FindFirst("oid")?.Value
            ?? User.FindFirst("http://schemas.microsoft.com/identity/claims/objectidentifier")?.Value;
        int? actingUserId = null;
        if (!string.IsNullOrEmpty(oid))
        {
            var me = await _userService.GetByEntraObjectIdAsync(oid, cancellationToken);
            actingUserId = me?.Id;
        }

        var existingRow = await _caseResourceService.GetByIdAsync(id, cancellationToken);
        if (existingRow == null)
            return NotFound();
        if (existingRow.Case == null)
            return NotFound();

        var deniedUpdate = await ForbidAdminUnlessOwnsCaseAsync(existingRow.Case, cancellationToken);
        if (deniedUpdate != null)
            return deniedUpdate;

        var caseResource = _mapper.Map<CaseResource>(request);
        caseResource.Id = id;

        await _caseResourceService.UpdateCaseResourceAsync(caseResource, actingUserId, cancellationToken);

        return NoContent();
    }

    // DELETE api/caseresources/5
    // removes a resource from a case
    [HttpDelete("{id}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var existingRow = await _caseResourceService.GetByIdAsync(id, cancellationToken);
        if (existingRow == null)
            return NotFound();
        if (existingRow.Case == null)
            return NotFound();

        var deniedDelete = await ForbidAdminUnlessOwnsCaseAsync(existingRow.Case, cancellationToken);
        if (deniedDelete != null)
            return deniedDelete;

        await _caseResourceService.DeleteCaseResourceAsync(id, cancellationToken);
        return NoContent();
    }
}
