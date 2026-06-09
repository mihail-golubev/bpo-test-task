using BpoTestTask.Domain.Constants;
using FluentValidation;
using FluentValidation.Results;

namespace BpoTestTask.Application.Users;

internal static class CustomerPermissionRules
{
    public static IReadOnlyList<string> ResolvePermissions(IReadOnlyList<string>? requestedPermissions)
    {
        if (requestedPermissions is null || requestedPermissions.Count == 0)
            return PermissionCodes.DefaultCustomer.ToList();

        var invalidCodes = requestedPermissions
            .Except(PermissionCodes.AssignableToCustomer)
            .ToList();

        if (invalidCodes.Count > 0)
        {
            throw new ValidationException([
                new ValidationFailure(
                    "Permissions",
                    $"Invalid or not assignable permissions: {string.Join(", ", invalidCodes)}")
            ]);
        }

        return requestedPermissions.Distinct().ToList();
    }
}
