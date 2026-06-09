using AutoMapper;
using BpoTestTask.Application.Common.Exceptions;
using BpoTestTask.Application.Common.Interfaces;
using BpoTestTask.Application.Orders.Models;
using MediatR;

namespace BpoTestTask.Application.Orders.Queries.GetOrderById;

public record GetOrderByIdQuery(Guid Id) : IRequest<OrderDto>;

public class GetOrderByIdQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser, IMapper mapper)
    : IRequestHandler<GetOrderByIdQuery, OrderDto>
{
    public async Task<OrderDto> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new UnauthorizedException("User is not authenticated.");

        var order = await unitOfWork.Orders.GetByIdForCustomerAsync(
            request.Id,
            currentUser.UserId.Value,
            cancellationToken);

        if (order is null)
            throw new NotFoundException("Order not found.");

        return mapper.Map<OrderDto>(order);
    }
}
