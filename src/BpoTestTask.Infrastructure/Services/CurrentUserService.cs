using System.Security.Claims;
using BpoTestTask.Application.Common.Constants;
using BpoTestTask.Application.Common.Interfaces;
using Microsoft.AspNetCore.Http;

namespace BpoTestTask.Infrastructure.Services;

public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    private ClaimsPrincipal? User => httpContextAccessor.HttpContext?.User;

    public Guid? UserId
    {
        get
        {
            var value = User?.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(value, out var id) ? id : null;
        }
    }

    public string? Email => User?.FindFirstValue(ClaimTypes.Email);

    public string? Name => User?.FindFirstValue(ClaimTypes.Name);

    public string? Role => User?.FindFirstValue(ClaimTypes.Role);

    public IReadOnlyList<string> Permissions =>
        User?.FindAll(CustomClaimTypes.Permission).Select(x => x.Value).ToList() ?? [];

    public bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;
}
