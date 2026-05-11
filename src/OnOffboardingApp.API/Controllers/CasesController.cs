using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnOffboardingApi.Shared.DTOs.Requests;
using OnOffboardingApi.Shared.DTOs.Responses;
using OnOffboardingApi.API.Authorization;
using OnOffboardingApi.Core.Domain.Entities;
using OnOffboardingApi.Core.Interfaces.Services;
using OnOffboardingApi.Shared.Enums;

namespace OnOffboardingApi.API.Controllers;

// handles all the HTTP requests for cases (onboarding and offboarding)
[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "AnyRole")]
public class CasesController : ControllerBase
{
    private readonly ICaseService _caseService;
    private readonly IUserService _userService;
    private readonly IMapper _mapper;

    public CasesController(ICaseService caseService, IUserService userService, IMapper mapper)
    {
        _caseService = caseService;
        _userService = userService;
        _mapper = mapper;
    }

    // GET api/cases
    // returns all cases
    [HttpGet]
    public async Task<ActionResult<List<CaseResponse>>> GetAll(CancellationToken cancellationToken)
    {
        List<Case> cases;
        if (AppRoleHelpers.IsCaseAdminScopedOperator(User))
        {
            var adminId = await EntraUserResolver.TryGetUserIdAsync(User, _userService, cancellationToken);
            if (!adminId.HasValue)
                return Unauthorized();
            cases = await _caseService.GetCasesAssignedToCaseAdminAsync(adminId.Value, cancellationToken);
        }
        else if (AppRoleHelpers.IsEmployeePortalOnly(User))
        {
            var actorId = await EntraUserResolver.TryGetUserIdAsync(User, _userService, cancellationToken);
            if (!actorId.HasValue)
                return Unauthorized();
            var actor = await _userService.GetByIdAsync(actorId.Value, cancellationToken);
            if (actor == null)
                return Unauthorized();
            cases = await _caseService.GetCasesForEmployeeAsync(actor.Id, actor.Email, cancellationToken);
        }
        else if (AppRoleHelpers.IsManagerPortalOnly(User))
        {
            var actorId = await EntraUserResolver.TryGetUserIdAsync(User, _userService, cancellationToken);
            if (!actorId.HasValue)
                return Unauthorized();
            cases = await _caseService.GetCasesCreatedByManagerAsync(actorId.Value, cancellationToken);
        }
        else
            cases = await _caseService.GetAllCasesAsync(cancellationToken);

        var response = _mapper.Map<List<CaseResponse>>(cases);
        return Ok(response);
    }

    // GET api/cases/5
    // returns a single case by its id
    [HttpGet("{id}")]
    public async Task<ActionResult<CaseResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var caseEntity = await _caseService.GetByIdAsync(id, cancellationToken);

        if (caseEntity == null)
        {
            return NotFound();
        }

        if (AppRoleHelpers.IsEmployeePortalOnly(User))
        {
            var actorId = await EntraUserResolver.TryGetUserIdAsync(User, _userService, cancellationToken);
            if (!actorId.HasValue)
                return Unauthorized();
            var actor = await _userService.GetByIdAsync(actorId.Value, cancellationToken);
            if (actor == null)
                return Unauthorized();
            if (!EmployeeCaseOwnership.Matches(caseEntity, actor))
                return Forbid();

            var employeeResponse = _mapper.Map<CaseResponse>(caseEntity);
            return Ok(employeeResponse);
        }

        if (AppRoleHelpers.IsManagerPortalOnly(User))
        {
            var actorId = await EntraUserResolver.TryGetUserIdAsync(User, _userService, cancellationToken);
            if (!actorId.HasValue)
                return Unauthorized();
            if (caseEntity.CreatedByManagerId != actorId.Value)
                return Forbid();

            var managerResponse = _mapper.Map<CaseResponse>(caseEntity);
            return Ok(managerResponse);
        }

        if (AppRoleHelpers.IsCaseAdminScopedOperator(User))
        {
            var actorId = await EntraUserResolver.TryGetUserIdAsync(User, _userService, cancellationToken);
            if (!actorId.HasValue)
                return Unauthorized();
            if (caseEntity.AssignedCaseAdminId != actorId.Value)
                return Forbid();

            if (caseEntity.Status == CaseStatus.Pending)
            {
                caseEntity = await _caseService.TransitionPendingCaseToInProgressWhenOpenedByAdminAsync(
                    id, actorId.Value, cancellationToken);
            }
        }

