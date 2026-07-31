using LuftBorn.Application.Products.Dtos;
using LuftBorn.Domain.Entities;

namespace LuftBorn.Application.Products.Mapping;

public static class ProductMapper
{
    public static ProductResponse ToResponse(this Product product) =>
        new(
            product.Id,
            product.Name,
            product.CategoryId,
            product.Category?.Name ?? string.Empty,
            product.Price,
            product.StockQuantity,
            product.CreatedAtUtc,
            product.UpdatedAtUtc);
}
