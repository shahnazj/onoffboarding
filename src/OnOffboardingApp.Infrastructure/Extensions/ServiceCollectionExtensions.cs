using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OnOffboardingApi.Core.Interfaces.Repositories;
using OnOffboardingApi.Infrastructure.Data;
using OnOffboardingApi.Infrastructure.Repositories;

namespace OnOffboardingApi.Infrastructure.Extensions;

// add all the infrastructure stuff to the app (db + repositories)
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // register the db context (pool + timeouts help Azure SQL under latency / bursts / serverless wake-up)
        var rawConnectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is not configured.");
        var sqlBuilder = new SqlConnectionStringBuilder(rawConnectionString);
        if (sqlBuilder.ConnectTimeout < 90)
            sqlBuilder.ConnectTimeout = 90;
        if (sqlBuilder.MaxPoolSize < 200)
            sqlBuilder.MaxPoolSize = 200;
        var connectionString = sqlBuilder.ConnectionString;

        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseSqlServer(
                connectionString,
                b =>
                {
                    b.MigrationsAssembly("OnOffboardingApi.Infrastructure");
                    b.CommandTimeout(120);
                    b.EnableRetryOnFailure(
                        maxRetryCount: 6,
                        maxRetryDelay: TimeSpan.FromSeconds(60),
                        errorNumbersToAdd:
                        [
                            // Azure SQL / transient client connectivity (see Azure SQL transient fault handling)
                            40613, 40197, 40501, 10928, 10929, 10053, 10054, 10060,
                        ]);
                });
        });

        // register the repositories so the api can use them
        services.AddScoped<ICaseRepository, CaseRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IResourceRepository, ResourceRepository>();
        services.AddScoped<ICaseResourceRepository, CaseResourceRepository>();
        services.AddScoped<IUserResourceRepository, UserResourceRepository>();

        return services;
    }
}
