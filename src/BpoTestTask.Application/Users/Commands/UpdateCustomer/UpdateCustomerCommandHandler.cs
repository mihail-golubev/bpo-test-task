using AutoMapper;
using BpoTestTask.Application.Common.Exceptions;
using BpoTestTask.Application.Common.Interfaces;
using BpoTestTask.Application.Users.Models;
using BpoTestTask.Domain.Entities;
using BpoTestTask.Domain.Enums;
using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace BpoTestTask.Application.Users.Commands.UpdateCustomer;

public record UpdateCustomerCommand(
    Guid Id,
    string Name,
    string LegalAddress,
    IReadOnlyList<string> Permissions) : IRequest<CustomerDto>;

public class UpdateCustomerCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateCustomerCommand, CustomerDto>
{
    public async Task<CustomerDto> Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
    {
        var user = await unitOfWork.Users.GetByIdAsync(request.Id, cancellationToken);

        if (user is null || user.Role != UserRole.Customer)
            throw new NotFoundException("Customer not found.");

        var permissionCodes = CustomerPermissionRules.ResolvePermissions(request.Permissions);
        var permissions = await unitOfWork.Permissions.GetByCodesAsync(permissionCodes, cancellationToken);

        if (permissions.Count != permissionCodes.Count)
        {
            throw new ValidationException([
                new ValidationFailure("Permissions", "One or more permissions were not found.")
            ]);
        }

        user.Name = request.Name.Trim();
        user.LegalAddress = request.LegalAddress.Trim();
        user.UserPermissions.Clear();

        foreach (var permission in permissions)
        {
            user.UserPermissions.Add(new UserPermission
            {
                UserId = user.Id,
                PermissionId = permission.Id,
                Permission = permission
            });
        }

        unitOfWork.Users.Update(user);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return mapper.Map<CustomerDto>(user);
    }
}
