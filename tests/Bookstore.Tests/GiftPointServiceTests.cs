using Bookstore.Api.Common;
using Bookstore.Api.Data;
using Bookstore.Api.Models;
using Bookstore.Api.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Bookstore.Tests;

public class GiftPointServiceTests
{
    private BookstoreDbContext CreateInMemoryDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<BookstoreDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        return new BookstoreDbContext(options);
    }

    [Fact]
    public async Task GetBalanceAsync_ShouldReturnCorrectBalanceAndCashEquivalent()
    {
        // Arrange
        var context = CreateInMemoryDbContext("GiftPointsDb_" + Guid.NewGuid());
        var gp = new GiftPoint { Id = 1, UserId = 1, AvailablePoints = 1000, LifetimePoints = 1000 };
        context.GiftPoints.Add(gp);
        await context.SaveChangesAsync();

        var service = new GiftPointService(context);

        // Act
        var result = await service.GetBalanceAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1000, result.AvailablePoints);
        // 1000 points * 0.01 = $10.00
        Assert.Equal(10.00m, result.CashEquivalentValue);
    }

    [Fact]
    public async Task CalculateDiscountAndDeductAsync_ShouldDeductPointsAndReturnDiscountAmount()
    {
        // Arrange
        var context = CreateInMemoryDbContext("GiftPointsDeductDb_" + Guid.NewGuid());
        var gp = new GiftPoint { Id = 1, UserId = 1, AvailablePoints = 1000, LifetimePoints = 1000 };
        context.GiftPoints.Add(gp);
        await context.SaveChangesAsync();

        var service = new GiftPointService(context);

        // Act
        var discount = await service.CalculateDiscountAndDeductAsync(1, 500);

        // Assert
        Assert.Equal(5.00m, discount); // 500 * 0.01 = $5.00
        var updated = await context.GiftPoints.FirstAsync(g => g.UserId == 1);
        Assert.Equal(500, updated.AvailablePoints);
    }

    [Fact]
    public async Task CalculateDiscountAndDeductAsync_InsufficientPoints_ShouldThrowBadRequestException()
    {
        // Arrange
        var context = CreateInMemoryDbContext("GiftPointsFailDb_" + Guid.NewGuid());
        var gp = new GiftPoint { Id = 1, UserId = 1, AvailablePoints = 300, LifetimePoints = 300 };
        context.GiftPoints.Add(gp);
        await context.SaveChangesAsync();

        var service = new GiftPointService(context);

        // Act & Assert
        await Assert.ThrowsAsync<BadRequestException>(async () =>
        {
            await service.CalculateDiscountAndDeductAsync(1, 500);
        });
    }
}
