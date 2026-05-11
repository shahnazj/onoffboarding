using OnOffboardingApi.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace OnOffboardingApi.Infrastructure.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.HasKey(u => u.Id);

        builder.Property(u => u.EntraIdObjectId).IsRequired().HasMaxLength(50);
        builder.HasIndex(u => u.EntraIdObjectId).IsUnique().HasDatabaseName("IX_Users_EntraIdObjectId");

        builder.Property(u => u.Email).IsRequired().HasMaxLength(255);
        builder.HasIndex(u => u.Email).IsUnique().HasDatabaseName("IX_Users_Email");

        builder.Property(u => u.FirstName).IsRequired().HasMaxLength(100);
        builder.Property(u => u.LastName).IsRequired().HasMaxLength(100);
        builder.Property(u => u.JobTitle).HasMaxLength(256);
        builder.Property(u => u.MobilePhone).HasMaxLength(50);
        builder.Property(u => u.PersonalIdNumber).HasMaxLength(64);
        builder.Property(u => u.Role).IsRequired().HasMaxLength(50);
        builder.Property(u => u.Department).HasMaxLength(100);
        builder.Property(u => u.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(u => u.CreatedAt).IsRequired();

        builder.HasMany(u => u.CasesAsEmployee)
            .WithOne(c => c.Employee)
            .HasForeignKey(c => c.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(u => u.CasesAsManager)
            .WithOne(c => c.CreatedByManager)
            .HasForeignKey(c => c.CreatedByManagerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(u => u.ResourcesAssignedToMe)
            .WithOne(cr => cr.AssignedToAdmin)
            .HasForeignKey(cr => cr.AssignedToAdminId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(u => u.ResourcesCompletedByMe)
            .WithOne(cr => cr.CompletedByAdmin)
            .HasForeignKey(cr => cr.CompletedByAdminId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(u => u.AccessGrantedByMe)
            .WithOne(ur => ur.GrantedByAdmin)
            .HasForeignKey(ur => ur.GrantedByAdminId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(u => u.AccessRevokedByMe)
            .WithOne(ur => ur.RevokedByAdmin)
            .HasForeignKey(ur => ur.RevokedByAdminId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(u => u.UserResources)
            .WithOne(ur => ur.User)
            .HasForeignKey(ur => ur.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}