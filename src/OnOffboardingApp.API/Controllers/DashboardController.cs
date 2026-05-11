using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnOffboardingApi.API.Authorization;
using OnOffboardingApi.Shared.DTOs.Responses;
using OnOffboardingApi.Shared.Enums;
using OnOffboardingApi.Core.Domain.Entities;
using OnOffboardingApi.Core.Interfaces.Services;

namespace OnOffboardingApi.API.Controllers;

// this controller gives some basic stats for a dashboard page
// like how many cases are pending, how many users are active, etc
[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "AnyRole")]
public class DashboardController : ControllerBase
{
    private readonly ICaseService _caseService;
    private readonly IUserService _userService;
    private readonly IResourceService _resourceService;

    public DashboardController(
        ICaseService caseService,
        IUserService userService,
        IResourceService resourceService)
    {
        _caseService = caseService;
        _userService = userService;
        _resourceService = resourceService;
    }

    // GET api/dashboard
    // returns a bunch of counts for the dashboard
    [HttpGet]
    public async Task<ActionResult<DashboardResponse>> GetDashboard(CancellationToken cancellationToken)
    {
        // get all the data we need
        var allCases = await _caseService.GetAllCasesAsync(cancellationToken);
        if (AppRoleHelpers.IsCaseAdminScopedOperator(User))
        {
            var adminId = await EntraUserResolver.TryGetUserIdAsync(User, _userService, cancellationToken);
            if (!adminId.HasValue)
                return Unauthorized();
            allCases = allCases.Where(c => c.AssignedCaseAdminId == adminId.Value).ToList();
        }
        else if (AppRoleHelpers.IsManagerPortalOnly(User))
        {
            var managerId = await EntraUserResolver.TryGetUserIdAsync(User, _userService, cancellationToken);
            if (!managerId.HasValue)
                return Unauthorized();
            allCases = allCases.Where(c => c.CreatedByManagerId == managerId.Value).ToList();
        }

        var managerPortalOnly = AppRoleHelpers.IsManagerPortalOnly(User);
        var allUsers = managerPortalOnly
            ? new List<User>()
            : await _userService.GetAllUsersAsync(cancellationToken);
        var allResources = await _resourceService.GetAllResourcesAsync(cancellationToken);

        // count the cases by status
        var pendingCases = 0;
        var inProgressCases = 0;
        var completedCases = 0;

        foreach (var c in allCases)
        {
            if (c.Status == CaseStatus.Pending)
            {
                pendingCases++;
            }
            else if (c.Status == CaseStatus.InProgress)
            {
                inProgressCases++;
            }
            else if (c.Status == CaseStatus.Completed)
            {
                completedCases++;
            }
        }

        int? totalUsers = null;
        int? activeUsers = null;
        if (!managerPortalOnly)
        {
            totalUsers = allUsers.Count;
            activeUsers = 0;
            foreach (var u in allUsers)
            {
                if (u.IsActive)
                    activeUsers++;
            }
        }

        // build the response
        var response = new DashboardResponse
        {
            TotalCases = allCases.Count,
            PendingCases = pendingCases,
            InProgressCases = inProgressCases,
            CompletedCases = completedCases,
            TotalUsers = totalUsers,
            ActiveUsers = activeUsers,
            TotalResources = allResources.Count
        };

        return Ok(response);
    }
}
