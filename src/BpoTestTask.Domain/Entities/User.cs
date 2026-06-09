using BpoTestTask.Domain.Common;
using BpoTestTask.Domain.Enums;

namespace BpoTestTask.Domain.Entities;

public class User : SoftDeletableEntity
{
    public required string Email { get; set; }
    public required string PasswordHash { get; set; }
    public required string Name { get; set; }
    public string? LegalAddress { get; set; }
    public UserRole Role { get; set; }

    public ICollection<UserPermission> UserPermissions { get; set; } = [];
    public ICollection<Order> Orders { get; set; } = [];
}
