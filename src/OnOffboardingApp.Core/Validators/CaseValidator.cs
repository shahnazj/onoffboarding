using OnOffboardingApi.Core.Domain.Entities;
using OnOffboardingApi.Core.Exceptions;
using OnOffboardingApi.Shared.Enums;

namespace OnOffboardingApi.Core.Validators;

// validates a case before we save it
public static class CaseValidator
{
    public static void Validate(Case caseEntity)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(caseEntity.EmployeeFirstName))
            errors.Add("Employee first name is required");

        if (string.IsNullOrWhiteSpace(caseEntity.EmployeeLastName))
            errors.Add("Employee last name is required");

        if (string.IsNullOrWhiteSpace(caseEntity.EmployeeEmail))
            errors.Add("Employee email is required");

        if (caseEntity.CaseType != CaseType.Offboarding &&
            (!caseEntity.EmployeeId.HasValue || caseEntity.EmployeeId.Value <= 0) &&
            string.IsNullOrWhiteSpace(caseEntity.EmployeePersonalIdNumber))
            errors.Add("Employee personal ID number is required for onboarding when no employee user is linked");

        if (string.IsNullOrWhiteSpace(caseEntity.Department))
            errors.Add("Department is required");

        if (caseEntity.CreatedByManagerId <= 0)
            errors.Add("Created by manager is required");

        if (caseEntity.StartDate == default)
            errors.Add("Start date is required");

        if (errors.Count > 0)
            throw new ValidationException(errors);
    }

    /// <summary>Validates resource count rules after distinct resource IDs are resolved.</summary>
    public static void ValidateResourceCountForCreate(CaseType caseType, int distinctResourceCount)
    {
        if (caseType == CaseType.Onboarding && distinctResourceCount < 1)
            throw new ValidationException("Select at least one resource for onboarding.");

        if (caseType == CaseType.Offboarding && distinctResourceCount < 1)
            throw new ValidationException("At least one resource is required for offboarding (select resources or ensure the employee has active grants).");
    }
}
