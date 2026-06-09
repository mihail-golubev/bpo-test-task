using BpoTestTask.Domain.Entities;

namespace BpoTestTask.Application.Products.Models;

public record ProductDto(
    Guid Id,
    string Name,
    string? Description,
    decimal Price,
    bool IsAvailable);

public static class ProductMapping
{
    public static ProductDto ToDto(Product product) =>
        new(product.Id, product.Name, product.Description, product.Price, product.IsAvailable);
}
