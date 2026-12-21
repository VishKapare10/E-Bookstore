using Bookstore.Api.Data;
using Bookstore.Api.DTOs;
using Bookstore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Bookstore.Api.Services;

public interface IRecommendationService
{
    Task<List<ProductDTO>> GetRecommendationsForUserAsync(long userId, int limit = 6);
}

public class RecommendationService : IRecommendationService
{
    private readonly BookstoreDbContext _context;
    private readonly IProductService _productService;

    public RecommendationService(BookstoreDbContext context, IProductService productService)
    {
        _context = context;
        _productService = productService;
    }

    public async Task<List<ProductDTO>> GetRecommendationsForUserAsync(long userId, int limit = 6)
    {
        // Find purchased product IDs
        var purchasedProductIds = await _context.Orders
            .Where(o => o.UserId == userId)
            .SelectMany(o => o.Items.Select(i => i.ProductId))
            .Where(id => id.HasValue)
            .Select(id => id!.Value)
            .Distinct()
            .ToListAsync();

        var purchasedSet = new HashSet<long>(purchasedProductIds);
        var recommendations = new List<Product>();

        if (purchasedProductIds.Count > 0)
        {
            var categoryIds = await _context.Products
                .Where(p => purchasedProductIds.Contains(p.Id) && p.CategoryId.HasValue)
                .Select(p => p.CategoryId!.Value)
                .Distinct()
                .ToListAsync();

            foreach (var catId in categoryIds)
            {
                var catProducts = await _context.Products
                    .Include(p => p.Category)
                    .Include(p => p.Author)
                    .Where(p => p.CategoryId == catId && !purchasedSet.Contains(p.Id))
                    .Take(limit)
                    .ToListAsync();

                foreach (var p in catProducts)
                {
                    if (recommendations.All(r => r.Id != p.Id))
                    {
                        recommendations.Add(p);
                        if (recommendations.Count >= limit) break;
                    }
                }

                if (recommendations.Count >= limit) break;
            }
        }

        // Fill with featured products if needed
        if (recommendations.Count < limit)
        {
            var featured = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Author)
                .Where(p => p.IsFeatured && !purchasedSet.Contains(p.Id))
                .ToListAsync();

            foreach (var p in featured)
            {
                if (recommendations.All(r => r.Id != p.Id))
                {
                    recommendations.Add(p);
                    if (recommendations.Count >= limit) break;
                }
            }
        }

        return recommendations.Select(_productService.MapToDTO).ToList();
    }
}
