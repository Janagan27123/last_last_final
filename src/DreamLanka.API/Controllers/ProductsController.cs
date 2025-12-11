using DreamLanka.Application.Common;
using DreamLanka.Application.DTOs.Product;
using DreamLanka.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DreamLanka.API.Controllers;

/// <summary>
/// Product management endpoints for vendors and product browsing for customers
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    private Guid? GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return userIdClaim != null ? Guid.Parse(userIdClaim) : null;
    }

    /// <summary>
    /// Get all products with optional filters (public endpoint)
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ServiceResponse<List<ProductDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceResponse<List<ProductDto>>>> GetAllProducts(
        [FromQuery] string? searchTerm,
        [FromQuery] Guid? categoryId,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice)
    {
        var result = await _productService.GetAllProductsAsync(searchTerm, categoryId, minPrice, maxPrice);
        return Ok(result);
    }

    /// <summary>
    /// Get product by ID (public endpoint)
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ServiceResponse<ProductDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceResponse<ProductDto>>> GetProductById(Guid id)
    {
        var result = await _productService.GetProductByIdAsync(id);
        return result.Success ? Ok(result) : NotFound(result);
    }

    /// <summary>
    /// Create a new product (Vendor only)
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Vendor")]
    [ProducesResponseType(typeof(ServiceResponse<ProductDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceResponse<ProductDto>>> CreateProduct([FromForm] CreateProductDto dto)
    {
        var vendorId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var result = await _productService.CreateProductAsync(vendorId, dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Update product (Vendor only)
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "Vendor")]
    [ProducesResponseType(typeof(ServiceResponse<ProductDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceResponse<ProductDto>>> UpdateProduct(Guid id, [FromBody] UpdateProductDto dto)
    {
        var vendorId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var result = await _productService.UpdateProductAsync(vendorId, id, dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Delete product (Vendor only)
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Vendor")]
    [ProducesResponseType(typeof(ServiceResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceResponse>> DeleteProduct(Guid id)
    {
        var vendorId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var result = await _productService.DeleteProductAsync(vendorId, id);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Get vendor's products (Vendor only)
    /// </summary>
    [HttpGet("vendor/my-products")]
    [Authorize(Roles = "Vendor")]
    [ProducesResponseType(typeof(ServiceResponse<List<ProductDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceResponse<List<ProductDto>>>> GetMyProducts()
    {
        var vendorId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var result = await _productService.GetVendorProductsAsync(vendorId);
        return Ok(result);
    }

    /// <summary>
    /// Update product stock (Vendor only)
    /// </summary>
    [HttpPut("{id}/stock")]
    [Authorize(Roles = "Vendor")]
    [ProducesResponseType(typeof(ServiceResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceResponse>> UpdateStock(Guid id, [FromBody] UpdateStockDto dto)
    {
        var vendorId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var result = await _productService.UpdateStockAsync(vendorId, id, dto.Quantity);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Update product price (Vendor only)
    /// </summary>
    [HttpPut("{id}/price")]
    [Authorize(Roles = "Vendor")]
    [ProducesResponseType(typeof(ServiceResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceResponse>> UpdatePrice(Guid id, [FromBody] UpdatePriceDto dto)
    {
        var vendorId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var result = await _productService.UpdatePriceAsync(vendorId, id, dto.Price);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}

public class UpdateStockDto
{
    public int Quantity { get; set; }
}

public class UpdatePriceDto
{
    public decimal Price { get; set; }
}


