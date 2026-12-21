using System.ComponentModel.DataAnnotations;

namespace Bookstore.Api.DTOs;

public record CartItemDTO(
    long Id,
    long ProductId,
    string ProductTitle,
    string? ProductImageUrl,
    string? AuthorName,
    int Quantity,
    decimal UnitPrice,
    decimal Subtotal
);

public record CartDTO(
    long Id,
    long UserId,
    List<CartItemDTO> Items,
    int TotalItems,
    decimal TotalAmount,
    List<ProductDTO>? RecommendedItems
);

public record AddToCartRequest(
    [Required] long ProductId,
    [Required, Range(1, 100)] int Quantity
);

public record UpdateCartItemRequest(
    [Required, Range(0, 100)] int Quantity
);
