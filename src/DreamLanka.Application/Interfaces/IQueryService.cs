using DreamLanka.Application.DTOs.Admin;
using DreamLanka.Application.DTOs.Order;
using DreamLanka.Application.DTOs.Product;
using DreamLanka.Application.DTOs.User;
using DreamLanka.Domain.Entities;
using DreamLanka.Domain.Enums;

namespace DreamLanka.Application.Interfaces;

public interface IQueryService
{
    Task<Product?> GetProductWithDetailsAsync(Guid productId);
    Task<List<Product>> GetVendorProductsWithDetailsAsync(Guid vendorId);
    Task<List<Product>> GetAllProductsWithDetailsAsync(string? searchTerm, Guid? categoryId, decimal? minPrice, decimal? maxPrice);
    Task<Order?> GetOrderWithDetailsAsync(Guid orderId);
    Task<List<Order>> GetCustomerOrdersWithDetailsAsync(Guid customerId);
    Task<List<Order>> GetVendorOrdersWithDetailsAsync(Guid vendorId);
    Task<List<User>> GetPendingKYCUsersWithDetailsAsync();
    Task<List<User>> GetAllUsersWithDetailsAsync();
    Task<List<Order>> GetDeliveryPartnerOrdersWithDetailsAsync(Guid deliveryPartnerId);
    Task<Order?> GetOrderForRepeatAsync(Guid orderId, Guid customerId);
    Task<DashboardStatsDto> GetDashboardStatsAsync();
}

