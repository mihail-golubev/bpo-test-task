using BpoTestTask.Application.Common.Interfaces;
using BpoTestTask.Domain.Entities;
using BpoTestTask.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace BpoTestTask.Infrastructure.Persistence.Repositories;

public class UserRepository(AppDbContext context) : IUserRepository
{
    public async Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await context.Users
            .Include(x => x.UserPermissions)
            .ThenInclude(x => x.Permission)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default) =>
        await context.Users
            .Include(x => x.UserPermissions)
            .ThenInclude(x => x.Permission)
            .FirstOrDefaultAsync(x => x.Email == email, cancellationToken);

    public async Task<IReadOnlyList<User>> GetCustomersAsync(CancellationToken cancellationToken = default) =>
        await context.Users
            .Include(x => x.UserPermissions)
            .ThenInclude(x => x.Permission)
            .Where(x => x.Role == UserRole.Customer)
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);

    public void Add(User user) => context.Users.Add(user);

    public void Update(User user) => context.Users.Update(user);

    public void Remove(User user) => context.Users.Remove(user);
}
