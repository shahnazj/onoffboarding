using System.Security.Claims;
using OnOffboardingApi.Core.Interfaces.Services;

namespace OnOffboardingApi.API.Authorization;

/// <summary>Resolves the app user id from Entra object id (oid) on the token.</summary>
public static class EntraUserResolver
{
    public static string? GetObjectId(ClaimsPrincipal user) =>
        user.FindFirst("oid")?.Value
        ?? user.FindFirst("http://schemas.microsoft.com/identity/claims/objectidentifier")?.Value;

    public static async Task<int?> TryGetUserIdAsync(
        ClaimsPrincipal user,
        IUserService userService,
        CancellationToken cancellationToken = default)
    {
        var oid = GetObjectId(user);
        if (string.IsNullOrEmpty(oid))
            return null;
        var u = await userService.GetByEntraObjectIdAsync(oid, cancellationToken);
        return u?.Id;
    }
}
