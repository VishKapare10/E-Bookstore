using Bookstore.Api.Data;
using Bookstore.Api.Models;
using Bookstore.Api.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Bookstore.Tests;

public class ProductServiceTests
{
    private BookstoreDbContext CreateInMemoryDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<BookstoreDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        return new BookstoreDbContext(options);
    }

    [Fact]
    public async Task GetProductByIdAsync_ShouldCalculateEffectivePriceAndTentativeDeliveryDate()
    {
        // Arrange
        var context = CreateInMemoryDbContext("ProductTestDb_" + Guid.NewGuid());
        var category = new Category { Id = 1, Name = "Cloud & DevOps" };
        var author = new Author { Id = 1, Name = "Sam Newman", PublisherBrand = "O'Reilly Media" };

        var product = new Product
        {
            Id = 100,
            Title = "Building Microservices",
            Price = 50.00m,
            DiscountPercent = 10.00m,
            StockQuantity = 25,
            CategoryId = 1,
            Category = category,
            AuthorId = 1,
            Author = author,
            Brand = "O'Reilly Media",
            Rating = 4.8m,
            DeliveryDays = 3,
            IsFeatured = true
        };

        context.Categories.Add(category);
        context.Authors.Add(author);
        context.Products.Add(product);
        await context.SaveChangesAsync();

        var service = new ProductService(context);

        // Act
        var result = await service.GetProductByIdAsync(100);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(100, result.Id);
        Assert.Equal("Building Microservices", result.Title);
        // 50.00 - 10% = 45.00
        Assert.Equal(45.00m, result.EffectivePrice);
        Assert.Equal(DateOnly.FromDateTime(DateTime.UtcNow.AddDays(3)), result.TentativeDeliveryDate);
    }
}
