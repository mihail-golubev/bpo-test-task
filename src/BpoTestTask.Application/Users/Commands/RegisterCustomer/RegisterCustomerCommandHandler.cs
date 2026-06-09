using AutoMapper;
using BpoTestTask.Application.Common.Exceptions;
using BpoTestTask.Application.Common.Helpers;
using BpoTestTask.Application.Common.Interfaces;
using BpoTestTask.Application.Users.Models;
using BpoTestTask.Domain.Entities;
using BpoTestTask.Domain.Enums;
using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace BpoTestTask.Application.Users.Commands.RegisterCustomer;

public record RegisterCustomerCommand(
    string Email,
    string Name,
    string LegalAddress,
    IReadOnlyList<string>? Permissions) : IRequest<CustomerDto>;

public class RegisterCustomerCommandHandler(
    IUnitOfWork unitOfWork,
    IPasswordHasher<User> passwordHasher,
    IEmailService emailService,
    IMapper mapper) : IRequestHandler<RegisterCustomerCommand, CustomerDto>
{
    public async Task<CustomerDto> Handle(RegisterCustomerCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        if (await unitOfWork.Users.GetByEmailAsync(email, cancellationToken) is not null)
            throw new ConflictException("User with this email already exists.");

        var permissionCodes = CustomerPermissionRules.ResolvePermissions(request.Permissions);
        var permissions = await unitOfWork.Permissions.GetByCodesAsync(permissionCodes, cancellationToken);

        if (permissions.Count != permissionCodes.Count)
        {
            throw new ValidationException([
                new ValidationFailure("Permissions", "One or more permissions were not found.")
            ]);
        }

        var plainPassword = PasswordGenerator.Generate();

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = email,
            Name = request.Name.Trim(),
            LegalAddress = request.LegalAddress.Trim(),
            Role = UserRole.Customer,
            PasswordHash = passwordHasher.HashPassword(null!, plainPassword)
        };

        foreach (var permission in permissions)
        {
            user.UserPermissions.Add(new UserPermission
            {
                UserId = user.Id,
                PermissionId = permission.Id
            });
        }

        unitOfWork.Users.Add(user);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        await emailService.SendCredentialsAsync(email, plainPassword, cancellationToken);

        var created = await unitOfWork.Users.GetByIdAsync(user.Id, cancellationToken);
        return mapper.Map<CustomerDto>(created!);
    }
}
