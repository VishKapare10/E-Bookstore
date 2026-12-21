using Bookstore.Api.DTOs;
using Bookstore.Api.Models;
using Bookstore.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Bookstore.Api.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<ProductDTO>>>> GetProducts(
        [FromQuery] string? keyword,
        [FromQuery] long? categoryId,
        [FromQuery] string? brand,
        [FromQuery] int page = 0,
        [FromQuery] int size = 12,
        [FromQuery] string sortBy = "id",
        [FromQuery] string sortDirection = "asc")
    {
        var result = await _productService.SearchProductsAsync(keyword, categoryId, brand, page, size, sortBy, sortDirection);
        return Ok(ApiResponse<PagedResult<ProductDTO>>.Ok(result));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<ProductDTO>>> GetProductById(long id)
    {
        var product = await _productService.GetProductByIdAsync(id);
        return Ok(ApiResponse<ProductDTO>.Ok(product));
    }

    [HttpGet("{id}/related")]
    public async Task<ActionResult<ApiResponse<List<ProductDTO>>>> GetRelatedProducts(long id, [FromQuery] int limit = 4)
    {
        var related = await _productService.GetRelatedProductsAsync(id, limit);
        return Ok(ApiResponse<List<ProductDTO>>.Ok(related));
    }

    [HttpGet("featured")]
    public async Task<ActionResult<ApiResponse<List<ProductDTO>>>> GetFeaturedProducts()
    {
        var featured = await _productService.GetFeaturedProductsAsync();
        return Ok(ApiResponse<List<ProductDTO>>.Ok(featured));
    }

    [HttpGet("brands")]
    public async Task<ActionResult<ApiResponse<List<string>>>> GetBrands()
    {
        var brands = await _productService.GetDistinctBrandsAsync();
        return Ok(ApiResponse<List<string>>.Ok(brands));
    }
}

[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly IProductService _productService;

    public CategoriesController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<Category>>>> GetCategories()
    {
        var categories = await _productService.GetCategoriesAsync();
        return Ok(ApiResponse<List<Category>>.Ok(categories));
    }
}
