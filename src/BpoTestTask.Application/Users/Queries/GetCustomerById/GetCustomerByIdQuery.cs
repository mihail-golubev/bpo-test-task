using AutoMapper;
using BpoTestTask.Application.Common.Exceptions;
using BpoTestTask.Application.Common.Interfaces;
using BpoTestTask.Application.Users.Models;
using BpoTestTask.Domain.Enums;
using MediatR;

namespace BpoTestTask.Application.Users.Queries.GetCustomerById;

public record GetCustomerByIdQuery(Guid Id) : IRequest<CustomerDto>;

public class GetCustomerByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<GetCustomerByIdQuery, CustomerDto>
{
    public async Task<CustomerDto> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await unitOfWork.Users.GetByIdAsync(request.Id, cancellationToken);

        if (user is null || user.Role != UserRole.Customer)
            throw new NotFoundException("Customer not found.");

        return mapper.Map<CustomerDto>(user);
    }
}
