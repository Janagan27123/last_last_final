namespace DreamLanka.Application.Interfaces;

public interface IPayoutService
{
    Task ProcessWeeklyPayoutsAsync();
    Task<decimal> CalculateVendorEarningsAsync(Guid vendorId, DateTime startDate, DateTime endDate);
    Task<decimal> CalculateDeliveryPartnerEarningsAsync(Guid deliveryPartnerId, DateTime startDate, DateTime endDate);
}


