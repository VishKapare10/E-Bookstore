using System.Security.Claims;
using Bookstore.Api.DTOs;
using Bookstore.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bookstore.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    private long GetCurrentUserId() => long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost("checkout")]
    public async Task<ActionResult<ApiResponse<OrderDTO>>> Checkout([FromBody] CheckoutRequest request)
    {
        var order = await _orderService.CheckoutAsync(GetCurrentUserId(), request);
        return Ok(ApiResponse<OrderDTO>.Ok(order, "Order placed and payment confirmed successfully!"));
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<OrderDTO>>>> GetOrderHistory()
    {
        var orders = await _orderService.GetUserOrdersAsync(GetCurrentUserId());
        return Ok(ApiResponse<List<OrderDTO>>.Ok(orders));
    }

    [HttpGet("{orderId}")]
    public async Task<ActionResult<ApiResponse<OrderDTO>>> GetOrderById(long orderId)
    {
        var order = await _orderService.GetOrderByIdAsync(GetCurrentUserId(), orderId);
        return Ok(ApiResponse<OrderDTO>.Ok(order));
    }

    [HttpPost("{orderId}/buy-again")]
    public async Task<ActionResult<ApiResponse<CartDTO>>> BuyItAgain(long orderId)
    {
        var cart = await _orderService.BuyItAgainAsync(GetCurrentUserId(), orderId);
        return Ok(ApiResponse<CartDTO>.Ok(cart, $"Items from order #{orderId} re-added to your basket!"));
    }

    [HttpPost("{orderId}/cancel")]
    public async Task<ActionResult<ApiResponse<OrderDTO>>> CancelOrder(long orderId, [FromBody] CancelOrderRequest request)
    {
        var cancelled = await _orderService.CancelOrderAsync(GetCurrentUserId(), orderId, request);
        return Ok(ApiResponse<OrderDTO>.Ok(cancelled, $"Order #{orderId} has been cancelled successfully. Refund initiated."));
    }
}

[Authorize]
[ApiController]
[Route("api/gift-points")]
public class GiftPointsController : ControllerBase
{
    private readonly IGiftPointService _giftPointService;

    public GiftPointsController(IGiftPointService giftPointService)
    {
        _giftPointService = giftPointService;
    }

    private long GetCurrentUserId() => long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("balance")]
    public async Task<ActionResult<ApiResponse<GiftPointDTO>>> GetBalance()
    {
        var balance = await _giftPointService.GetBalanceAsync(GetCurrentUserId());
        return Ok(ApiResponse<GiftPointDTO>.Ok(balance));
    }
}

[Authorize]
[ApiController]
[Route("api/recommendations")]
public class RecommendationsController : ControllerBase
{
    private readonly IRecommendationService _recommendationService;

    public RecommendationsController(IRecommendationService recommendationService)
    {
        _recommendationService = recommendationService;
    }

    private long GetCurrentUserId() => long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<ProductDTO>>>> GetRecommendations([FromQuery] int limit = 6)
    {
        var recs = await _recommendationService.GetRecommendationsForUserAsync(GetCurrentUserId(), limit);
        return Ok(ApiResponse<List<ProductDTO>>.Ok(recs));
    }
}
