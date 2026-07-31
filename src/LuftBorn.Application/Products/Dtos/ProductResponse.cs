namespace LuftBorn.Application.Products.Dtos;

public record ProductResponse(
    Guid Id,
    string Name,
    Guid CategoryId,
    string Category,
    decimal Price,
    int StockQuantity,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc);
