using OnOffboardingApi.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace OnOffboardingApi.Infrastructure.Data.Configurations;

public class ResourceConfiguration : IEntityTypeConfiguration<Resource>
{
    public void Configure(EntityTypeBuilder<Resource> builder)
    {
        builder.ToTable("Resources");
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Name).IsRequired().HasMaxLength(100);
        builder.HasIndex(r => r.Name).IsUnique().HasDatabaseName("IX_Resources_Name");

        builder.Property(r => r.Description).HasMaxLength(500);
        builder.Property(r => r.Category).HasMaxLength(50);
        builder.Property(r => r.SetupInstructions).HasMaxLength(4000);
        builder.Property(r => r.RequiresAdminSetup).IsRequired().HasDefaultValue(true);
        builder.Property(r => r.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(r => r.DisplayOrder).IsRequired();
        builder.Property(r => r.CreatedAt).IsRequired();

        builder.HasIndex(r => new { r.IsActive, r.DisplayOrder })
            .HasDatabaseName("IX_Resources_IsActive_DisplayOrder");
    }
}