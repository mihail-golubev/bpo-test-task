using BpoTestTask.Domain.Common;

namespace BpoTestTask.Domain.Entities;

public class Product : SoftDeletableEntity
{
    public required string Name { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public bool IsAvailable { get; set; } = true;

    public ICollection<OrderItem> OrderItems { get; set; } = [];
}
