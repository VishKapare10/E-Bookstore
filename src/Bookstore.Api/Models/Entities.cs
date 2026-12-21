using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Bookstore.Api.Models;

public class User
{
    [Key]
    public long Id { get; set; }

    [Required, MaxLength(100)]
    public string Username { get; set; } = string.Empty;

    [Required, MaxLength(150), EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [JsonIgnore]
    public string Password { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? Phone { get; set; }

    [MaxLength(50)]
    public string Role { get; set; } = "ROLE_CUSTOMER";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<Address> Addresses { get; set; } = new();
}

public class Address
{
    [Key]
    public long Id { get; set; }

    public long UserId { get; set; }

    [JsonIgnore]
    public User? User { get; set; }

    [Required, MaxLength(150)]
    public string RecipientName { get; set; } = string.Empty;

    [Required, MaxLength(255)]
    public string Street { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string City { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string State { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string PostalCode { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Country { get; set; } = "India";

    public bool IsDefault { get; set; } = false;
}

public class Category
{
    [Key]
    public long Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    [MaxLength(100)]
    public string? Icon { get; set; }
}

public class Author
{
    [Key]
    public long Id { get; set; }

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    public string? Biography { get; set; }

    [MaxLength(150)]
    public string? PublisherBrand { get; set; }
}

public class Product
{
    [Key]
    public long Id { get; set; }

    [Required, MaxLength(255)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? Isbn { get; set; }

    public string? Description { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal Price { get; set; }

    [Column(TypeName = "decimal(5, 2)")]
    public decimal DiscountPercent { get; set; } = 0;

    public int StockQuantity { get; set; } = 0;

    public long? CategoryId { get; set; }
    public Category? Category { get; set; }

    public long? AuthorId { get; set; }
    public Author? Author { get; set; }

    [MaxLength(150)]
    public string? Brand { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    [Column(TypeName = "decimal(3, 2)")]
    public decimal Rating { get; set; } = 4.5m;

    public int DeliveryDays { get; set; } = 3;

    public bool IsFeatured { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [NotMapped]
    public decimal EffectivePrice => DiscountPercent > 0 
        ? Math.Round(Price - (Price * (DiscountPercent / 100m)), 2) 
        : Price;
}

public class Cart
{
    [Key]
    public long Id { get; set; }

    public long UserId { get; set; }

    [JsonIgnore]
    public User? User { get; set; }

    public List<CartItem> Items { get; set; } = new();

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

public class CartItem
{
    [Key]
    public long Id { get; set; }

    public long CartId { get; set; }

    [JsonIgnore]
    public Cart? Cart { get; set; }

    public long ProductId { get; set; }
    public Product? Product { get; set; }

    public int Quantity { get; set; } = 1;

    [Column(TypeName = "decimal(10, 2)")]
    public decimal UnitPrice { get; set; }

    [NotMapped]
    public decimal Subtotal => UnitPrice * Quantity;
}

public class Order
{
    [Key]
    public long Id { get; set; }

    [Required, MaxLength(100)]
    public string OrderNumber { get; set; } = string.Empty;

    public long UserId { get; set; }

    [JsonIgnore]
    public User? User { get; set; }

    public long? AddressId { get; set; }
    public Address? DeliveryAddress { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal TotalAmount { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal DiscountAmount { get; set; } = 0;

    public int PointsRedeemed { get; set; } = 0;

    [Column(TypeName = "decimal(10, 2)")]
    public decimal FinalAmount { get; set; }

    [MaxLength(50)]
    public string Status { get; set; } = "PROCESSING"; // PENDING, PROCESSING, SHIPPED, DELIVERED, CANCELLED

    public DateOnly TentativeDeliveryDate { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? CancelledAt { get; set; }

    public string? CancellationReason { get; set; }

    public List<OrderItem> Items { get; set; } = new();

    public Payment? Payment { get; set; }

    public bool IsEligibleForCancellation(int allowedHours = 48)
    {
        if (Status.Equals("CANCELLED", StringComparison.OrdinalIgnoreCase) || 
            Status.Equals("DELIVERED", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        return DateTime.UtcNow < CreatedAt.AddHours(allowedHours);
    }
}

public class OrderItem
{
    [Key]
    public long Id { get; set; }

    public long OrderId { get; set; }

    [JsonIgnore]
    public Order? Order { get; set; }

    public long? ProductId { get; set; }
    public Product? Product { get; set; }

    [Required, MaxLength(255)]
    public string ProductTitle { get; set; } = string.Empty;

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal UnitPrice { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal Subtotal { get; set; }
}

public class Payment
{
    [Key]
    public long Id { get; set; }

    public long OrderId { get; set; }

    [JsonIgnore]
    public Order? Order { get; set; }

    [Required, MaxLength(100)]
    public string TransactionId { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string PaymentMethod { get; set; } = string.Empty; // CREDIT_CARD, DEBIT_CARD, UPI, NET_BANKING

    [Column(TypeName = "decimal(10, 2)")]
    public decimal Amount { get; set; }

    [MaxLength(50)]
    public string Status { get; set; } = "COMPLETED";

    public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
}

public class GiftPoint
{
    [Key]
    public long Id { get; set; }

    public long UserId { get; set; }

    [JsonIgnore]
    public User? User { get; set; }

    public int AvailablePoints { get; set; } = 500;

    public int LifetimePoints { get; set; } = 500;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

public class GiftPointTransaction
{
    [Key]
    public long Id { get; set; }

    public long UserId { get; set; }

    [JsonIgnore]
    public User? User { get; set; }

    public int Points { get; set; }

    [Required, MaxLength(50)]
    public string Type { get; set; } = "EARNED"; // EARNED, REDEEMED, REFUNDED

    [MaxLength(255)]
    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
