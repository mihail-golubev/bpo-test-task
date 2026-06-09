using BpoTestTask.Application.Common.Interfaces;
using BpoTestTask.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BpoTestTask.Infrastructure.Persistence.Repositories;

public class PermissionRepository(AppDbContext context) : IPermissionRepository
{
    public async Task<IReadOnlyList<Permission>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await context.Permissions
            .OrderBy(x => x.Code)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Permission>> GetByCodesAsync(
        IEnumerable<string> codes,
        CancellationToken cancellationToken = default)
    {
        var codeList = codes.ToList();
        return await context.Permissions
            .Where(x => codeList.Contains(x.Code))
            .ToListAsync(cancellationToken);
    }
}
