using BpoTestTask.Application.Common.Interfaces;
using BpoTestTask.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BpoTestTask.Infrastructure.Persistence.Repositories;

public class ProductRepository(AppDbContext context) : IProductRepository
{
    public async Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await context.Products.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Product>> GetAvailableAsync(CancellationToken cancellationToken = default) =>
        await context.Products
            .Where(x => x.IsAvailable)
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await context.Products
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);

    public void Add(Product product) => context.Products.Add(product);

    public void Update(Product product) => context.Products.Update(product);

    public void Remove(Product product) => context.Products.Remove(product);
}
