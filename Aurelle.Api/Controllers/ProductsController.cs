using Aurelle.Model.DTOs.Products;
using Aurelle.Model.Entities;
using Aurelle.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Aurelle.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Product>>> GetAll(
        CancellationToken cancellationToken
    )
    {
        var products = await _productService.GetAllAsync(
            cancellationToken
        );

        return Ok(products);
    }

    [HttpGet("{productId:int}")]
    public async Task<ActionResult<Product>> GetById(
        int productId,
        CancellationToken cancellationToken
    )
    {
        var product = await _productService.GetByIdAsync(
            productId,
            cancellationToken
        );

        if (product is null)
        {
            return NotFound(new
            {
                message = "Produto não encontrado.",
            });
        }

        return Ok(product);
    }

    [HttpPost]
    public async Task<ActionResult<Product>> Create(
        [FromBody] CreateProductRequest request,
        CancellationToken cancellationToken
    )
    {
        var product = await _productService.CreateAsync(
            request,
            cancellationToken
        );

        return CreatedAtAction(
            nameof(GetById),
            new { productId = product.ProductId },
            product
        );
    }

    [HttpPut("{productId:int}")]
    public async Task<ActionResult<Product>> Update(
        int productId,
        [FromBody] UpdateProductRequest request,
        CancellationToken cancellationToken
    )
    {
        var product = await _productService.UpdateAsync(
            productId,
            request,
            cancellationToken
        );

        if (product is null)
        {
            return NotFound(new
            {
                message = "Produto não encontrado.",
            });
        }

        return Ok(product);
    }

    [HttpDelete("{productId:int}")]
    public async Task<IActionResult> Delete(
        int productId,
        CancellationToken cancellationToken
    )
    {
        var deleted = await _productService.DeleteAsync(
            productId,
            cancellationToken
        );

        if (!deleted)
        {
            return NotFound(new
            {
                message = "Produto não encontrado.",
            });
        }

        return NoContent();
    }
}
