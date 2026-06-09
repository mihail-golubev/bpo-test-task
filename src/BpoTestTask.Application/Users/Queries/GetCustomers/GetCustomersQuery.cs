using AutoMapper;
using BpoTestTask.Application.Common.Interfaces;
using BpoTestTask.Application.Users.Models;
using MediatR;

namespace BpoTestTask.Application.Users.Queries.GetCustomers;

public record GetCustomersQuery : IRequest<IReadOnlyList<CustomerDto>>;

public class GetCustomersQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<GetCustomersQuery, IReadOnlyList<CustomerDto>>
{
    public async Task<IReadOnlyList<CustomerDto>> Handle(
        GetCustomersQuery request,
        CancellationToken cancellationToken)
    {
        var customers = await unitOfWork.Users.GetCustomersAsync(cancellationToken);
        return customers.Select(mapper.Map<CustomerDto>).ToList();
    }
}
