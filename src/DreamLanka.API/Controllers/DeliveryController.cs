using DreamLanka.Application.Common;
using DreamLanka.Application.DTOs.Delivery;
using DreamLanka.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DreamLanka.API.Controllers;

/// <summary>
/// Delivery partner endpoints for managing deliveries and tracking
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "DeliveryPartner")]
public class DeliveryController : ControllerBase
{
    private readonly IDeliveryService _deliveryService;

    public DeliveryController(IDeliveryService deliveryService)
    {
        _deliveryService = deliveryService;
    }

    private Guid GetDeliveryPartnerId()
    {
        return Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    }

    /// <summary>
    /// Get assigned deliveries
    /// </summary>
    [HttpGet("jobs")]
    [ProducesResponseType(typeof(ServiceResponse<List<DeliveryJobDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceResponse<List<DeliveryJobDto>>>> GetAssignedDeliveries()
    {
        var deliveryPartnerId = GetDeliveryPartnerId();
        var result = await _deliveryService.GetAssignedDeliveriesAsync(deliveryPartnerId);
        return Ok(result);
    }

    /// <summary>
    /// Accept a delivery job
    /// </summary>
    [HttpPost("jobs/{orderId}/accept")]
    [ProducesResponseType(typeof(ServiceResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceResponse>> AcceptDeliveryJob(Guid orderId)
    {
        var deliveryPartnerId = GetDeliveryPartnerId();
        var result = await _deliveryService.AcceptDeliveryJobAsync(deliveryPartnerId, orderId);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Update delivery status
    /// </summary>
    [HttpPut("jobs/status")]
    [ProducesResponseType(typeof(ServiceResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceResponse>> UpdateDeliveryStatus([FromForm] UpdateDeliveryStatusDto dto)
    {
        var deliveryPartnerId = GetDeliveryPartnerId();
        var result = await _deliveryService.UpdateDeliveryStatusAsync(deliveryPartnerId, dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Update live location during delivery
    /// </summary>
    [HttpPost("location")]
    [ProducesResponseType(typeof(ServiceResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceResponse>> UpdateLocation([FromBody] DeliveryLocationDto dto)
    {
        var deliveryPartnerId = GetDeliveryPartnerId();
        var result = await _deliveryService.UpdateLocationAsync(deliveryPartnerId, dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Get weekly earnings summary
    /// </summary>
    [HttpGet("earnings/weekly")]
    [ProducesResponseType(typeof(ServiceResponse<object>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ServiceResponse<object>>> GetWeeklyEarnings()
    {
        var deliveryPartnerId = GetDeliveryPartnerId();
        var result = await _deliveryService.GetWeeklyEarningsAsync(deliveryPartnerId);
        return Ok(result);
    }
}


