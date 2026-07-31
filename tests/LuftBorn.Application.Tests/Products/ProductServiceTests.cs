using LuftBorn.Application.Common.Exceptions;
using LuftBorn.Application.Products.Dtos;
using LuftBorn.Application.Products.Services;
using LuftBorn.Application.Tests.Fakes;
using LuftBorn.Domain.Entities;
using Xunit;

namespace LuftBorn.Application.Tests.Products;

public class ProductServiceTests
{
    private readonly FakeProductRepository _products = new();
    private readonly FakeCategoryRepository _categories = new();
    private readonly ProductService _service;

    public ProductServiceTests()
    {
        _service = new ProductService(_products, _categories);
    }

    [Fact]
    public async Task CreateAsync_WithNewCategory_CreatesProductAndCategory()
    {
        var request = new CreateProductRequest
        {
            Name = "Wireless Mouse",
            Category = "Peripherals",
            Price = 25.5m,
            StockQuantity = 10,
        };

        var response = await _service.CreateAsync(request);

        Assert.Equal("Wireless Mouse", response.Name);
        Assert.Equal("Peripherals", response.Category);
        Assert.Single(_products.Products);
        Assert.Single(_categories.Categories);
        Assert.NotEqual(Guid.Empty, response.Id);
    }

    [Fact]
    public async Task CreateAsync_TrimsNameAndCategory()
    {
        var request = new CreateProductRequest
        {
            Name = "  Wireless Mouse  ",
            Category = "  Peripherals  ",
            Price = 25.5m,
            StockQuantity = 10,
        };

        await _service.CreateAsync(request);

        var storedProduct = Assert.Single(_products.Products);
        var storedCategory = Assert.Single(_categories.Categories);
        Assert.Equal("Wireless Mouse", storedProduct.Name);
        Assert.Equal("Peripherals", storedCategory.Name);
    }

    [Fact]
    public async Task CreateAsync_WithExistingCategoryDifferentCase_ReusesCategory()
    {
        var existingCategory = new Category { Id = Guid.NewGuid(), Name = "Peripherals" };
        _categories.Categories.Add(existingCategory);

        var request = new CreateProductRequest
        {
            Name = "Wireless Mouse",
            Category = "PERIPHERALS",
            Price = 25.5m,
            StockQuantity = 10,
        };

        var response = await _service.CreateAsync(request);

        Assert.Single(_categories.Categories);
        Assert.Equal(existingCategory.Id, response.CategoryId);
    }

    [Fact]
    public async Task CreateAsync_WithDuplicateProductNameDifferentCase_ThrowsConflict()
    {
        _products.Products.Add(new Product
        {
            Id = Guid.NewGuid(),
            Name = "Wireless Mouse",
        });

        var request = new CreateProductRequest
        {
            Name = "WirELess MOUse",
            Category = "Peripherals",
            Price = 25.5m,
            StockQuantity = 10,
        };

        await Assert.ThrowsAsync<ConflictException>(() => _service.CreateAsync(request));
    }

    [Fact]
    public async Task CreateAsync_WithSoftDeletedCategory_ReactivatesInsteadOfDuplicating()
    {
        var softDeletedCategory = new Category
        {
            Id = Guid.NewGuid(),
            Name = "Peripherals",
            IsActive = false,
            DeletedAtUtc = DateTime.UtcNow,
        };
        _categories.Categories.Add(softDeletedCategory);

        var request = new CreateProductRequest
        {
            Name = "Wireless Mouse",
            Category = "Peripherals",
            Price = 25.5m,
            StockQuantity = 10,
        };

        var response = await _service.CreateAsync(request);

        Assert.Single(_categories.Categories);
        Assert.True(softDeletedCategory.IsActive);
        Assert.Null(softDeletedCategory.DeletedAtUtc);
        Assert.Equal(softDeletedCategory.Id, response.CategoryId);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesFieldsAndStampsUpdatedAt()
    {
        var category = new Category { Id = Guid.NewGuid(), Name = "Peripherals" };
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = "Wireless Mouse",
            Category = category,
            CategoryId = category.Id,
            Price = 25.5m,
            StockQuantity = 10,
            CreatedAtUtc = DateTime.UtcNow,
        };
        _categories.Categories.Add(category);
        _products.Products.Add(product);

        var request = new UpdateProductRequest
        {
            Name = "Wireless Mouse Pro",
            Category = "Peripherals",
            Price = 39.99m,
            StockQuantity = 4,
        };

        var response = await _service.UpdateAsync(product.Id, request);

        Assert.Equal("Wireless Mouse Pro", response.Name);
        Assert.Equal(39.99m, response.Price);
        Assert.Equal(4, response.StockQuantity);
        Assert.NotNull(product.UpdatedAtUtc);
    }

    [Fact]
    public async Task UpdateAsync_KeepingSameName_DoesNotThrowConflict()
    {
        var category = new Category { Id = Guid.NewGuid(), Name = "Peripherals" };
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = "Wireless Mouse",
            Category = category,
            CategoryId = category.Id,
            Price = 25.5m,
            StockQuantity = 10,
        };
        _categories.Categories.Add(category);
        _products.Products.Add(product);

        var request = new UpdateProductRequest
        {
            Name = "Wireless Mouse",
            Category = "Peripherals",
            Price = 30m,
            StockQuantity = 8,
        };

        var response = await _service.UpdateAsync(product.Id, request);

        Assert.Equal("Wireless Mouse", response.Name);
    }

    [Fact]
    public async Task UpdateAsync_MissingProduct_ThrowsNotFound()
    {
        var request = new UpdateProductRequest
        {
            Name = "Wireless Mouse",
            Category = "Peripherals",
            Price = 25.5m,
            StockQuantity = 10,
        };

        await Assert.ThrowsAsync<NotFoundException>(() => _service.UpdateAsync(Guid.NewGuid(), request));
    }

    [Fact]
    public async Task DeleteAsync_SoftDeletesProductInsteadOfRemoving()
    {
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = "Wireless Mouse",
            IsActive = true,
        };
        _products.Products.Add(product);

        await _service.DeleteAsync(product.Id);

        Assert.Single(_products.Products);
        Assert.False(product.IsActive);
        Assert.NotNull(product.DeletedAtUtc);
    }

    [Fact]
    public async Task DeleteAsync_MissingProduct_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => _service.DeleteAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task GetByIdAsync_MissingProduct_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => _service.GetByIdAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task GetAllAsync_ReturnsMappedResponses()
    {
        var category = new Category { Id = Guid.NewGuid(), Name = "Peripherals" };
        _products.Products.Add(new Product
        {
            Id = Guid.NewGuid(),
            Name = "Wireless Mouse",
            Category = category,
            CategoryId = category.Id,
            Price = 25.5m,
            StockQuantity = 10,
        });

        var responses = await _service.GetAllAsync();

        var response = Assert.Single(responses);
        Assert.Equal("Wireless Mouse", response.Name);
        Assert.Equal("Peripherals", response.Category);
    }

    [Fact]
    public async Task GetCategoriesAsync_ReturnsCategoryNames()
    {
        _categories.Categories.Add(new Category { Id = Guid.NewGuid(), Name = "Peripherals" });
        _categories.Categories.Add(new Category { Id = Guid.NewGuid(), Name = "Displays" });

        var categories = await _service.GetCategoriesAsync();

        Assert.Equal(2, categories.Count);
        Assert.Contains("Peripherals", categories);
        Assert.Contains("Displays", categories);
    }
}
