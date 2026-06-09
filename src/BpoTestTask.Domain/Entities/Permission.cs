using BpoTestTask.Domain.Common;

namespace BpoTestTask.Domain.Entities;

public class Permission : AuditableEntity
{
    public required string Code { get; set; }
    public required string Name { get; set; }

    public ICollection<UserPermission> UserPermissions { get; set; } = [];
}
