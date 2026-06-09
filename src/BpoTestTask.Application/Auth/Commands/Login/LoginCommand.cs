using BpoTestTask.Application.Auth.Models;
using MediatR;

namespace BpoTestTask.Application.Auth.Commands.Login;

public record LoginCommand(string Email, string Password) : IRequest<LoginResponse>;
