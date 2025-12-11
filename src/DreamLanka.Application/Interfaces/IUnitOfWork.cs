namespace DreamLanka.Application.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IRepository<Domain.Entities.User> Users { get; }
    IRepository<Domain.Entities.Product> Products { get; }
    IRepository<Domain.Entities.Order> Orders { get; }
    IRepository<Domain.Entities.ProductCategory> ProductCategories { get; }
    IRepository<Domain.Entities.KYCDetail> KYCDetails { get; }
    IRepository<Domain.Entities.BankDetail> BankDetails { get; }
    IRepository<Domain.Entities.OTPRequest> OTPRequests { get; }
    IRepository<Domain.Entities.Payment> Payments { get; }
    IRepository<Domain.Entities.Rating> Ratings { get; }
    IRepository<Domain.Entities.Review> Reviews { get; }
    IRepository<Domain.Entities.Subscription> Subscriptions { get; }
    IRepository<Domain.Entities.Payout> Payouts { get; }
    IRepository<Domain.Entities.Notification> Notifications { get; }
    IRepository<Domain.Entities.DeliveryLocation> DeliveryLocations { get; }
    IRepository<Domain.Entities.AuditLog> AuditLogs { get; }
    IRepository<Domain.Entities.Promotion> Promotions { get; }
    IRepository<Domain.Entities.OrderItem> OrderItems { get; }
    IRepository<Domain.Entities.OrderTracking> OrderTrackings { get; }
    IRepository<Domain.Entities.ProductImage> ProductImages { get; }
    IRepository<Domain.Entities.UserRoleMapping> UserRoleMappings { get; }

    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}

