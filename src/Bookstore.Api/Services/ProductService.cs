using Bookstore.Api.Common;
using Bookstore.Api.Data;
using Bookstore.Api.DTOs;
using Bookstore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Bookstore.Api.Services;

public interface IProductService
{
    Task<PagedResult<ProductDTO>> SearchProductsAsync(string? keyword, long? categoryId, string? brand, int page, int size, string sortBy, string sortDir);
    Task<ProductDTO> GetProductByIdAsync(long id);
    Task<List<ProductDTO>> GetFeaturedProductsAsync();
    Task<List<ProductDTO>> GetRelatedProductsAsync(long productId, int limit = 4);
    Task<List<string>> GetDistinctBrandsAsync();
    Task<List<Category>> GetCategoriesAsync();
    ProductDTO MapToDTO(Product p);
}

public class ProductService : IProductService
{
    private readonly BookstoreDbContext _context;

    public ProductService(BookstoreDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<ProductDTO>> SearchProductsAsync(string? keyword, long? categoryId, string? brand, int page, int size, string sortBy, string sortDir)
    {
        var query = _context.Products
            .Include(p => p.Category)
            .Include(p => p.Author)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var lower = keyword.ToLower();
            query = query.Where(p => p.Title.ToLower().Contains(lower) || (p.Description != null && p.Description.ToLower().Contains(lower)));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == categoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(brand))
        {
            query = query.Where(p => p.Brand != null && p.Brand.ToLower() == brand.ToLower());
        }

        var total = await query.CountAsync();

        // Sorting
        query = (sortBy?.ToLower(), sortDir?.ToLower()) switch
        {
            ("price", "asc") => query.OrderBy(p => p.Price),
            ("price", "desc") => query.OrderByDescending(p => p.Price),
            ("rating", _) => query.OrderByDescending(p => p.Rating),
            _ => query.OrderBy(p => p.Id)
        };

        var items = await query.Skip(page * size).Take(size).ToListAsync();
        var dtos = items.Select(MapToDTO).ToList();

        return new PagedResult<ProductDTO>
        {
            Content = dtos,
            TotalElements = total,
            TotalPages = (int)Math.Ceiling(total / (double)size),
            Page = page,
            Size = size
        };
    }

    public async Task<ProductDTO> GetProductByIdAsync(long id)
    {
        var product = await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Author)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
        {
            throw new ResourceNotFoundException($"Product not found with id: {id}");
        }

        return MapToDTO(product);
    }

    public async Task<List<ProductDTO>> GetFeaturedProductsAsync()
    {
        var products = await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Author)
            .Where(p => p.IsFeatured)
            .ToListAsync();

        return products.Select(MapToDTO).ToList();
    }

    public async Task<List<ProductDTO>> GetRelatedProductsAsync(long productId, int limit = 4)
    {
        var current = await _context.Products.FindAsync(productId);
        if (current == null || !current.CategoryId.HasValue) return new List<ProductDTO>();

        var related = await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Author)
            .Where(p => p.CategoryId == current.CategoryId && p.Id != productId)
            .Take(limit)
            .ToListAsync();

        return related.Select(MapToDTO).ToList();
    }

    public async Task<List<string>> GetDistinctBrandsAsync()
    {
        return await _context.Products
            .Where(p => p.Brand != null)
            .Select(p => p.Brand!)
            .Distinct()
            .ToListAsync();
    }

    public async Task<List<Category>> GetCategoriesAsync()
    {
        return await _context.Categories.ToListAsync();
    }

    public ProductDTO MapToDTO(Product p)
    {
        var tentativeDeliveryDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(p.DeliveryDays));

        return new ProductDTO(
            p.Id,
            p.Title,
            p.Isbn,
            p.Description,
            p.Price,
            p.DiscountPercent,
            p.EffectivePrice,
            p.StockQuantity,
            p.CategoryId,
            p.Category?.Name,
            p.AuthorId,
            p.Author?.Name,
            p.Brand,
            p.ImageUrl,
            p.Rating,
            p.DeliveryDays,
            tentativeDeliveryDate,
            p.IsFeatured
        );
    }
}
