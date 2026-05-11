using System.Security.Claims;
using OnOffboardingApi.Core.Domain.Entities;
using OnOffboardingApi.Shared.DTOs.Requests;

namespace OnOffboardingApi.Core.Interfaces.Services;

// service for user stuff
public interface IUserService
{
    Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<User>> GetAllUsersAsync(CancellationToken cancellationToken = default);
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<User?> GetByEntraObjectIdAsync(string entraObjectId, CancellationToken cancellationToken = default);
    Task<User> CreateUserAsync(User user, CancellationToken cancellationToken = default);
    Task UpdateUserAsync(User user, CancellationToken cancellationToken = default);
    Task DeleteUserAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Creates or updates the user row from Entra claims (directory-owned fields only).</summary>
    Task EnsureProvisionedFromEntraAsync(ClaimsPrincipal principal, CancellationToken cancellationToken = default);

    /// <summary>Admin-only: app-owned profile fields (including first/last name). Email and roles still sync from Entra on login.</summary>
    Task UpdateAdminEditableFieldsAsync(int id, AdminUpdateUserRequest request, CancellationToken cancellationToken = default);

    /// <summary>Resource IDs the user still has active access to (offboarding case defaults).</summary>
    Task<List<int>> GetActiveResourceIdsForUserAsync(int userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Active users suitable as case employees: managers see same-department employees; admins see all employees
    /// or those matching <paramref name="departmentFilterForAdmin"/> when set.
    /// </summary>
    Task<List<User>> GetEmployeesForCaseSelectionAsync(
        int actingUserId,
        string? departmentFilterForAdmin,
        CancellationToken cancellationToken = default);

    /// <summary>Active users with the Admin role (for assigning a case admin).</summary>
    Task<List<User>> GetCaseAdminOptionsAsync(CancellationToken cancellationToken = default);
}
