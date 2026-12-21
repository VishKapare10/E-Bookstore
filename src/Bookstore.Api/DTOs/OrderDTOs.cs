using System.ComponentModel.DataAnnotations;

namespace Bookstore.Api.DTOs;

public record OrderItemDTO(
    long Id,
    long? ProductId,
    string ProductTitle,
    string? ProductImageUrl,
    string? AuthorName,
    int Quantity,
    decimal UnitPrice,
    decimal Subtotal
);

public record PaymentDTO(
    long Id,
    string TransactionId,
    string PaymentMethod,
    decimal Amount,
    string Status,
    DateTime PaymentDate
);

public record OrderDTO(
    long Id,
    string OrderNumber,
    long UserId,
    AddressDTO? DeliveryAddress,
    decimal TotalAmount,
    decimal DiscountAmount,
    int PointsRedeemed,
    decimal FinalAmount,
    string Status,
    DateOnly TentativeDeliveryDate,
    DateTime CreatedAt,
    DateTime? CancelledAt,
    string? CancellationReason,
    bool EligibleForCancellation,
    List<OrderItemDTO> Items,
    PaymentDTO? Payment
);

public record CheckoutRequest(
    [Required] long AddressId,
    [Required] string PaymentMethod,
    int RedeemGiftPoints = 0
);

public record CancelOrderRequest(
    [Required] string Reason
);
