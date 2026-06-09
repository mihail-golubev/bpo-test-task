using BpoTestTask.Application.Common.Interfaces;

namespace BpoTestTask.Infrastructure.Persistence;

public class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    private IUserRepository? _users;
    private IPermissionRepository? _permissions;
    private IProductRepository? _products;
    private IOrderRepository? _orders;

    public IUserRepository Users => _users ??= new Repositories.UserRepository(context);
    public IPermissionRepository Permissions => _permissions ??= new Repositories.PermissionRepository(context);
    public IProductRepository Products => _products ??= new Repositories.ProductRepository(context);
    public IOrderRepository Orders => _orders ??= new Repositories.OrderRepository(context);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        context.SaveChangesAsync(cancellationToken);
}
