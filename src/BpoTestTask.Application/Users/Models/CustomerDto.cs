using BpoTestTask.Domain.Entities;

namespace BpoTestTask.Application.Users.Models;

public record CustomerDto(
    Guid Id,
    string Email,
    string Name,
    string? LegalAddress,
    IReadOnlyList<string> Permissions);

public static class CustomerMapping
{
    public static CustomerDto ToDto(User user) =>
        new(
            user.Id,
            user.Email,
            user.Name,
            user.LegalAddress,
            user.UserPermissions.Select(x => x.Permission.Code).OrderBy(x => x).ToList());
}
