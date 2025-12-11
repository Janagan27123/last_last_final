using DreamLanka.Application.Interfaces;
using DreamLanka.Domain.Enums;
using DreamLanka.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DreamLanka.Infrastructure.Services;

public class PayoutService : IPayoutService
{
    private readonly ApplicationDbContext _context;
    private readonly IUnitOfWork _unitOfWork;

    public PayoutService(ApplicationDbContext context, IUnitOfWork unitOfWork)
    {
        _context = context;
        _unitOfWork = unitOfWork;
    }

    public async Task ProcessWeeklyPayoutsAsync()
    {
        var endDate = DateTime.UtcNow;
        var startDate = endDate.AddDays(-7);

        // Process vendor payouts
        var vendors = await _context.Users
            .Where(u => u.Role == UserRole.Vendor && u.Status == UserStatus.Active)
            .ToListAsync();

        foreach (var vendor in vendors)
        {
            var earnings = await CalculateVendorEarningsAsync(vendor.Id, startDate, endDate);
            
            if (earnings > 0)
            {
                var payout = new Domain.Entities.Payout
                {
                    UserId = vendor.Id,
                    Amount = earnings,
                    PayoutDate = DateTime.UtcNow,
                    Status = "Pending",
                    StartDate = startDate,
                    EndDate = endDate
                };

                await _unitOfWork.Payouts.AddAsync(payout);
            }
        }

        // Process delivery partner payouts
        var deliveryPartners = await _context.Users
            .Where(u => u.Role == UserRole.DeliveryPartner && u.Status == UserStatus.Active)
            .ToListAsync();

        foreach (var partner in deliveryPartners)
        {
            var earnings = await CalculateDeliveryPartnerEarningsAsync(partner.Id, startDate, endDate);
            
            if (earnings > 0)
            {
                var payout = new Domain.Entities.Payout
                {
                    UserId = partner.Id,
                    Amount = earnings,
                    PayoutDate = DateTime.UtcNow,
                    Status = "Pending",
                    StartDate = startDate,
                    EndDate = endDate
                };

                await _unitOfWork.Payouts.AddAsync(payout);
            }
        }

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<decimal> CalculateVendorEarningsAsync(Guid vendorId, DateTime startDate, DateTime endDate)
    {
        var orders = await _context.Orders
            .Where(o => o.VendorId == vendorId &&
                       o.Status == OrderStatus.Delivered &&
                       o.CreatedAt >= startDate &&
                       o.CreatedAt <= endDate)
            .ToListAsync();

        return orders.Sum(o => o.TotalAmount - (o.DiscountAmount ?? 0));
    }

    public async Task<decimal> CalculateDeliveryPartnerEarningsAsync(Guid deliveryPartnerId, DateTime startDate, DateTime endDate)
    {
        var orders = await _context.Orders
            .Where(o => o.DeliveryPartnerId == deliveryPartnerId &&
                       o.Status == OrderStatus.Delivered &&
                       o.CreatedAt >= startDate &&
                       o.CreatedAt <= endDate)
            .ToListAsync();

        // Assuming delivery fee is the earnings for delivery partners
        return orders.Sum(o => o.DeliveryFee ?? 0);
    }
}


