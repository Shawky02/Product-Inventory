using LuftBorn.Application.Common.Exceptions;
using LuftBorn.Application.Products.Abstractions;
using LuftBorn.Application.Products.Dtos;
using LuftBorn.Application.Products.Mapping;
using LuftBorn.Domain.Entities;

namespace LuftBorn.Application.Products.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;

    public ProductService(IProductRepository productRepository, ICategoryRepository categoryRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<IReadOnlyList<ProductResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var products = await _productRepository.GetAllAsync(cancellationToken);
        return products.Select(product => product.ToResponse()).ToList();
    }

    public async Task<IReadOnlyList<string>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        var categories = await _categoryRepository.GetAllAsync(cancellationToken);
        return categories.Select(category => category.Name).ToList();
    }

    public async Task<ProductResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await GetExistingProductAsync(id, cancellationToken);
        return product.ToResponse();
    }

    public async Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken = default)
    {
        await EnsureNameIsUniqueAsync(request.Name, excludedProductId: null, cancellationToken);
        var category = await ResolveCategoryAsync(request.Category, cancellationToken);

        var product = new Product
        {
            Name = request.Name.Trim(),
            Category = category,
            CategoryId = category.Id,
            Price = request.Price,
            StockQuantity = request.StockQuantity,
            CreatedAtUtc = DateTime.UtcNow,
        };

        await _productRepository.AddAsync(product, cancellationToken);
        return product.ToResponse();
    }

    public async Task<ProductResponse> UpdateAsync(Guid id, UpdateProductRequest request, CancellationToken cancellationToken = default)
    {
        var product = await GetExistingProductAsync(id, cancellationToken);
        await EnsureNameIsUniqueAsync(request.Name, excludedProductId: id, cancellationToken);
        var category = await ResolveCategoryAsync(request.Category, cancellationToken);

        product.Name = request.Name.Trim();
        product.Category = category;
        product.CategoryId = category.Id;
        product.Price = request.Price;
        product.StockQuantity = request.StockQuantity;
        product.UpdatedAtUtc = DateTime.UtcNow;

        await _productRepository.UpdateAsync(product, cancellationToken);
        return product.ToResponse();
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await GetExistingProductAsync(id, cancellationToken);

        product.IsActive = false;
        product.DeletedAtUtc = DateTime.UtcNow;

        await _productRepository.UpdateAsync(product, cancellationToken);
    }

    private async Task<Product> GetExistingProductAsync(Guid id, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(id, cancellationToken);
        return product ?? throw new NotFoundException(nameof(Product), id);
    }

    private async Task EnsureNameIsUniqueAsync(string name, Guid? excludedProductId, CancellationToken cancellationToken)
    {
        if (await _productRepository.ExistsWithNameAsync(name, excludedProductId, cancellationToken))
        {
            throw new ConflictException($"A product named '{name.Trim()}' already exists.");
        }
    }

    private async Task<Category> ResolveCategoryAsync(string categoryName, CancellationToken cancellationToken)
    {
        var normalizedName = categoryName.Trim();

        var existingCategory = await _categoryRepository.GetByNameAsync(normalizedName, cancellationToken);
        if (existingCategory is not null)
        {
            if (!existingCategory.IsActive)
            {
                existingCategory.IsActive = true;
                existingCategory.DeletedAtUtc = null;
            }

            return existingCategory;
        }

        return await _categoryRepository.AddAsync(
            new Category { Name = normalizedName, CreatedAtUtc = DateTime.UtcNow },
            cancellationToken);
    }
}
