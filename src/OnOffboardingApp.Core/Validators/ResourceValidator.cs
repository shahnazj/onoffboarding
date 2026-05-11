using OnOffboardingApi.Core.Domain.Entities;
using OnOffboardingApi.Core.Exceptions;

namespace OnOffboardingApi.Core.Validators;

// validates a resource
public static class ResourceValidator
{
    public static void Validate(Resource resource)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(resource.Name))
            errors.Add("Resource name is required");

        if (errors.Count > 0)
            throw new ValidationException(errors);
    }
}
