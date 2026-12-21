using System.Security.Claims;
using Bookstore.Api.DTOs;
using Bookstore.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bookstore.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/cart")]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    private long GetCurrentUserId() => long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<ActionResult<ApiResponse<CartDTO>>> GetCart()
    {
        var cart = await _cartService.GetCartAsync(GetCurrentUserId());
        return Ok(ApiResponse<CartDTO>.Ok(cart));
    }

    [HttpPost("items")]
    public async Task<ActionResult<ApiResponse<CartDTO>>> AddToCart([FromBody] AddToCartRequest request)
    {
        var cart = await _cartService.AddToCartAsync(GetCurrentUserId(), request);
        return Ok(ApiResponse<CartDTO>.Ok(cart, "Product added to basket"));
    }

    [HttpPut("items/{itemId}")]
    public async Task<ActionResult<ApiResponse<CartDTO>>> UpdateCartItem(long itemId, [FromBody] UpdateCartItemRequest request)
    {
        var cart = await _cartService.UpdateCartItemAsync(GetCurrentUserId(), itemId, request);
        return Ok(ApiResponse<CartDTO>.Ok(cart, "Basket updated"));
    }

    [HttpDelete("items/{itemId}")]
    public async Task<ActionResult<ApiResponse<CartDTO>>> RemoveCartItem(long itemId)
    {
        var cart = await _cartService.RemoveCartItemAsync(GetCurrentUserId(), itemId);
        return Ok(ApiResponse<CartDTO>.Ok(cart, "Item removed from basket"));
    }

    [HttpDelete]
    public async Task<ActionResult<ApiResponse<object>>> ClearCart()
    {
        await _cartService.ClearCartAsync(GetCurrentUserId());
        return Ok(ApiResponse<object>.Ok(null!, "Basket cleared"));
    }
}
