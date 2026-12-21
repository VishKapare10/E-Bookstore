using Bookstore.Api.Common;
using Bookstore.Api.Data;
using Bookstore.Api.DTOs;
using Bookstore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Bookstore.Api.Services;

public interface IOrderService
{
    Task<OrderDTO> CheckoutAsync(long userId, CheckoutRequest request);
    Task<List<OrderDTO>> GetUserOrdersAsync(long userId);
    Task<OrderDTO> GetOrderByIdAsync(long userId, long orderId);
    Task<CartDTO> BuyItAgainAsync(long userId, long orderId);
    Task<OrderDTO> CancelOrderAsync(long userId, long orderId, CancelOrderRequest request);
    OrderDTO MapToDTO(Order o);
}

public class OrderService : IOrderService
{
    private readonly BookstoreDbContext _context;
    private readonly IGiftPointService _giftPointService;
    private readonly ICartService _cartService;
    private const int CancellationWindowHours = 48;

    public OrderService(BookstoreDbContext context, IGiftPointService giftPointService, ICartService cartService)
    {
        _context = context;
        _giftPointService = giftPointService;
        _cartService = cartService;
    }

    public async Task<OrderDTO> CheckoutAsync(long userId, CheckoutRequest request)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null)
        {
            throw new ResourceNotFoundException($"User not found with id: {userId}");
        }

        var address = await _context.Addresses.FindAsync(request.AddressId);
        if (address == null || address.UserId != userId)
        {
            throw new BadRequestException("Invalid delivery address selected");
        }

        var cart = await _context.Carts
            .Include(c => c.Items)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (cart == null || !cart.Items.Any())
        {
            throw new BadRequestException("Cannot checkout with an empty shopping basket");
        }

        decimal totalAmount = 0m;
        int maxDeliveryDays = 2;

        foreach (var item in cart.Items)
        {
            var product = item.Product;
            if (product == null || product.StockQuantity < item.Quantity)
            {
                throw new BadRequestException($"Insufficient stock for product: {product?.Title ?? "Unknown"}");
            }

            totalAmount += item.Subtotal;
            if (product.DeliveryDays > maxDeliveryDays)
            {
                maxDeliveryDays = product.DeliveryDays;
            }
        }

        // Handle Gift Point Redemption
        decimal discountAmount = 0m;
        if (request.RedeemGiftPoints > 0)
        {
            discountAmount = await _giftPointService.CalculateDiscountAndDeductAsync(userId, request.RedeemGiftPoints);
            if (discountAmount > totalAmount)
            {
                discountAmount = totalAmount;
            }
        }

        decimal finalAmount = Math.Max(0, totalAmount - discountAmount);
        var orderNumber = $"ORD-{DateTime.UtcNow.Year}-{Guid.NewGuid().ToString()[..8].ToUpper()}";
        var tentativeDeliveryDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(maxDeliveryDays));

        var order = new Order
        {
            OrderNumber = orderNumber,
            UserId = userId,
            AddressId = address.Id,
            TotalAmount = totalAmount,
            DiscountAmount = discountAmount,
            PointsRedeemed = request.RedeemGiftPoints,
            FinalAmount = finalAmount,
            Status = "PROCESSING",
            TentativeDeliveryDate = tentativeDeliveryDate,
            CreatedAt = DateTime.UtcNow
        };

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        // Create Order Items and decrease stock
        foreach (var item in cart.Items)
        {
            var product = item.Product!;
            product.StockQuantity -= item.Quantity;

            var orderItem = new OrderItem
            {
                OrderId = order.Id,
                ProductId = product.Id,
                ProductTitle = product.Title,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                Subtotal = item.Subtotal
            };

            _context.OrderItems.Add(orderItem);
        }

        // Process Payment
        var txnId = $"TXN-{Guid.NewGuid().ToString()[..8].ToUpper()}";
        var payment = new Payment
        {
            OrderId = order.Id,
            TransactionId = txnId,
            PaymentMethod = request.PaymentMethod,
            Amount = finalAmount,
            Status = "COMPLETED",
            PaymentDate = DateTime.UtcNow
        };

        _context.Payments.Add(payment);

        // Award Gift Points (10 pts per $1)
        await _giftPointService.AwardPointsForPurchaseAsync(userId, finalAmount);

        // Clear Cart
        _context.CartItems.RemoveRange(cart.Items);
        await _context.SaveChangesAsync();

        return await GetOrderByIdAsync(userId, order.Id);
    }

    public async Task<List<OrderDTO>> GetUserOrdersAsync(long userId)
    {
        var orders = await _context.Orders
            .Include(o => o.DeliveryAddress)
            .Include(o => o.Payment)
            .Include(o => o.Items)
            .ThenInclude(i => i.Product)
            .ThenInclude(p => p!.Author)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        return orders.Select(MapToDTO).ToList();
    }

    public async Task<OrderDTO> GetOrderByIdAsync(long userId, long orderId)
    {
        var order = await _context.Orders
            .Include(o => o.DeliveryAddress)
            .Include(o => o.Payment)
            .Include(o => o.Items)
            .ThenInclude(i => i.Product)
            .ThenInclude(p => p!.Author)
            .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);

        if (order == null)
        {
            throw new ResourceNotFoundException($"Order not found with id: {orderId}");
        }

        return MapToDTO(order);
    }

    public async Task<CartDTO> BuyItAgainAsync(long userId, long orderId)
    {
        var order = await _context.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);

        if (order == null)
        {
            throw new ResourceNotFoundException($"Order not found with id: {orderId}");
        }

        foreach (var item in order.Items)
        {
            if (item.ProductId.HasValue)
            {
                await _cartService.AddToCartAsync(userId, new AddToCartRequest(item.ProductId.Value, item.Quantity));
            }
        }

        return await _cartService.GetCartAsync(userId);
    }

    public async Task<OrderDTO> CancelOrderAsync(long userId, long orderId, CancelOrderRequest request)
    {
        var order = await _context.Orders
            .Include(o => o.Items)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);

        if (order == null)
        {
            throw new ResourceNotFoundException($"Order not found with id: {orderId}");
        }

        if (!order.IsEligibleForCancellation(CancellationWindowHours))
        {
            throw new OrderCancellationException("Order cannot be cancelled. The 48-hour cancellation window has expired, or the order is already delivered/cancelled.");
        }

        order.Status = "CANCELLED";
        order.CancelledAt = DateTime.UtcNow;
        order.CancellationReason = request.Reason;

        // Restore stock
        foreach (var item in order.Items)
        {
            if (item.Product != null)
            {
                item.Product.StockQuantity += item.Quantity;
            }
        }

        // Refund Gift Points
        if (order.PointsRedeemed > 0)
        {
            await _giftPointService.RefundPointsAsync(userId, order.PointsRedeemed);
        }

        await _context.SaveChangesAsync();

        return await GetOrderByIdAsync(userId, orderId);
    }

    public OrderDTO MapToDTO(Order o)
    {
        var addressDto = o.DeliveryAddress != null ? new AddressDTO(
            o.DeliveryAddress.Id,
            o.DeliveryAddress.RecipientName,
            o.DeliveryAddress.Street,
            o.DeliveryAddress.City,
            o.DeliveryAddress.State,
            o.DeliveryAddress.PostalCode,
            o.DeliveryAddress.Country,
            o.DeliveryAddress.IsDefault
        ) : null;

        var paymentDto = o.Payment != null ? new PaymentDTO(
            o.Payment.Id,
            o.Payment.TransactionId,
            o.Payment.PaymentMethod,
            o.Payment.Amount,
            o.Payment.Status,
            o.Payment.PaymentDate
        ) : null;

        var itemDtos = o.Items.Select(i => new OrderItemDTO(
            i.Id,
            i.ProductId,
            i.ProductTitle,
            i.Product?.ImageUrl,
            i.Product?.Author?.Name,
            i.Quantity,
            i.UnitPrice,
            i.Subtotal
        )).ToList();

        return new OrderDTO(
            o.Id,
            o.OrderNumber,
            o.UserId,
            addressDto,
            o.TotalAmount,
            o.DiscountAmount,
            o.PointsRedeemed,
            o.FinalAmount,
            o.Status,
            o.TentativeDeliveryDate,
            o.CreatedAt,
            o.CancelledAt,
            o.CancellationReason,
            o.IsEligibleForCancellation(CancellationWindowHours),
            itemDtos,
            paymentDto
        );
    }
}
