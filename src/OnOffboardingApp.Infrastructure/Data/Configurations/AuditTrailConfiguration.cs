using OnOffboardingApi.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace OnOffboardingApi.Infrastructure.Data.Configurations;

public class AuditTrailConfiguration : IEntityTypeConfiguration<AuditTrail>
{
    public void Configure(EntityTypeBuilder<AuditTrail> builder)
    {
        builder.ToTable("AuditTrail");
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Action).IsRequired().HasMaxLength(100);
        builder.Property(a => a.EntityType).IsRequired().HasMaxLength(50);
        builder.Property(a => a.OldValue).HasMaxLength(4000);
        builder.Property(a => a.NewValue).HasMaxLength(4000);
        builder.Property(a => a.IpAddress).HasMaxLength(45);
        builder.Property(a => a.UserAgent).HasMaxLength(500);
        builder.Property(a => a.Timestamp).IsRequired();

        builder.HasIndex(a => a.UserId).HasDatabaseName("IX_AuditTrail_UserId");
        builder.HasIndex(a => new { a.EntityType, a.EntityId })
            .HasDatabaseName("IX_AuditTrail_EntityType_EntityId");
        builder.HasIndex(a => a.Timestamp).IsDescending()
            .HasDatabaseName("IX_AuditTrail_Timestamp");
        builder.HasIndex(a => a.Action).HasDatabaseName("IX_AuditTrail_Action");

        builder.HasOne(a => a.User)
            .WithMany(u => u.AuditTrails)
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}