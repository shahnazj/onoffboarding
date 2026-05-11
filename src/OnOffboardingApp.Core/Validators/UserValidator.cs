using OnOffboardingApi.Core.Domain.Entities;
using OnOffboardingApi.Core.Exceptions;

namespace OnOffboardingApi.Core.Validators;

// validates a user
public static class UserValidator
{
    public static void Validate(User user)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(user.Email))
            errors.Add("Email is required");

        if (string.IsNullOrWhiteSpace(user.FirstName))
            errors.Add("First name is required");

        if (string.IsNullOrWhiteSpace(user.LastName))
            errors.Add("Last name is required");

        if (string.IsNullOrWhiteSpace(user.Role))
            errors.Add("Role is required");

        if (errors.Count > 0)
            throw new ValidationException(errors);
    }
}
