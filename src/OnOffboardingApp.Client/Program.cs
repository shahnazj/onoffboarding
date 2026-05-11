using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.Configuration;
using MudBlazor.Services;
using OnOffboardingApp.Client;
using OnOffboardingApp.Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: false);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var apiBaseUrl = builder.Configuration["ApiBaseUrl"]?.Trim().TrimEnd('/') ?? "http://localhost:5238";
var apiBaseUri = new Uri(apiBaseUrl + "/");

builder.Services.AddMsalAuthentication(options =>
{
    var azure = builder.Configuration.GetSection("AzureAd");
    options.ProviderOptions.Authentication.ClientId = azure["ClientId"] ?? "";
    options.ProviderOptions.Authentication.Authority = azure["Authority"] ?? "";
    options.ProviderOptions.Authentication.ValidateAuthority = true;

    var scope = azure["ApiScope"];
    if (!string.IsNullOrWhiteSpace(scope))
    {
        options.ProviderOptions.DefaultAccessTokenScopes.Add(scope);
    }

    // Entra ID app roles for the API resource use the "roles" claim on the access token
    options.UserOptions.RoleClaim = "roles";
}).AddAccountClaimsPrincipalFactory<EntraApiRoleClaimsPrincipalFactory>();

builder.Services.AddAuthorizationCore();

builder.Services.AddScoped<EntraApiAuthorizationMessageHandler>();

builder.Services.AddHttpClient("ApiAuth", client => client.BaseAddress = apiBaseUri)
    .AddHttpMessageHandler<EntraApiAuthorizationMessageHandler>();

builder.Services.AddScoped<OnboardingApiClient>();
builder.Services.AddMudServices();

await builder.Build().RunAsync();
