using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnOffboardingApi.API.Authorization;
using OnOffboardingApi.Core.Domain.Entities;
using OnOffboardingApi.Core.Interfaces.Services;
using OnOffboardingApi.Shared.DTOs.Requests;
using OnOffboardingApi.Shared.DTOs.Responses;

namespace OnOffboardingApi.API.Controllers;

// handles all the HTTP requests for users
[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "ManagerOrAdmin")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly IMapper _mapper;

    public UsersController(IUserService userService, IMapper mapper)
    {
        _userService = userService;
        _mapper = mapper;
    }

    // GET api/users — admins: all users; managers (without Admin): same department only
    [HttpGet]
    public async Task<ActionResult<List<UserResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var users = await _userService.GetAllUsersAsync(cancellationToken);

        if (AppRoleHelpers.IsManagerPortalOnly(User))
        {
            var actor = await GetActorAsync(cancellationToken);
            if (actor == null)
                return Unauthorized();

            if (string.IsNullOrWhiteSpace(actor.Department))
                users = new List<User>();
            else
            {
                var dept = actor.Department.Trim();
                users = users.Where(u => string.Equals(u.Department?.Trim(), dept, StringComparison.OrdinalIgnoreCase)).ToList();
            }
        }

        var response = _mapper.Map<List<UserResponse>>(users);
        return Ok(response);
    }

    // GET api/users/case-employee-options?department= — managers: same-dept employees; admins: all or filtered
    [HttpGet("case-employee-options")]
    public async Task<ActionResult<List<UserResponse>>> GetCaseEmployeeOptions(
        [FromQuery] string? department,
        CancellationToken cancellationToken)
    {
        var oid = User.FindFirst("oid")?.Value
            ?? User.FindFirst("http://schemas.microsoft.com/identity/claims/objectidentifier")?.Value;
        if (string.IsNullOrEmpty(oid))
            return Unauthorized();

        var actor = await _userService.GetByEntraObjectIdAsync(oid, cancellationToken);
        if (actor == null)
            return Unauthorized();

        var users = await _userService.GetEmployeesForCaseSelectionAsync(actor.Id, department, cancellationToken);
        return Ok(_mapper.Map<List<UserResponse>>(users));
    }

    // GET api/users/case-admin-options — active users with Admin role (assign case admin)
    [HttpGet("case-admin-options")]
    public async Task<ActionResult<List<UserResponse>>> GetCaseAdminOptions(CancellationToken cancellationToken)
    {
        var users = await _userService.GetCaseAdminOptionsAsync(cancellationToken);
        return Ok(_mapper.Map<List<UserResponse>>(users));
    }

    // GET api/users/by-email?email=someone@example.com
    // looks up a user by their email address
    [HttpGet("by-email")]
    public async Task<ActionResult<UserResponse>> GetByEmail(
        [FromQuery] string email,
        CancellationToken cancellationToken)
    {
        var user = await _userService.GetByEmailAsync(email, cancellationToken);

        if (user == null)
        {
            return NotFound();
        }

        if (AppRoleHelpers.IsManagerPortalOnly(User))
        {
            var actor = await GetActorAsync(cancellationToken);
            if (actor == null)
                return Unauthorized();
            if (!IsSameDepartment(actor, user))
                return NotFound();
        }

        var response = _mapper.Map<UserResponse>(user);
        return Ok(response);
    }

    // GET api/users/5/active-resource-ids — catalog IDs still granted (offboarding defaults)
    [HttpGet("{id}/active-resource-ids")]
    public async Task<ActionResult<List<int>>> GetActiveResourceIds(int id, CancellationToken cancellationToken)
    {
        var user = await _userService.GetByIdAsync(id, cancellationToken);
        if (user == null)
            return NotFound();

        if (AppRoleHelpers.IsManagerPortalOnly(User))
        {
            var actor = await GetActorAsync(cancellationToken);
            if (actor == null)
                return Unauthorized();
            if (!IsSameDepartment(actor, user))
                return NotFound();
        }

        var ids = await _userService.GetActiveResourceIdsForUserAsync(id, cancellationToken);
        return Ok(ids);
    }

    // GET api/users/5
    // returns a single user by id
    [HttpGet("{id}")]
    public async Task<ActionResult<UserResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var user = await _userService.GetByIdAsync(id, cancellationToken);

        if (user == null)
        {
            return NotFound();
        }

        if (AppRoleHelpers.IsManagerPortalOnly(User))
        {
            var actor = await GetActorAsync(cancellationToken);
            if (actor == null)
                return Unauthorized();
            if (!IsSameDepartment(actor, user))
                return NotFound();
        }

        var response = _mapper.Map<UserResponse>(user);
        return Ok(response);
    }

    // PUT api/users/5 — admin-only profile fields. Email and Entra roles still sync from Entra on login.
    [HttpPut("{id}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult> UpdateAdminFields(
        int id,
        [FromBody] AdminUpdateUserRequest request,
        CancellationToken cancellationToken)
    {
        await _userService.UpdateAdminEditableFieldsAsync(id, request, cancellationToken);
        return NoContent();
    }

    // DELETE api/users/5
    // deletes a user
    [HttpDelete("{id}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _userService.DeleteUserAsync(id, cancellationToken);
        return NoContent();
    }

    private async Task<User?> GetActorAsync(CancellationToken cancellationToken)
    {
        var oid = User.FindFirst("oid")?.Value
            ?? User.FindFirst("http://schemas.microsoft.com/identity/claims/objectidentifier")?.Value;
        if (string.IsNullOrEmpty(oid))
            return null;

        return await _userService.GetByEntraObjectIdAsync(oid, cancellationToken);
    }

    private static bool IsSameDepartment(User actor, User target)
    {
        var d = actor.Department?.Trim();
        var t = target.Department?.Trim();
        if (string.IsNullOrEmpty(d) || string.IsNullOrEmpty(t))
            return false;
        return string.Equals(d, t, StringComparison.OrdinalIgnoreCase);
    }
}
