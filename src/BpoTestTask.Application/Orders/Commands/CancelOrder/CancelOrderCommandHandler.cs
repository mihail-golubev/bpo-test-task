using AutoMapper;
using BpoTestTask.Application.Common.Exceptions;
using BpoTestTask.Application.Common.Interfaces;
using BpoTestTask.Application.Orders.Models;
using BpoTestTask.Domain.Enums;
using FluentValidation;
using MediatR;

namespace BpoTestTask.Application.Orders.Commands.CancelOrder;

public record CancelOrderCommand(Guid Id) : IRequest<OrderDto>;

public class CancelOrderCommandHandler(
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUser,
    IMapper mapper) : IRequestHandler<CancelOrderCommand, OrderDto>
{
    public async Task<OrderDto> Handle(CancelOrderCommand request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new UnauthorizedException("User is not authenticated.");

        var order = await unitOfWork.Orders.GetByIdForCustomerAsync(
            request.Id,
            currentUser.UserId.Value,
            cancellationToken);

        if (order is null)
            throw new NotFoundException("Order not found.");

        if (order.Status != OrderStatus.PendingPayment)
            throw new ValidationException("Only unpaid orders can be cancelled.");

        order.Cancel();
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return mapper.Map<OrderDto>(order);
    }
}
