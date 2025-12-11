using AutoMapper;
using DreamLanka.Application.Common;
using DreamLanka.Application.DTOs.Delivery;
using DreamLanka.Application.DTOs.Order;
using DreamLanka.Application.Interfaces;
using DreamLanka.Domain.Entities;
using DreamLanka.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace DreamLanka.Application.Services;

public class DeliveryService : IDeliveryService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFileStorageService _fileStorageService;
    private readonly IMapper _mapper;
    private readonly IQueryService _queryService;
    private readonly INotificationService _notificationService;
    private readonly ILogger<DeliveryService> _logger;

    public DeliveryService(
        IUnitOfWork unitOfWork,
        IFileStorageService fileStorageService,
        IMapper mapper,
        IQueryService queryService,
        INotificationService notificationService,
        ILogger<DeliveryService> logger)
    {
        _unitOfWork = unitOfWork;
        _fileStorageService = fileStorageService;
        _mapper = mapper;
        _queryService = queryService;
        _notificationService = notificationService;
        _logger = logger;
    }

    public async Task<ServiceResponse<List<DeliveryJobDto>>> GetAssignedDeliveriesAsync(Guid deliveryPartnerId)
    {
        try
        {
            var orders = await _queryService.GetDeliveryPartnerOrdersWithDetailsAsync(deliveryPartnerId);
            var activeOrders = orders.Where(o => o.Status != OrderStatus.Delivered && o.Status != OrderStatus.Cancelled).ToList();

            var deliveryJobs = activeOrders.Select(o => new DeliveryJobDto
            {
                OrderId = o.Id,
                OrderNumber = o.OrderNumber,
                Status = o.Status,
                CustomerName = $"{o.Customer.FirstName} {o.Customer.LastName}",
                CustomerPhone = o.Customer.PhoneNumber,
                DeliveryAddress = o.DeliveryAddress,
                TotalAmount = o.TotalAmount,
                ScheduledDeliveryDate = o.ScheduledDeliveryDate,
                Items = o.OrderItems.Select(oi => _mapper.Map<OrderItemDto>(oi)).ToList()
            }).ToList();

            return ServiceResponse<List<DeliveryJobDto>>.SuccessResult(deliveryJobs);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting assigned deliveries");
            return ServiceResponse<List<DeliveryJobDto>>.FailureResult("An error occurred");
        }
    }

    public async Task<ServiceResponse> AcceptDeliveryJobAsync(Guid deliveryPartnerId, Guid orderId)
    {
        try
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
            if (order == null)
            {
                return ServiceResponse.FailureResult("Order not found");
            }

            if (order.Status != OrderStatus.ReadyForPickup)
            {
                return ServiceResponse.FailureResult("Order is not ready for pickup");
            }

            order.DeliveryPartnerId = deliveryPartnerId;
            order.Status = OrderStatus.AssignedToDelivery;
            await _unitOfWork.Orders.UpdateAsync(order);

            var tracking = new OrderTracking
            {
                OrderId = orderId,
                Status = OrderStatus.AssignedToDelivery,
                Notes = "Delivery partner assigned"
            };
            await _unitOfWork.OrderTrackings.AddAsync(tracking);

            await _unitOfWork.SaveChangesAsync();

            await _notificationService.SendNotificationAsync(order.CustomerId, NotificationType.DeliveryAssigned,
                "Delivery Assigned", $"Your order {order.OrderNumber} has been assigned to a delivery partner");

            return ServiceResponse.SuccessResult("Delivery job accepted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error accepting delivery job");
            return ServiceResponse.FailureResult("An error occurred");
        }
    }

    public async Task<ServiceResponse> UpdateDeliveryStatusAsync(Guid deliveryPartnerId, UpdateDeliveryStatusDto dto)
    {
        try
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(dto.OrderId);
            if (order == null || order.DeliveryPartnerId != deliveryPartnerId)
            {
                return ServiceResponse.FailureResult("Order not found or unauthorized");
            }

            order.Status = dto.Status;
            
            if (dto.Status == OrderStatus.Delivered && dto.DeliveryPhoto != null)
            {
                var photoUrl = await _fileStorageService.UploadImageAsync(dto.DeliveryPhoto, "deliveries");
                order.DeliveryCompletionPhotoUrl = photoUrl;
            }

            await _unitOfWork.Orders.UpdateAsync(order);

            var tracking = new OrderTracking
            {
                OrderId = dto.OrderId,
                Status = dto.Status,
                Notes = dto.Notes ?? $"Status updated to {dto.Status}"
            };
            await _unitOfWork.OrderTrackings.AddAsync(tracking);

            await _unitOfWork.SaveChangesAsync();

            if (dto.Status == OrderStatus.Delivered)
            {
                await _notificationService.SendNotificationAsync(order.CustomerId, NotificationType.OrderDelivered,
                    "Order Delivered", $"Your order {order.OrderNumber} has been delivered");
            }

            return ServiceResponse.SuccessResult("Delivery status updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating delivery status");
            return ServiceResponse.FailureResult("An error occurred");
        }
    }

    public async Task<ServiceResponse> UpdateLocationAsync(Guid deliveryPartnerId, DeliveryLocationDto dto)
    {
        try
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(dto.OrderId);
            if (order == null || order.DeliveryPartnerId != deliveryPartnerId)
            {
                return ServiceResponse.FailureResult("Order not found or unauthorized");
            }

            var location = new DeliveryLocation
            {
                OrderId = dto.OrderId,
                DeliveryPartnerId = deliveryPartnerId,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                Timestamp = DateTime.UtcNow
            };

            await _unitOfWork.DeliveryLocations.AddAsync(location);
            await _unitOfWork.SaveChangesAsync();

            return ServiceResponse.SuccessResult("Location updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating location");
            return ServiceResponse.FailureResult("An error occurred");
        }
    }

    public async Task<ServiceResponse<object>> GetWeeklyEarningsAsync(Guid deliveryPartnerId)
    {
        try
        {
            var endDate = DateTime.UtcNow;
            var startDate = endDate.AddDays(-7);

            var allOrders = await _queryService.GetDeliveryPartnerOrdersWithDetailsAsync(deliveryPartnerId);
            var orders = allOrders.Where(o => o.Status == OrderStatus.Delivered &&
                                             o.CreatedAt >= startDate &&
                                             o.CreatedAt <= endDate).ToList();

            var totalEarnings = orders.Sum(o => o.DeliveryFee ?? 0);
            var totalDeliveries = orders.Count;

            return ServiceResponse<object>.SuccessResult(new
            {
                StartDate = startDate,
                EndDate = endDate,
                TotalEarnings = totalEarnings,
                TotalDeliveries = totalDeliveries,
                AverageEarningPerDelivery = totalDeliveries > 0 ? totalEarnings / totalDeliveries : 0
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting weekly earnings");
            return ServiceResponse<object>.FailureResult("An error occurred");
        }
    }
}

