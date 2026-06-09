using BpoTestTask.Application.Auth.Models;
using BpoTestTask.Application.Common.Exceptions;
using BpoTestTask.Application.Common.Interfaces;
using BpoTestTask.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace BpoTestTask.Application.Auth.Commands.Login;

public class LoginCommandHandler(
    IUnitOfWork unitOfWork,
    IPasswordHasher<User> passwordHasher,
    IJwtTokenService jwtTokenService) : IRequestHandler<LoginCommand, LoginResponse>
{
    public async Task<LoginResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await unitOfWork.Users.GetByEmailAsync(request.Email, cancellationToken);

        if (user is null ||
            passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password) ==
            PasswordVerificationResult.Failed)
        {
            throw new UnauthorizedException("Invalid email or password.");
        }

        var permissions = user.UserPermissions
            .Select(x => x.Permission.Code)
            .ToList();

        var token = jwtTokenService.GenerateToken(user, permissions);

        return new LoginResponse(
            token,
            user.Email,
            user.Name,
            user.Role.ToString(),
            permissions);
    }
}
