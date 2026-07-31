using LuftBorn.Application.Products.Abstractions;
using LuftBorn.Domain.Entities;

namespace LuftBorn.Application.Tests.Fakes;

public class FakeCategoryRepository : ICategoryRepository
{
    public List<Category> Categories { get; } = new();

    public Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Category> active = Categories.Where(category => category.IsActive).ToList();
        return Task.FromResult(active);
    }

    public Task<Category?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        var category = Categories.FirstOrDefault(candidate =>
            string.Equals(candidate.Name, name, StringComparison.OrdinalIgnoreCase));

        return Task.FromResult(category);
    }

    public Task<Category> AddAsync(Category category, CancellationToken cancellationToken = default)
    {
        if (category.Id == Guid.Empty)
        {
            category.Id = Guid.NewGuid();
        }

        Categories.Add(category);
        return Task.FromResult(category);
    }
}
