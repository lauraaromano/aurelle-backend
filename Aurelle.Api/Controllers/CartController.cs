using System.Security.Claims;

using Aurelle.Model.DTOs.Cart;
using Aurelle.Service.Interfaces;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aurelle.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    [HttpGet]
    public async Task<ActionResult<CartResponse>> Get(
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

        var cart = await _cartService.GetAsync(
            userId.Value,
            cancellationToken
        );

        return Ok(cart);
    }

    [HttpGet("items/{productId:int}")]
    public async Task<ActionResult<CartItemResponse>> GetItem(
        int productId,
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

        var item = await _cartService.GetItemAsync(
            userId.Value,
            productId,
            cancellationToken
        );

        if (item is null)
        {
            return NotFound(new
            {
                message =
                    "Produto não encontrado no carrinho.",
            });
        }

        return Ok(item);
    }

    [HttpPost("items")]
    public async Task<ActionResult<CartResponse>> AddItem(
        [FromBody] AddCartItemRequest request,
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
            var cart = await _cartService.AddItemAsync(
                userId.Value,
                request,
                cancellationToken
            );

            return Ok(cart);
        }
        catch (InvalidOperationException exception)
        {
            return BadRequest(new
            {
                message = exception.Message,
            });
        }
    }

    [HttpPut("items/{productId:int}")]
    public async Task<ActionResult<CartResponse>> UpdateItem(
        int productId,
        [FromBody] UpdateCartItemRequest request,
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
            var cart = await _cartService.UpdateItemAsync(
                userId.Value,
                productId,
                request,
                cancellationToken
            );

            if (cart is null)
            {
                return NotFound(new
                {
                    message =
                        "Produto não encontrado no carrinho.",
                });
            }

            return Ok(cart);
        }
        catch (InvalidOperationException exception)
        {
            return BadRequest(new
            {
                message = exception.Message,
            });
        }
    }

    [HttpDelete("items/{productId:int}")]
    public async Task<IActionResult> RemoveItem(
        int productId,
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

        var removed = await _cartService.RemoveItemAsync(
            userId.Value,
            productId,
            cancellationToken
        );

        if (!removed)
        {
            return NotFound(new
            {
                message =
                    "Produto não encontrado no carrinho.",
            });
        }

        return NoContent();
    }

    [HttpDelete]
    public async Task<IActionResult> Clear(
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

        await _cartService.ClearAsync(
            userId.Value,
            cancellationToken
        );

        return NoContent();
    }

    private int? GetCurrentUserId()
    {
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier
        );

        return int.TryParse(
            userIdValue,
            out var userId
        )
        && userId > 0
            ? userId
            : null;
    }
}