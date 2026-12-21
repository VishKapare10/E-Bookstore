using Bookstore.Api.Common;
using Bookstore.Api.Data;
using Bookstore.Api.DTOs;
using Bookstore.Api.Models;
using Bookstore.Api.Services;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace Bookstore.Tests;

public class OrderCancellationTests
{
    private BookstoreDbContext CreateInMemoryDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<BookstoreDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        return new BookstoreDbContext(options);
    }

    [Fact]
    public async Task CancelOrderAsync_Within48Hours_ShouldSucceedAndRefundPointsAndRestoreStock()
    {
        // Arrange
        var context = CreateInMemoryDbContext("OrderCancelDb_" + Guid.NewGuid());
        var user = new User { Id = 1, Username = "john_doe", Email = "john@example.com", FullName = "John Doe" };
        var product = new Product { Id = 10, Title = "Clean Architecture", Price = 40.00m, StockQuantity = 10 };
        
        var order = new Order
        {
            Id = 50,
            OrderNumber = "ORD-2026-TEST",
            UserId = 1,
            TotalAmount = 40.00m,
            FinalAmount = 35.00m,
            PointsRedeemed = 500, // $5 discount
            Status = "PROCESSING",
            CreatedAt = DateTime.UtcNow.AddHours(-12) // 12 hours ago (within 48h)
        };

        var orderItem = new OrderItem
        {
            OrderId = 50,
            ProductId = 10,
            ProductTitle = "Clean Architecture",
            Quantity = 2,
            UnitPrice = 40.00m,
            Subtotal = 80.00m
        };

        context.Users.Add(user);
        context.Products.Add(product);
        context.Orders.Add(order);
        context.OrderItems.Add(orderItem);
        await context.SaveChangesAsync();

        var mockGiftPoints = new Mock<IGiftPointService>();
        var mockCartService = new Mock<ICartService>();

        var service = new OrderService(context, mockGiftPoints.Object, mockCartService.Object);

        // Act
        var result = await service.CancelOrderAsync(1, 50, new CancelOrderRequest("Changed my mind"));

        // Assert
        Assert.NotNull(result);
        Assert.Equal("CANCELLED", result.Status);
        Assert.Equal("Changed my mind", result.CancellationReason);

        // Verify stock restored (10 + 2 = 12)
        var updatedProduct = await context.Products.FindAsync(10L);
        Assert.Equal(12, updatedProduct!.StockQuantity);

        // Verify points refund called
        mockGiftPoints.Verify(g => g.RefundPointsAsync(1, 500), Times.Once);
    }

    [Fact]
    public async Task CancelOrderAsync_After48Hours_ShouldThrowOrderCancellationException()
    {
        // Arrange
        var context = CreateInMemoryDbContext("OrderCancelFailDb_" + Guid.NewGuid());
        var user = new User { Id = 1, Username = "john_doe", Email = "john@example.com", FullName = "John Doe" };
        
        var order = new Order
        {
            Id = 60,
            OrderNumber = "ORD-OLD-TEST",
            UserId = 1,
            TotalAmount = 50.00m,
            FinalAmount = 50.00m,
            Status = "PROCESSING",
            CreatedAt = DateTime.UtcNow.AddHours(-55) // 55 hours ago (exceeds 48h)
        };

        context.Users.Add(user);
        context.Orders.Add(order);
        await context.SaveChangesAsync();

        var mockGiftPoints = new Mock<IGiftPointService>();
        var mockCartService = new Mock<ICartService>();

        var service = new OrderService(context, mockGiftPoints.Object, mockCartService.Object);

        // Act & Assert
        await Assert.ThrowsAsync<OrderCancellationException>(async () =>
        {
            await service.CancelOrderAsync(1, 60, new CancelOrderRequest("Too late"));
        });
    }
}
