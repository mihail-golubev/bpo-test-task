using BpoTestTask.Application.Auth.Models;
using BpoTestTask.Application.Common.Interfaces;
using MediatR;

namespace BpoTestTask.Application.Auth.Queries.GetCurrentUser;

public record GetCurrentUserQuery : IRequest<CurrentUserResponse>;

public class GetCurrentUserQueryHandler(ICurrentUserService currentUser) : IRequestHandler<GetCurrentUserQuery, CurrentUserResponse>
{
    public Task<CurrentUserResponse> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        if (!currentUser.IsAuthenticated || currentUser.UserId is null)
            throw new Common.Exceptions.UnauthorizedException("User is not authenticated.");

        var response = new CurrentUserResponse(
            currentUser.UserId.Value,
            currentUser.Email ?? string.Empty,
            currentUser.Name ?? string.Empty,
            currentUser.Role ?? string.Empty,
            currentUser.Permissions);

        return Task.FromResult(response);
    }
}
