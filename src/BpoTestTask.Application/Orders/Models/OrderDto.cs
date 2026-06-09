using BpoTestTask.Domain.Entities;
using BpoTestTask.Domain.Enums;

namespace BpoTestTask.Application.Orders.Models;

public record OrderItemDto(
    Guid Id,
    Guid ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal TotalPrice);

public record OrderDto(
    Guid Id,
    OrderStatus Status,
    decimal TotalAmount,
    DateTime CreatedAt,
    IReadOnlyList<OrderItemDto> Items);

public static class OrderMapping
{
    public static OrderDto ToDto(Order order) =>
        new(
            order.Id,
            order.Status,
            order.TotalAmount,
            order.CreatedAt,
            order.Items
                .Select(item => new OrderItemDto(
                    item.Id,
                    item.ProductId,
                    item.Product.Name,
                    item.Quantity,
                    item.UnitPrice,
                    item.Quantity * item.UnitPrice))
                .ToList());
}
