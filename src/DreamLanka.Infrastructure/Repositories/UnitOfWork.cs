using DreamLanka.Application.Interfaces;
using DreamLanka.Domain.Entities;
using DreamLanka.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Storage;

namespace DreamLanka.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IDbContextTransaction? _transaction;

    private IRepository<User>? _users;
    private IRepository<Product>? _products;
    private IRepository<Order>? _orders;
    private IRepository<ProductCategory>? _productCategories;
    private IRepository<KYCDetail>? _kycDetails;
    private IRepository<BankDetail>? _bankDetails;
    private IRepository<OTPRequest>? _otpRequests;
    private IRepository<Payment>? _payments;
    private IRepository<Rating>? _ratings;
    private IRepository<Review>? _reviews;
    private IRepository<Subscription>? _subscriptions;
    private IRepository<Payout>? _payouts;
    private IRepository<Notification>? _notifications;
    private IRepository<DeliveryLocation>? _deliveryLocations;
    private IRepository<AuditLog>? _auditLogs;
    private IRepository<Promotion>? _promotions;
    private IRepository<OrderItem>? _orderItems;
    private IRepository<OrderTracking>? _orderTrackings;
    private IRepository<ProductImage>? _productImages;
    private IRepository<UserRoleMapping>? _userRoleMappings;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
    }

    public IRepository<User> Users => _users ??= new Repository<User>(_context);
    public IRepository<Product> Products => _products ??= new Repository<Product>(_context);
    public IRepository<Order> Orders => _orders ??= new Repository<Order>(_context);
    public IRepository<ProductCategory> ProductCategories => _productCategories ??= new Repository<ProductCategory>(_context);
    public IRepository<KYCDetail> KYCDetails => _kycDetails ??= new Repository<KYCDetail>(_context);
    public IRepository<BankDetail> BankDetails => _bankDetails ??= new Repository<BankDetail>(_context);
    public IRepository<OTPRequest> OTPRequests => _otpRequests ??= new Repository<OTPRequest>(_context);
    public IRepository<Payment> Payments => _payments ??= new Repository<Payment>(_context);
    public IRepository<Rating> Ratings => _ratings ??= new Repository<Rating>(_context);
    public IRepository<Review> Reviews => _reviews ??= new Repository<Review>(_context);
    public IRepository<Subscription> Subscriptions => _subscriptions ??= new Repository<Subscription>(_context);
    public IRepository<Payout> Payouts => _payouts ??= new Repository<Payout>(_context);
    public IRepository<Notification> Notifications => _notifications ??= new Repository<Notification>(_context);
    public IRepository<DeliveryLocation> DeliveryLocations => _deliveryLocations ??= new Repository<DeliveryLocation>(_context);
    public IRepository<AuditLog> AuditLogs => _auditLogs ??= new Repository<AuditLog>(_context);
    public IRepository<Promotion> Promotions => _promotions ??= new Repository<Promotion>(_context);
    public IRepository<OrderItem> OrderItems => _orderItems ??= new Repository<OrderItem>(_context);
    public IRepository<OrderTracking> OrderTrackings => _orderTrackings ??= new Repository<OrderTracking>(_context);
    public IRepository<ProductImage> ProductImages => _productImages ??= new Repository<ProductImage>(_context);
    public IRepository<UserRoleMapping> UserRoleMappings => _userRoleMappings ??= new Repository<UserRoleMapping>(_context);

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}

