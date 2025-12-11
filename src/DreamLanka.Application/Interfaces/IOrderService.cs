using DreamLanka.Application.Common;
using DreamLanka.Application.DTOs.Order;

namespace DreamLanka.Application.Interfaces;

public interface IOrderService
{
    Task<ServiceResponse<OrderDto>> CreateOrderAsync(Guid customerId, CreateOrderDto dto);
    Task<ServiceResponse<OrderDto>> GetOrderByIdAsync(Guid orderId, Guid? userId = null);
    Task<ServiceResponse<List<OrderDto>>> GetCustomerOrdersAsync(Guid customerId);
    Task<ServiceResponse<List<OrderDto>>> GetVendorOrdersAsync(Guid vendorId);
    Task<ServiceResponse> AcceptOrderAsync(Guid vendorId, Guid orderId);
    Task<ServiceResponse> RejectOrderAsync(Guid vendorId, Guid orderId, string? reason);
    Task<ServiceResponse> UpdateOrderStatusAsync(Guid orderId, int status, string? notes = null);
    Task<ServiceResponse<OrderDto>> RepeatOrderAsync(Guid customerId, Guid previousOrderId);
}


