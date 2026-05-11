using System.Security.Claims;
using OnOffboardingApi.Core.Domain.Entities;
using OnOffboardingApi.Core.Exceptions;
using OnOffboardingApi.Shared.DTOs.Requests;
using OnOffboardingApi.Core.Interfaces.Repositories;
using OnOffboardingApi.Core.Interfaces.Services;
using OnOffboardingApi.Core.Validators;

namespace OnOffboardingApi.Core.Services;

// does the business logic for users
public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IUserResourceRepository _userResourceRepository;

    public UserService(IUserRepository userRepository, IUserResourceRepository userResourceRepository)
    {
        _userRepository = userRepository;
        _userResourceRepository = userResourceRepository;
    }

    public async Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _userRepository.GetByIdAsync(id, cancellationToken);
    }

    public async Task<List<User>> GetAllUsersAsync(CancellationToken cancellationToken = default)
    {
        return await _userRepository.GetAllAsync(cancellationToken);
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _userRepository.GetByEmailAsync(email, cancellationToken);
    }

    public async Task<User?> GetByEntraObjectIdAsync(string entraObjectId, CancellationToken cancellationToken = default)
    {
        return await _userRepository.GetByEntraObjectIdAsync(entraObjectId, cancellationToken);
    }

    public async Task<User> CreateUserAsync(User user, CancellationToken cancellationToken = default)
    {
        UserValidator.Validate(user);

        user.CreatedAt = DateTime.UtcNow;

        return await _userRepository.AddAsync(user, cancellationToken);
    }

    public async Task UpdateUserAsync(User user, CancellationToken cancellationToken = default)
    {
        UserValidator.Validate(user);

        var existing = await _userRepository.GetByIdAsync(user.Id, cancellationToken);
        if (existing == null)
            throw new NotFoundException("User not found with id " + user.Id);

        user.UpdatedAt = DateTime.UtcNow;
        await _userRepository.UpdateAsync(user, cancellationToken);
    }

    public async Task DeleteUserAsync(int id, CancellationToken cancellationToken = default)
    {
        var existing = await _userRepository.GetByIdAsync(id, cancellationToken);
        if (existing == null)
            throw new NotFoundException("User not found with id " + id);

        await _userRepository.DeleteAsync(id, cancellationToken);
    }

    public async Task EnsureProvisionedFromEntraAsync(ClaimsPrincipal principal, CancellationToken cancellationToken = default)
    {
        var oid = FindClaim(principal, "oid", "http://schemas.microsoft.com/identity/claims/objectidentifier");
        if (string.IsNullOrWhiteSpace(oid))
            return;

        // Access tokens for APIs often omit profile claims unless optional claims are configured in Entra.
        var email = FindClaim(principal,
            "preferred_username",
            ClaimTypes.Email,
            "email",
            "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress",
            "upn",
            "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/upn",
            "unique_name");

        if (string.IsNullOrWhiteSpace(email))
        {
            // Stable synthetic address so JIT can still create a row (unique with IX_Users_Email).
            email = $"{oid.Trim().ToLowerInvariant()}@users.entra.local";
        }
        else
        {
            email = email.Trim();
        }

        var roles = principal.FindAll("roles").Select(c => c.Value)
            .Concat(principal.FindAll(ClaimTypes.Role).Select(c => c.Value))
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        var roleSnapshot = roles.Count > 0 ? string.Join(", ", roles) : string.Empty;

        var existing = await _userRepository.GetByEntraObjectIdAsync(oid, cancellationToken);
        if (existing == null)
        {
            var (firstName, lastName) = ResolveNamesFromClaims(principal, email);
            var user = new User
            {
                EntraIdObjectId = oid,
                Email = email,
                FirstName = firstName,
                LastName = lastName,
                Role = roleSnapshot,
                Department = null,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
            };
            await _userRepository.AddAsync(user, cancellationToken);
            return;
        }

        existing.Email = email;
        // FirstName / LastName: keep DB values for existing users so admin edits are not overwritten each login.
        existing.Role = roleSnapshot;
        existing.UpdatedAt = DateTime.UtcNow;
        await _userRepository.UpdateAsync(existing, cancellationToken);
    }

    public async Task UpdateAdminEditableFieldsAsync(int id, AdminUpdateUserRequest request, CancellationToken cancellationToken = default)
    {
        var existing = await _userRepository.GetByIdAsync(id, cancellationToken);
        if (existing == null)
            throw new NotFoundException("User not found with id " + id);

        if (string.IsNullOrWhiteSpace(request.FirstName))
            throw new ValidationException("First name is required.");
        if (string.IsNullOrWhiteSpace(request.LastName))
            throw new ValidationException("Last name is required.");

        existing.FirstName = request.FirstName.Trim();
        existing.LastName = request.LastName.Trim();
        existing.Department = string.IsNullOrWhiteSpace(request.Department) ? null : request.Department.Trim();
        existing.IsActive = request.IsActive;
        existing.JobTitle = NormalizeAdminOptional(request.JobTitle);
        existing.MobilePhone = NormalizeAdminOptional(request.MobilePhone);
        existing.PersonalIdNumber = NormalizeAdminOptional(request.PersonalIdNumber);
        existing.UpdatedAt = DateTime.UtcNow;

        UserValidator.Validate(existing);
        await _userRepository.UpdateAsync(existing, cancellationToken);
    }

    private static string? NormalizeAdminOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    public async Task<List<int>> GetActiveResourceIdsForUserAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await _userResourceRepository.GetActiveResourceIdsByUserIdAsync(userId, cancellationToken);
    }

    public async Task<List<User>> GetEmployeesForCaseSelectionAsync(
        int actingUserId,
        string? departmentFilterForAdmin,
        CancellationToken cancellationToken = default)
    {
        var actor = await _userRepository.GetByIdAsync(actingUserId, cancellationToken);
        if (actor == null)
            throw new NotFoundException("User not found with id " + actingUserId);

        var all = await _userRepository.GetAllAsync(cancellationToken);

        if (IsAdminRole(actor.Role))
        {
            var filter = NormalizeDepartment(departmentFilterForAdmin);
            return all
                .Where(u => u.IsActive && HasEmployeeRole(u.Role) &&
                            (filter == null || DepartmentEquals(u.Department, filter)))
                .OrderBy(u => u.LastName, StringComparer.OrdinalIgnoreCase)
                .ThenBy(u => u.FirstName, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        if (!HasManagerRole(actor.Role))
            return new List<User>();

        var managerDept = NormalizeDepartment(actor.Department);
        if (managerDept == null)
            return new List<User>();

        return all
            .Where(u => u.IsActive && HasEmployeeRole(u.Role) && DepartmentEquals(u.Department, managerDept))
            .OrderBy(u => u.LastName, StringComparer.OrdinalIgnoreCase)
            .ThenBy(u => u.FirstName, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static bool IsAdminRole(string? role) =>
        RoleParts(role).Any(p => p.Equals("Admin", StringComparison.OrdinalIgnoreCase));

    private static bool HasManagerRole(string? role) =>
        RoleParts(role).Any(p => p.Equals("Manager", StringComparison.OrdinalIgnoreCase));

    private static bool HasEmployeeRole(string? role) =>
        RoleParts(role).Any(p => p.Equals("Employee", StringComparison.OrdinalIgnoreCase));

    private static IEnumerable<string> RoleParts(string? role) =>
        (role ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    private static string? NormalizeDepartment(string? d) =>
        string.IsNullOrWhiteSpace(d) ? null : d.Trim();

    private static bool DepartmentEquals(string? a, string? b) =>
        string.Equals(NormalizeDepartment(a), NormalizeDepartment(b), StringComparison.OrdinalIgnoreCase);

    public async Task<List<User>> GetCaseAdminOptionsAsync(CancellationToken cancellationToken = default)
    {
        var all = await _userRepository.GetAllAsync(cancellationToken);
        return all
            .Where(u => u.IsActive && IsAdminRole(u.Role))
            .OrderBy(u => u.LastName, StringComparer.OrdinalIgnoreCase)
            .ThenBy(u => u.FirstName, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static string? FindClaim(ClaimsPrincipal principal, params string[] types)
    {
        foreach (var t in types)
        {
            var c = principal.FindFirst(t);
            if (c != null && !string.IsNullOrWhiteSpace(c.Value))
                return c.Value;
        }

        return null;
    }

    /// <summary>
    /// Prefer Entra <c>given_name</c> / <c>family_name</c> (configure optional claims on the API app registration).
    /// Falls back to splitting <c>name</c> or the email local part.
    /// </summary>
    private static (string FirstName, string LastName) ResolveNamesFromClaims(ClaimsPrincipal principal, string email)
    {
        var gn = FindClaim(principal,
            "given_name",
            "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/givenname");
        var fn = FindClaim(principal,
            "family_name",
            "surname",
            "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/surname");

        if (!string.IsNullOrWhiteSpace(gn) && !string.IsNullOrWhiteSpace(fn))
            return (gn.Trim(), fn.Trim());

        if (!string.IsNullOrWhiteSpace(gn))
            return (gn.Trim(), "-");

        if (!string.IsNullOrWhiteSpace(fn))
            return ("-", fn.Trim());

        var displayName = FindClaim(principal, "name")?.Trim();
        var fallback = string.IsNullOrEmpty(displayName)
            ? (email.Contains('@', StringComparison.Ordinal) ? email.Split('@')[0] : email)
            : displayName;

        return SplitDisplayName(fallback ?? "");
    }

    private static (string FirstName, string LastName) SplitDisplayName(string displayName)
    {
        displayName = displayName.Trim();
        if (string.IsNullOrEmpty(displayName))
            return ("Unknown", "-");

        var space = displayName.IndexOf(' ', StringComparison.Ordinal);
        if (space <= 0)
            return (displayName, "-");

        return (displayName[..space].Trim(), displayName[(space + 1)..].Trim());
    }
}
