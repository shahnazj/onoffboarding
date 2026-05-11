using OnOffboardingApi.Core.Domain.Entities;
using OnOffboardingApi.Core.Exceptions;
using OnOffboardingApi.Core.Services;
using OnOffboardingApi.Shared.Enums;

namespace OnOffboardingApp.Core.Tests;

public class CaseResourceServiceBehaviorTests
{
    [Fact]
    public async Task Completing_Offboarding_Checklist_Does_Not_Deactivate_User()
    {
        var userRepo = new FakeUserRepository(new[] { User(2, "Employee", "IT") });
        var parentCase = CaseEntity(CaseType.Offboarding, employeeId: 2);
        var row = Row(parentCase.Id, resourceId: 11, CaseResourceStatus.Pending, parentCase);
        var caseRepo = new FakeCaseRepository(new[] { parentCase });
        var rowRepo = new FakeCaseResourceRepository(new[] { row });
        var userResourceRepo = new FakeUserResourceRepository(new[]
        {
            new UserResource { UserId = 2, ResourceId = 11, IsActive = true, GrantedAt = DateTime.UtcNow }
        });

        var svc = new CaseResourceService(
            rowRepo,
            caseRepo,
            new FakeResourceRepository(new[] { new Resource { Id = 11, Name = "VPN", IsActive = true, CreatedAt = DateTime.UtcNow } }),
            userRepo,
            userResourceRepo);

        await svc.UpdateCaseResourceAsync(new CaseResource { Id = row.Id, Status = CaseResourceStatus.Revoked }, actingUserId: 99);

        Assert.Equal(CaseStatus.Completed, parentCase.Status);
        Assert.Equal(0, userRepo.UpdateCallCount);
    }

    [Fact]
    public async Task Offboarding_Revoked_Status_Revokes_UserResource_Grant()
    {
        var parentCase = CaseEntity(CaseType.Offboarding, employeeId: 2);
        var row = Row(parentCase.Id, resourceId: 7, CaseResourceStatus.Pending, parentCase);
        var grant = new UserResource { UserId = 2, ResourceId = 7, IsActive = true, GrantedAt = DateTime.UtcNow };
        var userResourceRepo = new FakeUserResourceRepository(new[] { grant });

        var svc = new CaseResourceService(
            new FakeCaseResourceRepository(new[] { row }),
            new FakeCaseRepository(new[] { parentCase }),
            new FakeResourceRepository(new[] { new Resource { Id = 7, Name = "Slack", IsActive = true, CreatedAt = DateTime.UtcNow } }),
            new FakeUserRepository(new[] { User(2, "Employee", "IT") }),
            userResourceRepo);

        await svc.UpdateCaseResourceAsync(new CaseResource { Id = row.Id, Status = CaseResourceStatus.Revoked }, actingUserId: 42);

        Assert.False(grant.IsActive);
        Assert.Equal(parentCase.Id, grant.RevokedByCaseId);
        Assert.Equal(42, grant.RevokedByAdminId);
        Assert.Equal(1, userResourceRepo.UpdateCallCount);
    }

    [Fact]
    public async Task Onboarding_Granted_Status_Creates_UserResource_Grant_When_Missing()
    {
        var parentCase = CaseEntity(CaseType.Onboarding, employeeId: 2);
        var row = Row(parentCase.Id, resourceId: 9, CaseResourceStatus.Pending, parentCase);
        var userResourceRepo = new FakeUserResourceRepository();

        var svc = new CaseResourceService(
            new FakeCaseResourceRepository(new[] { row }),
            new FakeCaseRepository(new[] { parentCase }),
            new FakeResourceRepository(new[] { new Resource { Id = 9, Name = "Jira", IsActive = true, CreatedAt = DateTime.UtcNow } }),
            new FakeUserRepository(new[] { User(2, "Employee", "IT") }),
            userResourceRepo);

        await svc.UpdateCaseResourceAsync(new CaseResource { Id = row.Id, Status = CaseResourceStatus.Granted }, actingUserId: 5);

        Assert.Equal(1, userResourceRepo.AddCallCount);
        Assert.Equal(2, userResourceRepo.LastAdded?.UserId);
        Assert.Equal(9, userResourceRepo.LastAdded?.ResourceId);
    }

    [Fact]
    public async Task Closed_Row_Cannot_Be_Modified()
    {
        var parentCase = CaseEntity(CaseType.Onboarding, employeeId: 2);
        var closedRow = Row(parentCase.Id, resourceId: 9, CaseResourceStatus.Granted, parentCase);
        var svc = new CaseResourceService(
            new FakeCaseResourceRepository(new[] { closedRow }),
            new FakeCaseRepository(new[] { parentCase }),
            new FakeResourceRepository(new[] { new Resource { Id = 9, Name = "Jira", IsActive = true, CreatedAt = DateTime.UtcNow } }),
            new FakeUserRepository(new[] { User(2, "Employee", "IT") }),
            new FakeUserResourceRepository());

        var ex = await Assert.ThrowsAsync<ValidationException>(() =>
            svc.UpdateCaseResourceAsync(new CaseResource { Id = closedRow.Id, Status = CaseResourceStatus.InProgress }, actingUserId: 5));

        Assert.Contains("closed", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    private static Case CaseEntity(CaseType type, int employeeId) =>
        new()
        {
            Id = 101,
            CaseType = type,
            Status = CaseStatus.Pending,
            EmployeeId = employeeId,
            CreatedByManagerId = 1,
            AssignedCaseAdminId = 1,
            EmployeeFirstName = "E",
            EmployeeLastName = "U",
            EmployeeEmail = "e@example.com",
            EmployeePersonalIdNumber = "P-1",
            Department = "IT",
            EmployeeCompany = Company.Financia,
            EmployeeJobTitle = "Engineer",
            StartDate = DateTime.Today,
            EmploymentEndDate = type == CaseType.Offboarding ? DateTime.Today : null,
            CreatedAt = DateTime.UtcNow
        };

    private static CaseResource Row(int caseId, int resourceId, CaseResourceStatus status, Case parentCase) =>
        new()
        {
            Id = 501,
            CaseId = caseId,
            ResourceId = resourceId,
            Status = status,
            CreatedAt = DateTime.UtcNow,
            Case = parentCase
        };

    private static User User(int id, string role, string? dept) =>
        new()
        {
            Id = id,
            Role = role,
            Department = dept,
            IsActive = true,
            Email = $"u{id}@example.com",
            EntraIdObjectId = $"oid-{id}",
            FirstName = "F",
            LastName = "L",
            CreatedAt = DateTime.UtcNow
        };
}
