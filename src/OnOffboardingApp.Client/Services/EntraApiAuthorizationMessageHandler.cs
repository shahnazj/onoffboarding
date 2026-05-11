using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;

namespace OnOffboardingApp.Client.Services;

/// <summary>
/// Attaches the Entra access token to outgoing calls to the OnOffboarding API (different origin than the Blazor host).
/// </summary>
public class EntraApiAuthorizationMessageHandler : AuthorizationMessageHandler
{
    public EntraApiAuthorizationMessageHandler(
        IAccessTokenProvider tokenProvider,
        NavigationManager navigation,
        IConfiguration configuration)
        : base(tokenProvider, navigation)
    {
        var api = configuration["ApiBaseUrl"]?.Trim().TrimEnd('/') ?? "http://localhost:5238";
        var scope = configuration["AzureAd:ApiScope"];
        if (string.IsNullOrWhiteSpace(scope))
        {
            throw new InvalidOperationException("Set AzureAd:ApiScope in wwwroot/appsettings.json (see ENTRA-ID-SETUP.md).");
        }

        ConfigureHandler(new[] { api }, new[] { scope });
    }
}
