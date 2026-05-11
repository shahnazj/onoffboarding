using OnOffboardingApi.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace OnOffboardingApi.Infrastructure.Data.Configurations;

public class CaseConfiguration : IEntityTypeConfiguration<Case>
{
    public void Configure(EntityTypeBuilder<Case> builder)
    {
        builder.ToTable("Cases");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.CaseType).IsRequired().HasMaxLength(20).HasConversion<string>();
        builder.Property(c => c.Status).IsRequired().HasMaxLength(20).HasConversion<string>();
        builder.Property(c => c.EmployeeCompany).IsRequired().HasMaxLength(50).HasConversion<string>();

        builder.Property(c => c.EmployeeFirstName).IsRequired().HasMaxLength(100);
        builder.Property(c => c.EmployeeLastName).IsRequired().HasMaxLength(100);
        builder.Property(c => c.EmployeePersonalIdNumber).IsRequired().HasMaxLength(13);
        builder.Property(c => c.EmployeeEmail).IsRequired().HasMaxLength(255);
        builder.Property(c => c.EmployeeMobileNumber).HasMaxLength(20);

        builder.Property(c => c.Department).IsRequired().HasMaxLength(100);
        builder.Property(c => c.EmployeeJobTitle).IsRequired().HasMaxLength(100);
        builder.Property(c => c.AdminNotes).HasMaxLength(4000);
        builder.Property(c => c.CreatedAt).IsRequired();

        builder.HasIndex(c => c.EmployeeId).HasDatabaseName("IX_Cases_EmployeeId");
        builder.HasIndex(c => c.CreatedByManagerId).HasDatabaseName("IX_Cases_CreatedByManagerId");
        builder.HasIndex(c => c.LastModifiedByAdminId).HasDatabaseName("IX_Cases_LastModifiedByAdminId");
        builder.HasIndex(c => c.AssignedCaseAdminId).HasDatabaseName("IX_Cases_AssignedCaseAdminId");
        builder.HasIndex(c => c.Status).HasDatabaseName("IX_Cases_Status");
        builder.HasIndex(c => new { c.CaseType, c.Status }).HasDatabaseName("IX_Cases_CaseType_Status");

        builder.HasOne(c => c.AssignedCaseAdmin)
            .WithMany()
            .HasForeignKey(c => c.AssignedCaseAdminId)
            .OnDelete(DeleteBehavior.Restrict);

        // Relationship to track which admin last modified case
        builder.HasOne(c => c.LastModifiedByAdmin)
            .WithMany()
            .HasForeignKey(c => c.LastModifiedByAdminId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(c => c.CaseResources)
            .WithOne(cr => cr.Case)
            .HasForeignKey(cr => cr.CaseId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}