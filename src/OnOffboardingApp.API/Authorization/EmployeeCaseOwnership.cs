using OnOffboardingApi.Core.Domain.Entities;

namespace OnOffboardingApi.API.Authorization;

/// <summary>Determines whether a user row matches the employee on a case.</summary>
public static class EmployeeCaseOwnership
{
    public static bool Matches(Case caseEntity, User actor)
    {
        if (caseEntity == null || actor == null)
            return false;

        if (caseEntity.EmployeeId.HasValue && caseEntity.EmployeeId.Value == actor.Id)
            return true;

        var caseEmail = NormalizeEmail(caseEntity.EmployeeEmail);
        var userEmail = NormalizeEmail(actor.Email);
        return caseEmail != null && userEmail != null
                               && string.Equals(caseEmail, userEmail, StringComparison.Ordinal);
    }

    private static string? NormalizeEmail(string? email) =>
        string.IsNullOrWhiteSpace(email) ? null : email.Trim().ToLowerInvariant();
}
