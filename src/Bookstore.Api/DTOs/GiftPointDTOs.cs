using System.ComponentModel.DataAnnotations;

namespace Bookstore.Api.DTOs;

public record GiftPointDTO(
    long Id,
    long UserId,
    int AvailablePoints,
    int LifetimePoints,
    decimal CashEquivalentValue,
    DateTime UpdatedAt
);

public record RedeemPointsRequest(
    [Required, Range(1, 100000)] int Points
);
