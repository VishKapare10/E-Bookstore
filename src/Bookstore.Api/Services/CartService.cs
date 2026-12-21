using Bookstore.Api.Common;
using Bookstore.Api.Data;
using Bookstore.Api.DTOs;
using Bookstore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Bookstore.Api.Services;

public interface ICartService
{
    Task<CartDTO> GetCartAsync(long userId);
    Task<CartDTO> AddToCartAsync(long userId, AddToCartRequest request);
    Task<CartDTO> UpdateCartItemAsync(long userId, long itemId, UpdateCartItemRequest request);
    Task<CartDTO> RemoveCartItemAsync(long userId, long itemId);
    Task ClearCartAsync(long userId);
}

public class CartService : ICartService
{
    private readonly BookstoreDbContext _context;
    private readonly IRecommendationService _recommendationService;

    public CartService(BookstoreDbContext context, IRecommendationService recommendationService)
    {
        _context = context;
        _recommendationService = recommendationService;
    }

    private async Task<Cart> GetOrCreateCartEntityAsync(long userId)
    {
        var cart = await _context.Carts
            .Include(c => c.Items)
            .ThenInclude(i => i.Product)
            .ThenInclude(p => p!.Author)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (cart == null)
        {
            cart = new Cart { UserId = userId, UpdatedAt = DateTime.UtcNow };
            _context.Carts.Add(cart);
            await _context.SaveChangesAsync();
        }

        return cart;
    }

    public async Task<CartDTO> GetCartAsync(long userId)
    {
        var cart = await GetOrCreateCartEntityAsync(userId);
        var itemDtos = cart.Items.Select(i => new CartItemDTO(
            i.Id,
            i.ProductId,
            i.Product?.Title ?? "Book",
            i.Product?.ImageUrl,
            i.Product?.Author?.Name,
            i.Quantity,
            i.UnitPrice,
            i.Subtotal
        )).ToList();

        var totalAmount = itemDtos.Sum(i => i.Subtotal);
        var totalItems = itemDtos.Sum(i => i.Quantity);

        var recommendations = await _recommendationService.GetRecommendationsForUserAsync(userId, 4);

        return new CartDTO(cart.Id, userId, itemDtos, totalItems, totalAmount, recommendations);
    }

    public async Task<CartDTO> AddToCartAsync(long userId, AddToCartRequest request)
    {
        var cart = await GetOrCreateCartEntityAsync(userId);
        var product = await _context.Products.FindAsync(request.ProductId);

        if (product == null)
        {
            throw new ResourceNotFoundException($"Product not found with id: {request.ProductId}");
        }

        if (product.StockQuantity < request.Quantity)
        {
            throw new BadRequestException($"Requested quantity exceeds available stock ({product.StockQuantity})");
        }

        var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == product.Id);
        if (existingItem != null)
        {
            existingItem.Quantity += request.Quantity;
            existingItem.UnitPrice = product.EffectivePrice;
        }
        else
        {
            var newItem = new CartItem
            {
                CartId = cart.Id,
                ProductId = product.Id,
                Quantity = request.Quantity,
                UnitPrice = product.EffectivePrice
            };
            _context.CartItems.Add(newItem);
        }

        cart.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return await GetCartAsync(userId);
    }

    public async Task<CartDTO> UpdateCartItemAsync(long userId, long itemId, UpdateCartItemRequest request)
    {
        var cart = await GetOrCreateCartEntityAsync(userId);
        var item = cart.Items.FirstOrDefault(i => i.Id == itemId);

        if (item == null)
        {
            throw new ResourceNotFoundException($"Cart item not found with id: {itemId}");
        }

        if (request.Quantity == 0)
        {
            _context.CartItems.Remove(item);
        }
        else
        {
            if (item.Product != null && item.Product.StockQuantity < request.Quantity)
            {
                throw new BadRequestException("Requested quantity exceeds available stock");
            }
            item.Quantity = request.Quantity;
        }

        cart.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return await GetCartAsync(userId);
    }

    public async Task<CartDTO> RemoveCartItemAsync(long userId, long itemId)
    {
        return await UpdateCartItemAsync(userId, itemId, new UpdateCartItemRequest(0));
    }

    public async Task ClearCartAsync(long userId)
    {
        var cart = await _context.Carts.Include(c => c.Items).FirstOrDefaultAsync(c => c.UserId == userId);
        if (cart != null && cart.Items.Any())
        {
            _context.CartItems.RemoveRange(cart.Items);
            await _context.SaveChangesAsync();
        }
    }
}
