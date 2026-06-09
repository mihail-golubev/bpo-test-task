using AutoMapper;
using BpoTestTask.Application.Common.Exceptions;
using BpoTestTask.Application.Common.Interfaces;
using BpoTestTask.Application.Orders.Models;
using BpoTestTask.Domain.Entities;
using BpoTestTask.Domain.Enums;
using FluentValidation;
using MediatR;

namespace BpoTestTask.Application.Orders.Commands.CreateOrder;

public record CreateOrderItemDto(Guid ProductId, int Quantity);

public record CreateOrderCommand(IReadOnlyList<CreateOrderItemDto> Items) : IRequest<OrderDto>;

public class CreateOrderCommandHandler(
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUser,
    IMapper mapper) : IRequestHandler<CreateOrderCommand, OrderDto>
{
    public async Task<OrderDto> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new UnauthorizedException("User is not authenticated.");

        var groupedItems = request.Items
            .GroupBy(x => x.ProductId)
            .Select(g => new { ProductId = g.Key, Quantity = g.Sum(x => x.Quantity) })
            .ToList();

        var orderItems = new List<OrderItem>();
        decimal totalAmount = 0;

        foreach (var item in groupedItems)
        {
            var product = await unitOfWork.Products.GetByIdAsync(item.ProductId, cancellationToken);

            if (product is null || !product.IsAvailable)
                throw new ValidationException($"Product '{item.ProductId}' is not available.");

            var orderItem = new OrderItem
            {
                Id = Guid.NewGuid(),
                ProductId = product.Id,
                Product = product,
                Quantity = item.Quantity,
                UnitPrice = product.Price
            };

            totalAmount += orderItem.Quantity * orderItem.UnitPrice;
            orderItems.Add(orderItem);
        }

        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerId = currentUser.UserId.Value,
            Status = OrderStatus.PendingPayment,
            TotalAmount = totalAmount,
            Items = orderItems
        };

        foreach (var orderItem in orderItems)
            orderItem.OrderId = order.Id;

        unitOfWork.Orders.Add(order);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var created = await unitOfWork.Orders.GetByIdForCustomerAsync(
            order.Id,
            currentUser.UserId.Value,
            cancellationToken);

        return mapper.Map<OrderDto>(created!);
    }
}