        if (caseEntity == null)
            return NotFound();

        var response = _mapper.Map<CaseResponse>(caseEntity);
        return Ok(response);
    }

    // POST api/cases
    // creates a new case
    [HttpPost]
    [Authorize(Policy = "ManagerOrAdmin")]
    public async Task<ActionResult<CaseResponse>> Create(
        [FromBody] CreateCaseRequest request,
        CancellationToken cancellationToken)
    {
        var oid = User.FindFirst("oid")?.Value
            ?? User.FindFirst("http://schemas.microsoft.com/identity/claims/objectidentifier")?.Value;
        if (string.IsNullOrEmpty(oid))
            return Unauthorized();

        var manager = await _userService.GetByEntraObjectIdAsync(oid, cancellationToken);
        if (manager == null)
            return Unauthorized();

        var caseEntity = _mapper.Map<Case>(request);
        caseEntity.CreatedByManagerId = manager.Id;

        var created = await _caseService.CreateCaseWithResourcesAsync(
            caseEntity,
            request.ResourceIds ?? new List<int>(),
            cancellationToken);
        var response = _mapper.Map<CaseResponse>(created);

        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    // PUT api/cases/5
    // updates an existing case
    [HttpPut("{id}")]
    [Authorize(Policy = "ManagerOrAdmin")]
    public async Task<ActionResult> Update(
        int id,
        [FromBody] UpdateCaseRequest request,
        CancellationToken cancellationToken)
    {
        var existing = await _caseService.GetByIdAsync(id, cancellationToken);
        if (existing == null)
            return NotFound();

        if (AppRoleHelpers.IsCaseAdminScopedOperator(User))
        {
            var actorId = await EntraUserResolver.TryGetUserIdAsync(User, _userService, cancellationToken);
            if (!actorId.HasValue)
                return Unauthorized();
            if (existing.AssignedCaseAdminId != actorId.Value)
                return Forbid();

            existing.AdminNotes = request.AdminNotes;
            existing.AssignedCaseAdminId = request.AssignedCaseAdminId is > 0 ? request.AssignedCaseAdminId : null;
            existing.LastModifiedByAdminId = actorId.Value;
            await _caseService.UpdateCaseAsync(existing, cancellationToken);
            return NoContent();
        }

        if (AppRoleHelpers.IsManagerPortalOnly(User))
        {
            var actorId = await EntraUserResolver.TryGetUserIdAsync(User, _userService, cancellationToken);
            if (!actorId.HasValue)
                return Unauthorized();
            if (existing.CreatedByManagerId != actorId.Value)
                return Forbid();

            var managerCase = _mapper.Map<Case>(request);
            managerCase.Id = id;
            await _caseService.UpdateCaseAsync(managerCase, cancellationToken);
            return NoContent();
        }

        var caseEntity = _mapper.Map<Case>(request);
        caseEntity.Id = id;

        await _caseService.UpdateCaseAsync(caseEntity, cancellationToken);

        return NoContent();
    }

    // DELETE api/cases/5 — admins: any case; managers: only cases they created (CreatedByManagerId)
    [HttpDelete("{id}")]
    [Authorize(Policy = "ManagerOrAdmin")]
    public async Task<ActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var actorId = await EntraUserResolver.TryGetUserIdAsync(User, _userService, cancellationToken);
        if (!actorId.HasValue)
            return Unauthorized();

        var caseEntity = await _caseService.GetByIdAsync(id, cancellationToken);
        if (caseEntity == null)
            return NotFound();

        var isAdmin = AppRoleHelpers.IsInAppRole(User, "Admin");
        var isManager = AppRoleHelpers.IsInAppRole(User, "Manager");
        if (isAdmin && !isManager)
        {
            if (caseEntity.AssignedCaseAdminId != actorId.Value)
                return Forbid();
        }
        else if (!isAdmin && caseEntity.CreatedByManagerId != actorId.Value)
            return Forbid();

        await _caseService.DeleteCaseAsync(id, cancellationToken);
        return NoContent();
    }
}
