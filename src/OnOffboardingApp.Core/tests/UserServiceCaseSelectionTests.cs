using OnOffboardingApi.Core.Domain.Entities;
using OnOffboardingApi.Core.Exceptions;
using OnOffboardingApi.Core.Services;

namespace OnOffboardingApp.Core.Tests;

public class UserServiceCaseSelectionTests
{
    [Fact]
    public async Task Admin_Sees_All_Active_Employees_Sorted()
    {
        var svc = BuildService(new[]
        {
            User(1, "Admin", "HQ", true, "Alice", "Admin"),
            User(2, "Employee", "A", true, "Carl", "Zulu"),
            User(3, "Employee", "B", true, "Amy", "Bravo"),
            User(4, "Employee", "A", false, "Ian", "Inactive"),
            User(5, "Manager", "A", true, "M", "Boss"),
        });

        var result = await svc.GetEmployeesForCaseSelectionAsync(1, null);

        Assert.Equal(new[] { 3, 2 }, result.Select(x => x.Id));
    }

    [Fact]
    public async Task Admin_Filtered_Department_Only()
    {
        var svc = BuildService(new[]
        {
            User(1, "Admin", "HQ", true),
            User(2, "Employee", "Finance", true),
            User(3, "Employee", "IT", true),
        });

        var result = await svc.GetEmployeesForCaseSelectionAsync(1, "finance");

        Assert.Single(result);
        Assert.Equal(2, result[0].Id);
    }

    [Fact]
    public async Task Admin_Filter_Trimmed_And_Case_Insensitive()
    {
        var svc = BuildService(new[]
        {
            User(1, "Admin", "HQ", true),
            User(2, "Employee", " Finance ", true),
            User(3, "Employee", "IT", true),
        });

        var result = await svc.GetEmployeesForCaseSelectionAsync(1, "  FINANCE ");

        Assert.Single(result);
        Assert.Equal(2, result[0].Id);
    }

    [Fact]
    public async Task Manager_Sees_Only_Same_Department_Employees()
    {
        var svc = BuildService(new[]
        {
            User(1, "Manager", "IT", true),
            User(2, "Employee", "IT", true),
            User(3, "Employee", "Finance", true),
        });

        var result = await svc.GetEmployeesForCaseSelectionAsync(1, null);

        Assert.Single(result);
        Assert.Equal(2, result[0].Id);
    }

    [Fact]
    public async Task Manager_With_No_Department_Gets_Empty()
    {
        var svc = BuildService(new[]
        {
            User(1, "Manager", null, true),
            User(2, "Employee", "IT", true),
        });

        var result = await svc.GetEmployeesForCaseSelectionAsync(1, null);

        Assert.Empty(result);
    }

    [Fact]
    public async Task Manager_Department_Compare_Is_Trimmed_And_Case_Insensitive()
    {
        var svc = BuildService(new[]
        {
            User(1, "Manager", " IT ", true),
            User(2, "Employee", "it", true),
            User(3, "Employee", "finance", true),
        });

        var result = await svc.GetEmployeesForCaseSelectionAsync(1, null);

        Assert.Single(result);
        Assert.Equal(2, result[0].Id);
    }

    [Fact]
    public async Task Non_Manager_Non_Admin_Gets_Empty()
    {
        var svc = BuildService(new[]
        {
            User(1, "Employee", "IT", true),
            User(2, "Employee", "IT", true),
        });

        var result = await svc.GetEmployeesForCaseSelectionAsync(1, null);

        Assert.Empty(result);
    }

    [Fact]
    public async Task Excludes_Inactive_Users()
    {
        var svc = BuildService(new[]
        {
            User(1, "Admin", "HQ", true),
            User(2, "Employee", "IT", false),
            User(3, "Employee", "IT", true),
        });

        var result = await svc.GetEmployeesForCaseSelectionAsync(1, null);

        Assert.Single(result);
        Assert.Equal(3, result[0].Id);
    }

    [Fact]
    public async Task Excludes_Users_Without_Employee_Role()
    {
        var svc = BuildService(new[]
        {
            User(1, "Admin", "HQ", true),
            User(2, "Manager", "IT", true),
            User(3, "Admin", "IT", true),
        });

        var result = await svc.GetEmployeesForCaseSelectionAsync(1, null);

        Assert.Empty(result);
    }

    [Fact]
    public async Task Missing_Actor_Throws_NotFound()
    {
        var svc = BuildService(new[] { User(2, "Employee", "IT", true) });

        await Assert.ThrowsAsync<NotFoundException>(() => svc.GetEmployeesForCaseSelectionAsync(999, null));
    }

    private static UserService BuildService(IEnumerable<User> users)
        => new(new FakeUserRepository(users), new FakeUserResourceRepository());

    private static User User(
        int id,
        string role,
        string? department,
        bool isActive,
        string firstName = "First",
        string lastName = "Last")
        => new()
        {
            Id = id,
            Role = role,
            Department = department,
            IsActive = isActive,
            Email = $"u{id}@example.com",
            EntraIdObjectId = $"oid-{id}",
            FirstName = firstName,
            LastName = lastName,
            CreatedAt = DateTime.UtcNow
        };
}
