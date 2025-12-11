using DreamLanka.Application.Common;
using DreamLanka.Application.DTOs.Order;
using DreamLanka.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DreamLanka.API.Controllers;

/// <summary>
/// Order management endpoints for customers, vendors, and delivery partners
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    private Guid GetUserId()
    {
        return Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    }

    /// <summary>
    /// Create a new order (Customer only)
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Customer")]
    [ProducesResponseType(typeof(ServiceResponse<OrderDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceResponse<OrderDto>>> CreateOrder([FromBody] CreateOrderDto dto)
    {
        var customerId = GetUserId();
        var result = await _orderService.CreateOrderAsync(customerId, dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Get order by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ServiceResponse<OrderDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceResponse<OrderDto>>> GetOrderById(Guid id)
    {
        var userId = GetUserId();
        var result = await _orderService.GetOrderByIdAsync(id, userId);
        return result.Success ? Ok(result) : NotFound(result);
    }

    /// <summary>
    /// Get customer's orders (Customer only)
    /// </summary>
    [HttpGet("customer/my-orders")]
    [Authorize(Roles = "Customer")]
    [ProducesResponseType(typeof(ServiceResponse<List<OrderDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceResponse<List<OrderDto>>>> GetMyOrders()
    {
        var customerId = GetUserId();
        var result = await _orderService.GetCustomerOrdersAsync(customerId);
        return Ok(result);
    }

    /// <summary>
    /// Get vendor's orders (Vendor only)
    /// </summary>
    [HttpGet("vendor/my-orders")]
    [Authorize(Roles = "Vendor")]
    [ProducesResponseType(typeof(ServiceResponse<List<OrderDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceResponse<List<OrderDto>>>> GetVendorOrders()
    {
        var vendorId = GetUserId();
        var result = await _orderService.GetVendorOrdersAsync(vendorId);
        return Ok(result);
    }

    /// <summary>
    /// Accept order (Vendor only)
    /// </summary>
    [HttpPost("{id}/accept")]
    [Authorize(Roles = "Vendor")]
    [ProducesResponseType(typeof(ServiceResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceResponse>> AcceptOrder(Guid id)
    {
        var vendorId = GetUserId();
        var result = await _orderService.AcceptOrderAsync(vendorId, id);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Reject order (Vendor only)
    /// </summary>
    [HttpPost("{id}/reject")]
    [Authorize(Roles = "Vendor")]
    [ProducesResponseType(typeof(ServiceResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceResponse>> RejectOrder(Guid id, [FromBody] RejectOrderDto dto)
    {
        var vendorId = GetUserId();
        var result = await _orderService.RejectOrderAsync(vendorId, id, dto.Reason);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Repeat a previous order (Customer only)
    /// </summary>
    [HttpPost("{id}/repeat")]
    [Authorize(Roles = "Customer")]
    [ProducesResponseType(typeof(ServiceResponse<OrderDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceResponse<OrderDto>>> RepeatOrder(Guid id)
    {
        var customerId = GetUserId();
        var result = await _orderService.RepeatOrderAsync(customerId, id);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}

public class RejectOrderDto
{
    public string? Reason { get; set; }
}


