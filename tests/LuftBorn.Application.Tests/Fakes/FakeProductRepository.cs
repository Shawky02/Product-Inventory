using LuftBorn.Application.Products.Abstractions;
using LuftBorn.Domain.Entities;

namespace LuftBorn.Application.Tests.Fakes;

public class FakeProductRepository : IProductRepository
{
    public List<Product> Products { get; } = new();

    public Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Product> active = Products.Where(product => product.IsActive).ToList();
        return Task.FromResult(active);
    }

    public Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = Products.FirstOrDefault(candidate => candidate.Id == id && candidate.IsActive);
        return Task.FromResult(product);
    }

    public Task<bool> ExistsWithNameAsync(string name, Guid? excludedProductId = null, CancellationToken cancellationToken = default)
    {
        var exists = Products.Any(product =>
            product.IsActive &&
            product.Id != excludedProductId &&
            string.Equals(product.Name, name.Trim(), StringComparison.OrdinalIgnoreCase));

        return Task.FromResult(exists);
    }

    public Task AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        if (product.Id == Guid.Empty)
        {
            product.Id = Guid.NewGuid();
        }

        Products.Add(product);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Product product, CancellationToken cancellationToken = default) => Task.CompletedTask;
}
