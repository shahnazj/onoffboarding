using Microsoft.EntityFrameworkCore;
using OnOffboardingApi.Core.Domain.Entities;
using OnOffboardingApi.Infrastructure.Data.Configurations;
using OnOffboardingApi.Infrastructure.Data.Seed;

namespace OnOffboardingApi.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Case> Cases { get; set; }
        public DbSet<Resource> Resource { get; set; }
        public DbSet<CaseResource> CaseResources { get; set; }
        public DbSet<UserResource> UserResources { get; set; }
        public DbSet<AuditTrail> AuditTrail { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new UserConfiguration());
            modelBuilder.ApplyConfiguration(new CaseConfiguration());
            modelBuilder.ApplyConfiguration(new ResourceConfiguration());
            modelBuilder.ApplyConfiguration(new CaseResourceConfiguration());
            modelBuilder.ApplyConfiguration(new UserResourceConfiguration());
            modelBuilder.ApplyConfiguration(new AuditTrailConfiguration());

            ResourceSeeder.SeedResources(modelBuilder);
        }
    }
}
