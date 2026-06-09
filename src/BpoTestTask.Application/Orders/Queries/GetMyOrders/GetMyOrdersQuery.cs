using AutoMapper;
using BpoTestTask.Application.Common.Exceptions;
using BpoTestTask.Application.Common.Interfaces;
using BpoTestTask.Application.Orders.Models;
using MediatR;

namespace BpoTestTask.Application.Orders.Queries.GetMyOrders;

public record GetMyOrdersQuery : IRequest<IReadOnlyList<OrderDto>>;

public class GetMyOrdersQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser, IMapper mapper)
    : IRequestHandler<GetMyOrdersQuery, IReadOnlyList<OrderDto>>
{
    public async Task<IReadOnlyList<OrderDto>> Handle(
        GetMyOrdersQuery request,
        CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new UnauthorizedException("User is not authenticated.");

        var orders = await unitOfWork.Orders.GetByCustomerIdAsync(
            currentUser.UserId.Value,
            cancellationToken);

        return orders.Select(mapper.Map<OrderDto>).ToList();
    }
}
