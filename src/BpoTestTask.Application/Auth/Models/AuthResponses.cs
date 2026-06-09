namespace BpoTestTask.Application.Auth.Models;

public record LoginResponse(
    string AccessToken,
    string Email,
    string Name,
    string Role,
    IReadOnlyList<string> Permissions);

public record CurrentUserResponse(
    Guid UserId,
    string Email,
    string Name,
    string Role,
    IReadOnlyList<string> Permissions);
