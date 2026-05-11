using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OnOffboardingApi.Core.Interfaces.Services;

namespace OnOffboardingApi.API.Middleware;

/// <summary>
/// After JWT validation, ensures a <see cref="Core.Domain.Entities.User"/> row exists and directory fields are current.
/// </summary>
public sealed class EntraUserProvisioningMiddleware
{
    public const string HttpContextItemKey = "__EntraUserProvisioned";

    private readonly RequestDelegate _next;

    public EntraUserProvisioningMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(
        HttpContext context,
        IUserService userService,
        IWebHostEnvironment env,
        ILogger<EntraUserProvisioningMiddleware> logger)
    {
        if (context.Items.ContainsKey(HttpContextItemKey))
        {
            await _next(context);
            return;
        }

        if (context.User.Identity?.IsAuthenticated == true)
        {
            if (env.IsDevelopment())
            {
                logger.LogInformation(
                    "Entra access token claims for {Method} {Path} ({Count} claims):",
                    context.Request.Method,
                    context.Request.Path.Value,
                    context.User.Claims.Count());

                foreach (var claim in context.User.Claims.OrderBy(c => c.Type, StringComparer.Ordinal))
                {
                    logger.LogInformation("  {ClaimType} = {Value}", claim.Type, claim.Value);
                }
            }

            // Do not use RequestAborted: Blazor navigation can cancel in-flight API calls and abort provisioning
            // mid–open-connection, surfacing as TaskCanceledException. Provisioning is short and idempotent.
            await userService.EnsureProvisionedFromEntraAsync(context.User, CancellationToken.None);
            context.Items[HttpContextItemKey] = true;
        }

        await _next(context);
    }
}
