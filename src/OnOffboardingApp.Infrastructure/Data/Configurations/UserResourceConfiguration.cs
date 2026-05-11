using OnOffboardingApi.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace OnOffboardingApi.Infrastructure.Data.Configurations;

public class UserResourceConfiguration : IEntityTypeConfiguration<UserResource>
{
    public void Configure(EntityTypeBuilder<UserResource> builder)
    {
        builder.ToTable("UserResources");
        builder.HasKey(ur => ur.Id);

        builder.Property(ur => ur.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(ur => ur.Notes).HasMaxLength(500);
        builder.Property(ur => ur.GrantedAt).IsRequired();

        // Indexes
        builder.HasIndex(ur => new { ur.UserId, ur.ResourceId }).IsUnique()
            .HasDatabaseName("IX_UserResources_UserId_ResourceId");
        builder.HasIndex(ur => ur.ResourceId).HasDatabaseName("IX_UserResources_ResourceId");
        builder.HasIndex(ur => ur.IsActive).HasDatabaseName("IX_UserResources_IsActive");

        // Resource relationship
        builder.HasOne(ur => ur.Resource)
            .WithMany(r => r.UserResources)
            .HasForeignKey(ur => ur.ResourceId)
            .OnDelete(DeleteBehavior.Restrict);

        // Case relationships (no inverse navigation on Case)
        builder.HasOne(ur => ur.GrantedByCase)
            .WithMany()
            .HasForeignKey(ur => ur.GrantedByCaseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(ur => ur.RevokedByCase)
            .WithMany()
            .HasForeignKey(ur => ur.RevokedByCaseId)
            .OnDelete(DeleteBehavior.Restrict);

        // NOTE: User relationships (User, GrantedByAdmin, RevokedByAdmin) are configured
        // in UserConfiguration to avoid duplicate relationship definitions
    }
}
