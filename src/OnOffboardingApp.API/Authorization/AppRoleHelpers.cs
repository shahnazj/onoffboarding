using System.Security.Claims;

namespace OnOffboardingApi.API.Authorization;

/// <summary>
/// Entra access tokens often emit app roles as <c>roles</c> claims; <see cref="ClaimsPrincipal.IsInRole"/> may not match.
/// </summary>
public static class AppRoleHelpers
{
    public static bool IsInAppRole(ClaimsPrincipal user, string role)
    {
        if (user.IsInRole(role))
            return true;

        foreach (var c in user.Claims)
        {
            if (!IsRoleClaimType(c.Type))
                continue;
            if (string.Equals(c.Value, role, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }

    /// <summary>
    /// Admin-only operators (no Manager app role) are scoped to cases where they are the assigned case admin.
    /// Users with both Admin and Manager keep manager-wide access.
    /// </summary>
    public static bool IsCaseAdminScopedOperator(ClaimsPrincipal user) =>
        IsInAppRole(user, "Admin") && !IsInAppRole(user, "Manager");

    /// <summary>Employee portal only: Employee role without Manager or Admin.</summary>
    public static bool IsEmployeePortalOnly(ClaimsPrincipal user) =>
        IsInAppRole(user, "Employee")
        && !IsInAppRole(user, "Manager")
        && !IsInAppRole(user, "Admin");

    /// <summary>Manager portal only: Manager without Admin (scoped to own cases and department).</summary>
    public static bool IsManagerPortalOnly(ClaimsPrincipal user) =>
        IsInAppRole(user, "Manager") && !IsInAppRole(user, "Admin");

    private static bool IsRoleClaimType(string type)
    {
        if (string.Equals(type, "roles", StringComparison.OrdinalIgnoreCase))
            return true;
        if (string.Equals(type, ClaimTypes.Role, StringComparison.OrdinalIgnoreCase))
            return true;
        if (type.EndsWith("/role", StringComparison.OrdinalIgnoreCase))
            return true;
        return false;
    }
}
