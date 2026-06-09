using BpoTestTask.Application.Common.Interfaces;
using BpoTestTask.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BpoTestTask.Infrastructure.Persistence.Repositories;

public class OrderRepository(AppDbContext context) : IOrderRepository
{
    public async Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await context.Orders
            .Include(x => x.Items)
            .ThenInclude(x => x.Product)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<Order?> GetByIdForCustomerAsync(
        Guid id,
        Guid customerId,
        CancellationToken cancellationToken = default) =>
        await context.Orders
            .Include(x => x.Items)
            .ThenInclude(x => x.Product)
            .FirstOrDefaultAsync(x => x.Id == id && x.CustomerId == customerId, cancellationToken);

    public async Task<IReadOnlyList<Order>> GetByCustomerIdAsync(
        Guid customerId,
        CancellationToken cancellationToken = default) =>
        await context.Orders
            .Include(x => x.Items)
            .ThenInclude(x => x.Product)
            .Where(x => x.CustomerId == customerId)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);

    public void Add(Order order) => context.Orders.Add(order);
}
