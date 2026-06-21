using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderManagementApi.BLL.Dtos;
using OrderManagementApi.BLL.Services;

namespace OrderManagementApi.UI.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    private int GetCurrentUserId()
        => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost]
    public async Task<ActionResult<OrderDetailResponse>> CreateOrder(CreateOrderRequest request)
    {
        var result = await _orderService.CreateOrderAsync(GetCurrentUserId(), request);
        return CreatedAtAction(nameof(GetOrderById), new { id = result.Id }, result);
    }

    [HttpGet]
    public async Task<ActionResult<List<OrderSummaryResponse>>> GetMyOrders()
        => Ok(await _orderService.GetMyOrdersAsync(GetCurrentUserId()));

    [HttpGet("{id}")]
    public async Task<ActionResult<OrderDetailResponse>> GetOrderById(int id)
        => Ok(await _orderService.GetOrderByIdAsync(id, GetCurrentUserId()));

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteOrder(int id)
    {
        await _orderService.DeleteOrderAsync(id, GetCurrentUserId());
        return NoContent();
    }
}
