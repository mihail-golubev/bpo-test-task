using BpoTestTask.Domain.Entities;

namespace BpoTestTask.Application.Common.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(User user, IReadOnlyList<string> permissions);
}
