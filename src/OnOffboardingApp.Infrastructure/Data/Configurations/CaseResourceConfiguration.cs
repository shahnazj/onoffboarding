using OnOffboardingApi.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace OnOffboardingApi.Infrastructure.Data.Configurations;

public class CaseResourceConfiguration : IEntityTypeConfiguration<CaseResource>
{
    public void Configure(EntityTypeBuilder<CaseResource> builder)
    {
        builder.ToTable("CaseResources");
        builder.HasKey(cr => cr.Id);

        builder.Property(cr => cr.Status).IsRequired().HasMaxLength(20).HasConversion<string>();
        builder.Property(cr => cr.Notes).HasMaxLength(1000);
        builder.Property(cr => cr.CreatedAt).IsRequired();

        // Indexes
        builder.HasIndex(cr => new { cr.CaseId, cr.ResourceId }).IsUnique()
            .HasDatabaseName("IX_CaseResources_CaseId_ResourceId");
        builder.HasIndex(cr => cr.ResourceId).HasDatabaseName("IX_CaseResources_ResourceId");
        builder.HasIndex(cr => cr.Status).HasDatabaseName("IX_CaseResources_Status");

        // Relationship to Resource
        builder.HasOne(cr => cr.Resource)
            .WithMany(r => r.CaseResources)
            .HasForeignKey(cr => cr.ResourceId)
            .OnDelete(DeleteBehavior.Restrict);

        // Relationship to Case (defined here, not in CaseConfiguration)
        builder.HasOne(cr => cr.Case)
            .WithMany(c => c.CaseResources)
            .HasForeignKey(cr => cr.CaseId)
            .OnDelete(DeleteBehavior.Cascade);

        // Note: User relationships (AssignedToAdmin, CompletedByAdmin) are configured in UserConfiguration
    }
}