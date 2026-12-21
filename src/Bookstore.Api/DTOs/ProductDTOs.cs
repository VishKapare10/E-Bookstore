namespace Bookstore.Api.DTOs;

public record ProductDTO(
    long Id,
    string Title,
    string? Isbn,
    string? Description,
    decimal Price,
    decimal DiscountPercent,
    decimal EffectivePrice,
    int StockQuantity,
    long? CategoryId,
    string? CategoryName,
    long? AuthorId,
    string? AuthorName,
    string? Brand,
    string? ImageUrl,
    decimal Rating,
    int DeliveryDays,
    DateOnly TentativeDeliveryDate,
    bool IsFeatured
);
