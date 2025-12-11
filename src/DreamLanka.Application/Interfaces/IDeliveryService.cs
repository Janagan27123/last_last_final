using DreamLanka.Application.Common;
using DreamLanka.Application.DTOs.Delivery;

namespace DreamLanka.Application.Interfaces;

public interface IDeliveryService
{
    Task<ServiceResponse<List<DeliveryJobDto>>> GetAssignedDeliveriesAsync(Guid deliveryPartnerId);
    Task<ServiceResponse> AcceptDeliveryJobAsync(Guid deliveryPartnerId, Guid orderId);
    Task<ServiceResponse> UpdateDeliveryStatusAsync(Guid deliveryPartnerId, UpdateDeliveryStatusDto dto);
    Task<ServiceResponse> UpdateLocationAsync(Guid deliveryPartnerId, DeliveryLocationDto dto);
    Task<ServiceResponse<object>> GetWeeklyEarningsAsync(Guid deliveryPartnerId);
}


