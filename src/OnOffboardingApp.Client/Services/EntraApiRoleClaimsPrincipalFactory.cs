using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication.Internal;

namespace OnOffboardingApp.Client.Services;

/// <summary>
/// App roles assigned on the API registration appear in the <strong>access token</strong> for the API scope,
/// not in the ID token. Blazor's default principal is built from the ID token, so <see cref="AuthorizeAttribute"/>
/// role checks fail unless we copy <c>roles</c> from that access token into the user's <see cref="ClaimsIdentity"/>.
/// </summary>
public sealed class EntraApiRoleClaimsPrincipalFactory : AccountClaimsPrincipalFactory<RemoteUserAccount>
{
    private readonly IConfiguration _configuration;
    private const string RolesClaimType = "roles";

    public EntraApiRoleClaimsPrincipalFactory(
        IAccessTokenProviderAccessor accessor,
        IConfiguration configuration)
        : base(accessor)
    {
        _configuration = configuration;
    }

    public override async ValueTask<ClaimsPrincipal> CreateUserAsync(
        RemoteUserAccount account,
        RemoteAuthenticationUserOptions options)
    {
        var user = await base.CreateUserAsync(account, options);

        if (user.Identity is not ClaimsIdentity identity || !identity.IsAuthenticated)
            return user;

        var apiScope = _configuration["AzureAd:ApiScope"]?.Trim();
        if (string.IsNullOrEmpty(apiScope))
            return user;

        var tokenResult = await TokenProvider.RequestAccessToken(
            new AccessTokenRequestOptions { Scopes = [apiScope] });

        if (tokenResult.Status != AccessTokenResultStatus.Success
            || !tokenResult.TryGetToken(out var accessToken))
            return user;

        foreach (var role in ParseRolesFromJwt(accessToken.Value))
            AddRoleClaim(identity, role);

        // Entra sometimes maps app roles only to ClaimTypes.Role (long URI), not a JSON "roles" array — mirror into "roles" for UserOptions.RoleClaim.
        foreach (var c in identity.FindAll(ClaimTypes.Role))
            AddRoleClaim(identity, c.Value);

        return user;
    }

    private static void AddRoleClaim(ClaimsIdentity identity, string role)
    {
        if (string.IsNullOrWhiteSpace(role))
            return;
        if (identity.HasClaim(RolesClaimType, role))
            return;
        identity.AddClaim(new Claim(RolesClaimType, role));
    }

    private static IEnumerable<string> ParseRolesFromJwt(string jwt)
    {
        var parts = jwt.Split('.');
        if (parts.Length < 2)
            yield break;

        var payload = parts[1];
        switch (payload.Length % 4)
        {
            case 2:
                payload += "==";
                break;
            case 3:
                payload += "=";
                break;
        }

        payload = payload.Replace('-', '+').Replace('_', '/');

        byte[] jsonBytes;
        try
        {
            jsonBytes = Convert.FromBase64String(payload);
        }
        catch
        {
            yield break;
        }

        using var doc = JsonDocument.Parse(Encoding.UTF8.GetString(jsonBytes));
        if (!doc.RootElement.TryGetProperty("roles", out var rolesElement))
            yield break;

        if (rolesElement.ValueKind == JsonValueKind.Array)
        {
            foreach (var r in rolesElement.EnumerateArray())
            {
                if (r.ValueKind == JsonValueKind.String)
                {
                    var s = r.GetString();
                    if (!string.IsNullOrEmpty(s))
                        yield return s;
                }
            }
        }
        else if (rolesElement.ValueKind == JsonValueKind.String)
        {
            var s = rolesElement.GetString();
            if (!string.IsNullOrEmpty(s))
                yield return s;
        }
    }
}
