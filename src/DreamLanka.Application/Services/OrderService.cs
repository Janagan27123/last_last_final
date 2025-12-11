using AutoMapper;
using DreamLanka.Application.Common;
using DreamLanka.Application.DTOs.Order;
using DreamLanka.Application.Interfaces;
using DreamLanka.Domain.Entities;
using DreamLanka.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace DreamLanka.Application.Services;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IQueryService _queryService;
    private readonly IPaymentService _paymentService;
    private readonly INotificationService _notificationService;
    private readonly ILogger<OrderService> _logger;

    public OrderService(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IQueryService queryService,
        IPaymentService paymentService,
        INotificationService notificationService,
        ILogger<OrderService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _queryService = queryService;
        _paymentService = paymentService;
        _notificationService = notificationService;
        _logger = logger;
    }

    public async Task<ServiceResponse<OrderDto>> CreateOrderAsync(Guid customerId, CreateOrderDto dto)
    {
        try
        {
            await _unitOfWork.BeginTransactionAsync();

            var customer = await _unitOfWork.Users.GetByIdAsync(customerId);
            if (customer == null || customer.Role != UserRole.Customer)
            {
                return ServiceResponse<OrderDto>.FailureResult("Customer not found");
            }

            var vendor = await _unitOfWork.Users.GetByIdAsync(dto.VendorId);
            if (vendor == null || vendor.Role != UserRole.Vendor)
            {
                return ServiceResponse<OrderDto>.FailureResult("Vendor not found");
            }

            var orderNumber = $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
            var order = new Order
            {
                OrderNumber = orderNumber,
                CustomerId = customerId,
                VendorId = dto.VendorId,
                Status = OrderStatus.Pending,
                PaymentMethod = dto.PaymentMethod,
                ScheduledDeliveryDate = dto.ScheduledDeliveryDate,
                DeliveryAddress = dto.DeliveryAddress,
                DeliveryNotes = dto.DeliveryNotes,
                IsBulkOrder = dto.IsBulkOrder
            };

            decimal totalAmount = 0;

            foreach (var itemDto in dto.Items)
            {
                var product = await _unitOfWork.Products.GetByIdAsync(itemDto.ProductId);
                if (product == null || product.VendorId != dto.VendorId)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    return ServiceResponse<OrderDto>.FailureResult($"Product {itemDto.ProductId} not found");
                }

                if (product.StockQuantity < itemDto.Quantity)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    return ServiceResponse<OrderDto>.FailureResult($"Insufficient stock for product {product.Name}");
                }

                var unitPrice = product.Price;
                if (product.DiscountPercentage.HasValue)
                {
                    unitPrice = product.Price * (1 - product.DiscountPercentage.Value / 100);
                }

                var itemTotal = unitPrice * itemDto.Quantity;
                totalAmount += itemTotal;

                var orderItem = new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = itemDto.ProductId,
                    Quantity = itemDto.Quantity,
                    UnitPrice = unitPrice,
                    TotalPrice = itemTotal
                };

                await _unitOfWork.OrderItems.AddAsync(orderItem);

                // Update stock
                product.StockQuantity -= itemDto.Quantity;
                await _unitOfWork.Products.UpdateAsync(product);
            }

            // Apply promotion if provided
            if (!string.IsNullOrWhiteSpace(dto.PromotionCode))
            {
                var promotions = await _unitOfWork.Promotions.FindAsync(p => 
                    p.Code == dto.PromotionCode && 
                    p.IsActive && 
                    p.StartDate <= DateTime.UtcNow && 
                    p.EndDate >= DateTime.UtcNow &&
                    (p.IsForAllUsers || p.SpecificUserId == customerId));

                var promotion = promotions.FirstOrDefault();
                if (promotion != null && promotion.UsedCount < (promotion.UsageLimit ?? int.MaxValue))
                {
                    if (totalAmount >= (promotion.MinOrderAmount ?? 0))
                    {
                        var discount = totalAmount * (promotion.DiscountPercentage / 100);
                        if (promotion.MaxDiscountAmount.HasValue && discount > promotion.MaxDiscountAmount.Value)
                        {
                            discount = promotion.MaxDiscountAmount.Value;
                        }
                        order.DiscountAmount = discount;
                        totalAmount -= discount;
                        promotion.UsedCount++;
                        await _unitOfWork.Promotions.UpdateAsync(promotion);
                    }
                }
            }

            order.TotalAmount = totalAmount;
            order.DeliveryFee = dto.IsBulkOrder ? 0 : 50; // Example delivery fee
            order.TotalAmount += order.DeliveryFee ?? 0;

            await _unitOfWork.Orders.AddAsync(order);

            // Create payment record
            if (dto.PaymentMethod == PaymentMethod.Card)
            {
                // Process card payment
                var paymentResult = await _paymentService.ProcessCardPaymentAsync(order.TotalAmount, "", order.Id.ToString());
                // Handle payment result
            }

            var payment = new Payment
            {
                OrderId = order.Id,
                TransactionId = Guid.NewGuid().ToString(),
                Amount = order.TotalAmount,
                PaymentMethod = dto.PaymentMethod,
                Status = dto.PaymentMethod == PaymentMethod.CashOnDelivery ? PaymentStatus.Pending : PaymentStatus.Completed,
                PaidAt = dto.PaymentMethod == PaymentMethod.CashOnDelivery ? null : DateTime.UtcNow
            };

            await _unitOfWork.Payments.AddAsync(payment);

            // Create order tracking
            var tracking = new OrderTracking
            {
                OrderId = order.Id,
                Status = OrderStatus.Pending,
                Notes = "Order created"
            };
            await _unitOfWork.OrderTrackings.AddAsync(tracking);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();

            // Send notifications
            await _notificationService.SendNotificationAsync(vendor.Id, NotificationType.OrderPlaced, 
                "New Order", $"You have received a new order: {orderNumber}");

            var orderDto = await GetOrderDtoAsync(order.Id);
            return ServiceResponse<OrderDto>.SuccessResult(orderDto, "Order created successfully");
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            _logger.LogError(ex, "Error creating order");
            return ServiceResponse<OrderDto>.FailureResult("An error occurred");
        }
    }

    public async Task<ServiceResponse<OrderDto>> GetOrderByIdAsync(Guid orderId, Guid? userId = null)
    {
        try
        {
            var orderDto = await GetOrderDtoAsync(orderId);
            if (orderDto == null)
            {
                return ServiceResponse<OrderDto>.FailureResult("Order not found");
            }

            if (userId.HasValue && orderDto.CustomerId != userId && orderDto.VendorId != userId && orderDto.DeliveryPartnerId != userId)
            {
                return ServiceResponse<OrderDto>.FailureResult("Unauthorized");
            }

            return ServiceResponse<OrderDto>.SuccessResult(orderDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting order");
            return ServiceResponse<OrderDto>.FailureResult("An error occurred");
        }
    }

    public async Task<ServiceResponse<List<OrderDto>>> GetCustomerOrdersAsync(Guid customerId)
    {
        try
        {
            var orders = await _queryService.GetCustomerOrdersWithDetailsAsync(customerId);
            var orderDtos = orders.Select(o => _mapper.Map<OrderDto>(o)).ToList();
            return ServiceResponse<List<OrderDto>>.SuccessResult(orderDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting customer orders");
            return ServiceResponse<List<OrderDto>>.FailureResult("An error occurred");
        }
    }

    public async Task<ServiceResponse<List<OrderDto>>> GetVendorOrdersAsync(Guid vendorId)
    {
        try
        {
            var orders = await _queryService.GetVendorOrdersWithDetailsAsync(vendorId);
            var orderDtos = orders.Select(o => _mapper.Map<OrderDto>(o)).ToList();
            return ServiceResponse<List<OrderDto>>.SuccessResult(orderDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting vendor orders");
            return ServiceResponse<List<OrderDto>>.FailureResult("An error occurred");
        }
    }

    public async Task<ServiceResponse> AcceptOrderAsync(Guid vendorId, Guid orderId)
    {
        try
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
            if (order == null || order.VendorId != vendorId)
            {
                return ServiceResponse.FailureResult("Order not found");
            }

            if (order.Status != OrderStatus.Pending)
            {
                return ServiceResponse.FailureResult("Order cannot be accepted in current status");
            }

            order.Status = OrderStatus.Confirmed;
            await _unitOfWork.Orders.UpdateAsync(order);

            var tracking = new OrderTracking
            {
                OrderId = orderId,
                Status = OrderStatus.Confirmed,
                Notes = "Order confirmed by vendor"
            };
            await _unitOfWork.OrderTrackings.AddAsync(tracking);

            await _unitOfWork.SaveChangesAsync();

            await _notificationService.SendNotificationAsync(order.CustomerId, NotificationType.OrderConfirmed,
                "Order Confirmed", $"Your order {order.OrderNumber} has been confirmed");

            return ServiceResponse.SuccessResult("Order accepted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error accepting order");
            return ServiceResponse.FailureResult("An error occurred");
        }
    }

    public async Task<ServiceResponse> RejectOrderAsync(Guid vendorId, Guid orderId, string? reason)
    {
        try
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
            if (order == null || order.VendorId != vendorId)
            {
                return ServiceResponse.FailureResult("Order not found");
            }

            if (order.Status != OrderStatus.Pending)
            {
                return ServiceResponse.FailureResult("Order cannot be rejected in current status");
            }

            order.Status = OrderStatus.Rejected;
            await _unitOfWork.Orders.UpdateAsync(order);

            var tracking = new OrderTracking
            {
                OrderId = orderId,
                Status = OrderStatus.Rejected,
                Notes = $"Order rejected: {reason ?? "No reason provided"}"
            };
            await _unitOfWork.OrderTrackings.AddAsync(tracking);

            // Restore stock
            var orderItems = await _unitOfWork.OrderItems.FindAsync(oi => oi.OrderId == orderId);
            foreach (var item in orderItems)
            {
                var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);
                if (product != null)
                {
                    product.StockQuantity += item.Quantity;
                    await _unitOfWork.Products.UpdateAsync(product);
                }
            }

            await _unitOfWork.SaveChangesAsync();

            await _notificationService.SendNotificationAsync(order.CustomerId, NotificationType.General,
                "Order Rejected", $"Your order {order.OrderNumber} has been rejected");

            return ServiceResponse.SuccessResult("Order rejected successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error rejecting order");
            return ServiceResponse.FailureResult("An error occurred");
        }
    }

    public async Task<ServiceResponse> UpdateOrderStatusAsync(Guid orderId, int status, string? notes = null)
    {
        try
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
            if (order == null)
            {
                return ServiceResponse.FailureResult("Order not found");
            }

            order.Status = (OrderStatus)status;
            await _unitOfWork.Orders.UpdateAsync(order);

            var tracking = new OrderTracking
            {
                OrderId = orderId,
                Status = (OrderStatus)status,
                Notes = notes ?? $"Order status updated to {(OrderStatus)status}"
            };
            await _unitOfWork.OrderTrackings.AddAsync(tracking);

            await _unitOfWork.SaveChangesAsync();

            return ServiceResponse.SuccessResult("Order status updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating order status");
            return ServiceResponse.FailureResult("An error occurred");
        }
    }

    public async Task<ServiceResponse<OrderDto>> RepeatOrderAsync(Guid customerId, Guid previousOrderId)
    {
        try
        {
            var previousOrder = await _queryService.GetOrderForRepeatAsync(previousOrderId, customerId);

            if (previousOrder == null)
            {
                return ServiceResponse<OrderDto>.FailureResult("Previous order not found");
            }

            var createOrderDto = new CreateOrderDto
            {
                VendorId = previousOrder.VendorId ?? Guid.Empty,
                PaymentMethod = previousOrder.PaymentMethod,
                DeliveryAddress = previousOrder.DeliveryAddress,
                DeliveryNotes = previousOrder.DeliveryNotes,
                IsBulkOrder = previousOrder.IsBulkOrder,
                Items = previousOrder.OrderItems.Select(oi => new OrderItemCreateDto
                {
                    ProductId = oi.ProductId,
                    Quantity = oi.Quantity
                }).ToList()
            };

            return await CreateOrderAsync(customerId, createOrderDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error repeating order");
            return ServiceResponse<OrderDto>.FailureResult("An error occurred");
        }
    }

    private async Task<OrderDto?> GetOrderDtoAsync(Guid orderId)
    {
        var order = await _queryService.GetOrderWithDetailsAsync(orderId);
        return order != null ? _mapper.Map<OrderDto>(order) : null;
    }
}

