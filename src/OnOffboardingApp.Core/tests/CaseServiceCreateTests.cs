using OnOffboardingApi.Core.Domain.Entities;
using OnOffboardingApi.Core.Exceptions;
using OnOffboardingApi.Core.Services;
using OnOffboardingApi.Shared.Enums;

namespace OnOffboardingApp.Core.Tests;

public class CaseServiceCreateTests
{
    [Fact]
    public async Task Offboarding_Requires_Linked_Employee()
    {
        var svc = BuildService(Array.Empty<User>(), Resources(1));
        var c = ValidCase(CaseType.Offboarding);
        c.EmployeeId = null;
        c.EmploymentEndDate = DateTime.Today;

        var ex = await Assert.ThrowsAsync<ValidationException>(() => svc.CreateCaseWithResourcesAsync(c, new[] { 1 }));
        Assert.Contains("Offboarding requires an employee", ex.Message);
    }

    [Fact]
    public async Task Offboarding_Requires_Employment_End_Date()
    {
        var svc = BuildService(
            new[] { User(1, "Manager", "IT"), User(2, "Employee", "IT") },
            Resources(1));
        var c = ValidCase(CaseType.Offboarding, managerId: 1, employeeId: 2);
        c.EmploymentEndDate = null;

        var ex = await Assert.ThrowsAsync<ValidationException>(() => svc.CreateCaseWithResourcesAsync(c, new[] { 1 }));
        Assert.Contains("Employment end date is required", ex.Message);
    }

    [Fact]
    public async Task Offboarding_Rejects_Inactive_Employee()
    {
        var svc = BuildService(
            new[] { User(1, "Manager", "IT"), User(2, "Employee", "IT", false) },
            Resources(1));
        var c = ValidCase(CaseType.Offboarding, managerId: 1, employeeId: 2);

        var ex = await Assert.ThrowsAsync<ValidationException>(() => svc.CreateCaseWithResourcesAsync(c, new[] { 1 }));
        Assert.Contains("Selected employee is not active", ex.Message);
    }

    [Fact]
    public async Task Offboarding_Rejects_Non_Employee_Target()
    {
        var svc = BuildService(
            new[] { User(1, "Manager", "IT"), User(2, "Manager", "IT") },
            Resources(1));
        var c = ValidCase(CaseType.Offboarding, managerId: 1, employeeId: 2);

        var ex = await Assert.ThrowsAsync<ValidationException>(() => svc.CreateCaseWithResourcesAsync(c, new[] { 1 }));
        Assert.Contains("Selected user is not an employee", ex.Message);
    }

    [Fact]
    public async Task Manager_Cannot_Offboard_Employee_From_Other_Department()
    {
        var svc = BuildService(
            new[] { User(1, "Manager", "IT"), User(2, "Employee", "Finance") },
            Resources(1));
        var c = ValidCase(CaseType.Offboarding, managerId: 1, employeeId: 2);

        var ex = await Assert.ThrowsAsync<ValidationException>(() => svc.CreateCaseWithResourcesAsync(c, new[] { 1 }));
        Assert.Contains("not in your department", ex.Message);
    }

    [Fact]
    public async Task Manager_Without_Department_Cannot_Link_Employee()
    {
        var svc = BuildService(
            new[] { User(1, "Manager", null), User(2, "Employee", "IT") },
            Resources(1));
        var c = ValidCase(CaseType.Onboarding, managerId: 1, employeeId: 2);

        var ex = await Assert.ThrowsAsync<ValidationException>(() => svc.CreateCaseWithResourcesAsync(c, new[] { 1 }));
        Assert.Contains("profile has no department", ex.Message);
    }

    [Fact]
    public async Task Admin_Defaults_AssignedCaseAdmin_To_Creator_When_Missing()
    {
        var caseRepo = new FakeCaseRepository();
        var svc = BuildService(
            new[] { User(1, "Admin", "HQ"), User(2, "Employee", "IT") },
            Resources(1),
            caseRepo: caseRepo);
        var c = ValidCase(CaseType.Onboarding, managerId: 1, employeeId: 2);
        c.AssignedCaseAdminId = null;

        var saved = await svc.CreateCaseWithResourcesAsync(c, new[] { 1 });

        Assert.Equal(1, saved.AssignedCaseAdminId);
        Assert.Equal(1, caseRepo.LastAddedCase?.AssignedCaseAdminId);
    }

    [Fact]
    public async Task Onboarding_Requires_At_Least_One_Resource()
    {
        var svc = BuildService(
            new[] { User(1, "Admin", "HQ"), User(2, "Employee", "IT") },
            Resources(1));
        var c = ValidCase(CaseType.Onboarding, managerId: 1, employeeId: 2);

        var ex = await Assert.ThrowsAsync<ValidationException>(() => svc.CreateCaseWithResourcesAsync(c, Array.Empty<int>()));
        Assert.Contains("Select at least one resource", ex.Message);
    }

    private static CaseService BuildService(
        IEnumerable<User> users,
        IEnumerable<Resource> resources,
        FakeCaseRepository? caseRepo = null)
        => new(
            caseRepo ?? new FakeCaseRepository(),
            new FakeCaseResourceRepository(),
            new FakeResourceRepository(resources),
            new FakeUserRepository(users),
            new FakeUserResourceRepository());

    private static Case ValidCase(CaseType type, int managerId = 1, int? employeeId = 2)
        => new()
        {
            CaseType = type,
            Status = CaseStatus.Pending,
            EmployeeId = employeeId,
            CreatedByManagerId = managerId,
            AssignedCaseAdminId = 1,
            EmployeeFirstName = "Emp",
            EmployeeLastName = "User",
            EmployeeEmail = "emp@example.com",
            EmployeePersonalIdNumber = "P-1",
            Department = "IT",
            EmployeeCompany = Company.Financia,
            EmployeeJobTitle = "Engineer",
            StartDate = DateTime.Today,
            EmploymentEndDate = type == CaseType.Offboarding ? DateTime.Today : null
        };

    private static User User(int id, string role, string? dept, bool active = true)
        => new()
        {
            Id = id,
            Role = role,
            Department = dept,
            IsActive = active,
            Email = $"u{id}@example.com",
            EntraIdObjectId = $"oid-{id}",
            FirstName = $"F{id}",
            LastName = $"L{id}",
            CreatedAt = DateTime.UtcNow
        };

    private static IEnumerable<Resource> Resources(params int[] ids) =>
        ids.Select(id => new Resource { Id = id, Name = $"R{id}", IsActive = true, CreatedAt = DateTime.UtcNow });
}
