namespace BpoTestTask.Application.Common.Interfaces;

public interface ICurrentUserService
{
    Guid? UserId { get; }
    string? Email { get; }
    string? Name { get; }
    string? Role { get; }
    IReadOnlyList<string> Permissions { get; }
    bool IsAuthenticated { get; }
}
