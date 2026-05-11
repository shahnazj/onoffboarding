using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Web;
using OnOffboardingApi.API.Mappings;
using OnOffboardingApi.API.Middleware;
using OnOffboardingApi.Core.Interfaces.Services;
using OnOffboardingApi.Core.Services;
using OnOffboardingApi.Infrastructure.Data;
using OnOffboardingApi.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

// database + repositories (from infrastructure)
builder.Services.AddInfrastructure(builder.Configuration);

// core services (case, user, resource, and case resource business logic)
builder.Services.AddScoped<ICaseService, CaseService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IResourceService, ResourceService>();
builder.Services.AddScoped<ICaseResourceService, CaseResourceService>();

// controllers so our API endpoints work
builder.Services.AddControllers();

// AutoMapper so we can map between entities and DTOs (v16+ needs a config delegate before assemblies)
builder.Services.AddAutoMapper(_ => { }, typeof(CaseMappingProfile).Assembly);

// OpenAPI/Swagger
builder.Services.AddOpenApi();

// Microsoft Entra ID (Azure AD) — validates access tokens issued for this API
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApi(builder.Configuration.GetSection("AzureAd"));

builder.Services.AddAuthorization(options =>
{
    // Single app roles (Entra app role "Value" must match exactly)
    options.AddPolicy("Employee", policy => policy.RequireRole("Employee"));
    options.AddPolicy("Manager", policy => policy.RequireRole("Manager"));
    options.AddPolicy("Admin", policy => policy.RequireRole("Admin"));

    // Combined roles (RequireRole with multiple values = user needs any one of them)
    options.AddPolicy("AnyRole", policy => policy.RequireRole("Employee", "Manager", "Admin"));
    options.AddPolicy("ManagerOrAdmin", policy => policy.RequireRole("Manager", "Admin"));
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
});

// CORS so the blazor client can call the API
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.Migrate();
}

// our custom middleware that catches exceptions and returns proper HTTP responses
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// enable CORS
app.UseCors("AllowAll");

// authentication and authorization middleware
// these need to be before MapControllers
app.UseAuthentication();
app.UseMiddleware<EntraUserProvisioningMiddleware>();
app.UseAuthorization();

// map the controllers so the routes actually work
app.MapControllers();

app.Run();
