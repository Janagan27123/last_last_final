# DreamLanka Database Schema

## Entity Relationship Diagram

```
┌─────────────┐
│    User     │
├─────────────┤
│ Id (PK)     │
│ FirstName   │
│ LastName    │
│ Email       │
│ PhoneNumber │
│ PasswordHash│
│ Role        │
│ Status      │
└──────┬──────┘
       │
       ├─────────────────┬──────────────────┬─────────────────┐
       │                 │                  │                 │
┌──────▼──────┐  ┌───────▼──────┐  ┌───────▼──────┐  ┌──────▼──────┐
│ KYCDetail   │  │ BankDetail   │  │   Product    │  │    Order    │
├─────────────┤  ├──────────────┤  ├──────────────┤  ├─────────────┤
│ UserId (FK) │  │ UserId (FK)  │  │ VendorId(FK) │  │ CustomerId  │
│ NICFront    │  │ BankName     │  │ CategoryId   │  │ VendorId    │
│ NICBack     │  │ AccountNo    │  │ Name         │  │ DeliveryId  │
│ Selfie      │  │ HolderName   │  │ Price        │  │ Status      │
│ AddressProof│  │ Branch       │  │ Stock        │  │ TotalAmount │
└─────────────┘  └──────────────┘  └──────┬───────┘  └──────┬──────┘
                                           │                 │
                                    ┌──────▼──────┐  ┌──────▼──────┐
                                    │ProductImage │  │ OrderItem   │
                                    ├─────────────┤  ├─────────────┤
                                    │ ProductId   │  │ OrderId     │
                                    │ ImageUrl    │  │ ProductId   │
                                    │ IsPrimary   │  │ Quantity    │
                                    └─────────────┘  │ UnitPrice   │
                                                     └─────────────┘
```

## Tables

### Users
- Primary key: Id (Guid)
- Unique indexes: Email, PhoneNumber
- Status: PendingKYC, WaitingForAdminApproval, Active, Rejected, Suspended
- Role: Admin, Vendor, Customer, DeliveryPartner

### Products
- Primary key: Id (Guid)
- Foreign keys: VendorId → Users, CategoryId → ProductCategories
- Indexes: VendorId, CategoryId, IsActive, IsPremium

### Orders
- Primary key: Id (Guid)
- Foreign keys: CustomerId → Users, VendorId → Users, DeliveryPartnerId → Users
- Unique: OrderNumber
- Status: Pending, Confirmed, Processing, ReadyForPickup, AssignedToDelivery, PickedUp, InTransit, Delivered, Cancelled, Rejected

### Payments
- Primary key: Id (Guid)
- Foreign key: OrderId → Orders
- Status: Pending, Completed, Failed, Refunded

### KYCDetails
- Primary key: Id (Guid)
- Foreign key: UserId → Users (1:1)

### BankDetails
- Primary key: Id (Guid)
- Foreign key: UserId → Users (1:1)

### ProductCategories
- Primary key: Id (Guid)

### OrderItems
- Primary key: Id (Guid)
- Foreign keys: OrderId → Orders, ProductId → Products

### OrderTracking
- Primary key: Id (Guid)
- Foreign key: OrderId → Orders

### Ratings
- Primary key: Id (Guid)
- Foreign keys: UserId → Users, ProductId → Products, OrderId → Orders

### Reviews
- Primary key: Id (Guid)
- Foreign keys: UserId → Users, ProductId → Products, OrderId → Orders

### Subscriptions
- Primary key: Id (Guid)
- Foreign key: UserId → Users
- Plan: Free, Premium

### Payouts
- Primary key: Id (Guid)
- Foreign key: UserId → Users

### Notifications
- Primary key: Id (Guid)
- Foreign key: UserId → Users

### DeliveryLocations
- Primary key: Id (Guid)
- Foreign keys: OrderId → Orders, DeliveryPartnerId → Users

### OTPRequests
- Primary key: Id (Guid)
- Foreign key: UserId → Users

### AuditLogs
- Primary key: Id (Guid)
- Foreign key: UserId → Users (nullable)

### Promotions
- Primary key: Id (Guid)
- Foreign key: SpecificUserId → Users (nullable)

## Indexes

1. **Users**: Email (unique), PhoneNumber (unique)
2. **Products**: VendorId, CategoryId, (IsActive, IsPremium)
3. **Orders**: OrderNumber (unique), CustomerId, VendorId, DeliveryPartnerId, Status
4. **Payments**: OrderId, TransactionId
5. **OTPRequests**: UserId, (UserId, Type, IsUsed, ExpiresAt)

## Relationships

- User 1:1 KYCDetail
- User 1:1 BankDetail
- User 1:N Products (as Vendor)
- User 1:N Orders (as Customer)
- User 1:N Orders (as DeliveryPartner)
- Product 1:N ProductImages
- Product 1:N OrderItems
- Order 1:N OrderItems
- Order 1:N OrderTrackings
- Order 1:1 Payment
- User 1:N Ratings
- User 1:N Reviews
- User 1:N Subscriptions
- User 1:N Payouts
- User 1:N Notifications
- Order 1:N DeliveryLocations

## Soft Delete

All entities inherit from `BaseEntity` which includes:
- `IsDeleted` (bool) - Soft delete flag
- Global query filters applied in DbContext

## Audit Fields

All entities include:
- `Id` (Guid) - Primary key
- `CreatedAt` (DateTime) - Creation timestamp
- `UpdatedAt` (DateTime?) - Last update timestamp
- `IsDeleted` (bool) - Soft delete flag


