using LuftBorn.Application.Products.Abstractions;
using LuftBorn.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LuftBorn.Infrastructure.Persistence.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly ApplicationDbContext _dbContext;

    public CategoryRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Categories
            .AsNoTracking()
            .OrderBy(category => category.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<Category?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        var normalizedName = name.Trim();

        // Ignore the soft-delete filter so a previously deleted category can be
        // found and reactivated instead of colliding with the unique name index.
        // The Name column uses a case-insensitive collation, so casing is ignored.
        return await _dbContext.Categories
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(category => category.Name == normalizedName, cancellationToken);
    }

    public async Task<Category> AddAsync(Category category, CancellationToken cancellationToken = default)
    {
        await _dbContext.Categories.AddAsync(category, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return category;
    }
}
