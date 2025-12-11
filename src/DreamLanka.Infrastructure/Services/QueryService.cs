using DreamLanka.Application.DTOs.Admin;
using DreamLanka.Application.Interfaces;
using DreamLanka.Domain.Entities;
using DreamLanka.Domain.Enums;
using DreamLanka.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DreamLanka.Infrastructure.Services;

public class QueryService : IQueryService
{
    private readonly ApplicationDbContext _context;

    public QueryService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Product?> GetProductWithDetailsAsync(Guid productId)
    {
        return await _context.Products
            .Include(p => p.Vendor)
            .Include(p => p.Category)
            .Include(p => p.ProductImages)
            .Include(p => p.Ratings)
            .FirstOrDefaultAsync(p => p.Id == productId && !p.IsDeleted);
    }

    public async Task<List<Product>> GetVendorProductsWithDetailsAsync(Guid vendorId)
    {
        return await _context.Products
            .Include(p => p.Vendor)
            .Include(p => p.Category)
            .Include(p => p.ProductImages)
            .Include(p => p.Ratings)
            .Where(p => p.VendorId == vendorId && !p.IsDeleted)
            .ToListAsync();
    }

    public async Task<List<Product>> GetAllProductsWithDetailsAsync(string? searchTerm, Guid? categoryId, decimal? minPrice, decimal? maxPrice)
    {
        var query = _context.Products
            .Include(p => p.Vendor)
            .Include(p => p.Category)
            .Include(p => p.ProductImages)
            .Include(p => p.Ratings)
            .Where(p => p.IsActive && !p.IsDeleted);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(p => p.Name.Contains(searchTerm) || p.Description.Contains(searchTerm));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == categoryId.Value);
        }

        if (minPrice.HasValue)
        {
            query = query.Where(p => p.Price >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            query = query.Where(p => p.Price <= maxPrice.Value);
        }

        return await query.OrderByDescending(p => p.IsPremium).ThenByDescending(p => p.CreatedAt).ToListAsync();
    }

    public async Task<Order?> GetOrderWithDetailsAsync(Guid orderId)
    {
        return await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.Vendor)
            .Include(o => o.DeliveryPartner)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                    .ThenInclude(p => p.ProductImages)
            .Include(o => o.Payment)
            .FirstOrDefaultAsync(o => o.Id == orderId && !o.IsDeleted);
    }

    public async Task<List<Order>> GetCustomerOrdersWithDetailsAsync(Guid customerId)
    {
        return await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.Vendor)
            .Include(o => o.DeliveryPartner)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                    .ThenInclude(p => p.ProductImages)
            .Include(o => o.Payment)
            .Where(o => o.CustomerId == customerId && !o.IsDeleted)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<Order>> GetVendorOrdersWithDetailsAsync(Guid vendorId)
    {
        return await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.Vendor)
            .Include(o => o.DeliveryPartner)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .Include(o => o.Payment)
            .Where(o => o.VendorId == vendorId && !o.IsDeleted)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<User>> GetPendingKYCUsersWithDetailsAsync()
    {
        return await _context.Users
            .Include(u => u.KYCDetail)
            .Where(u => u.Status == UserStatus.WaitingForAdminApproval && !u.IsDeleted)
            .ToListAsync();
    }

    public async Task<List<User>> GetAllUsersWithDetailsAsync()
    {
        return await _context.Users
            .Where(u => !u.IsDeleted)
            .ToListAsync();
    }

    public async Task<List<Order>> GetDeliveryPartnerOrdersWithDetailsAsync(Guid deliveryPartnerId)
    {
        return await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
            .Where(o => o.DeliveryPartnerId == deliveryPartnerId && !o.IsDeleted)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }

    public async Task<Order?> GetOrderForRepeatAsync(Guid orderId, Guid customerId)
    {
        return await _context.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.Id == orderId && o.CustomerId == customerId && !o.IsDeleted);
    }

    public async Task<DashboardStatsDto> GetDashboardStatsAsync()
    {
        var stats = new DashboardStatsDto
        {
            TotalUsers = await _context.Users.CountAsync(u => !u.IsDeleted),
            TotalVendors = await _context.Users.CountAsync(u => u.Role == UserRole.Vendor && !u.IsDeleted),
            TotalCustomers = await _context.Users.CountAsync(u => u.Role == UserRole.Customer && !u.IsDeleted),
            TotalDeliveryPartners = await _context.Users.CountAsync(u => u.Role == UserRole.DeliveryPartner && !u.IsDeleted),
            PendingKYCApprovals = await _context.Users.CountAsync(u => u.Status == UserStatus.WaitingForAdminApproval && !u.IsDeleted),
            TotalOrders = await _context.Orders.CountAsync(o => !o.IsDeleted),
            TotalRevenue = await _context.Payments
                .Where(p => p.Status == PaymentStatus.Completed)
                .SumAsync(p => (decimal?)p.Amount) ?? 0,
            ActiveProducts = await _context.Products.CountAsync(p => p.IsActive && !p.IsDeleted)
        };

        // Top vendors
        var topVendors = await _context.Orders
            .Include(o => o.Vendor)
            .Where(o => o.Status == OrderStatus.Delivered && !o.IsDeleted)
            .GroupBy(o => o.VendorId)
            .Select(g => new TopVendorDto
            {
                VendorId = g.Key ?? Guid.Empty,
                VendorName = g.First().Vendor != null ? $"{g.First().Vendor.FirstName} {g.First().Vendor.LastName}" : "",
                TotalRevenue = g.Sum(o => o.TotalAmount),
                TotalOrders = g.Count()
            })
            .OrderByDescending(v => v.TotalRevenue)
            .Take(10)
            .ToListAsync();

        stats.TopVendors = topVendors;

        // Recent orders
        var recentOrders = await _context.Orders
            .Include(o => o.Customer)
            .Where(o => !o.IsDeleted)
            .OrderByDescending(o => o.CreatedAt)
            .Take(10)
            .Select(o => new RecentOrderDto
            {
                OrderId = o.Id,
                OrderNumber = o.OrderNumber,
                CustomerName = $"{o.Customer.FirstName} {o.Customer.LastName}",
                Amount = o.TotalAmount,
                CreatedAt = o.CreatedAt
            })
            .ToListAsync();

        stats.RecentOrders = recentOrders;

        return stats;
    }
}


