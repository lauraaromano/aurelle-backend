using System.Security.Claims;
using Aurelle.Model.DTOs.Orders;
using Aurelle.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurelle.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpPost]
    public async Task<ActionResult<OrderResponse>> Create(
        [FromBody] CreateOrderRequest request,
        CancellationToken cancellationToken
    )
    {
        var userId = GetCurrentUserId();

        if (userId is null)
        {
            return Unauthorized(new
            {
                message = "Usuário não identificado.",
            });
        }

        try
        {
            var order = await _orderService.CreateAsync(
                userId.Value,
                request,
                cancellationToken
            );

            return CreatedAtAction(
                nameof(GetById),
                new { orderId = order.OrderId },
                order
            );
        }
        catch (InvalidOperationException exception)
        {
            return BadRequest(new
            {
                message = exception.Message,
            });
        }
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<OrderResponse>>> Get(
        CancellationToken cancellationToken
    )
    {
        var userId = GetCurrentUserId();

        if (userId is null)
        {
            return Unauthorized(new
            {
                message = "Usuário não identificado.",
            });
        }

        var orders = await _orderService.GetByUserIdAsync(
            userId.Value,
            cancellationToken
        );

        return Ok(orders);
    }

    [HttpGet("{orderId:int}")]
    public async Task<ActionResult<OrderResponse>> GetById(
        int orderId,
        CancellationToken cancellationToken
    )
    {
        var userId = GetCurrentUserId();

        if (userId is null)
        {
            return Unauthorized(new
            {
                message = "Usuário não identificado.",
            });
        }

        var order = await _orderService.GetByIdAsync(
            orderId,
            userId.Value,
            cancellationToken
        );

        if (order is null)
        {
            return NotFound(new
            {
                message = "Pedido não encontrado.",
            });
        }

        return Ok(order);
    }

    private int? GetCurrentUserId()
    {
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier
        );

        return int.TryParse(userIdValue, out var userId) && userId > 0
            ? userId
            : null;
    }
}
