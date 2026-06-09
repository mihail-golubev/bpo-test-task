using BpoTestTask.Application.Common.Exceptions;
using BpoTestTask.Application.Common.Interfaces;
using BpoTestTask.Domain.Enums;
using MediatR;

namespace BpoTestTask.Application.Users.Commands.DeleteCustomer;

public record DeleteCustomerCommand(Guid Id) : IRequest;

public class DeleteCustomerCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<DeleteCustomerCommand>
{
    public async Task Handle(DeleteCustomerCommand request, CancellationToken cancellationToken)
    {
        var user = await unitOfWork.Users.GetByIdAsync(request.Id, cancellationToken);

        if (user is null || user.Role != UserRole.Customer)
            throw new NotFoundException("Customer not found.");

        unitOfWork.Users.Remove(user);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
