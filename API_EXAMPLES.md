# DreamLanka API Examples

## Authentication Examples

### 1. Register a Vendor
```http
POST /api/auth/register
Content-Type: application/json

{
  "firstName": "John",
  "lastName": "Doe",
  "email": "vendor@example.com",
  "phoneNumber": "+94771234567",
  "password": "SecurePass123!",
  "role": 2
}
```

**Response:**
```json
{
  "success": true,
  "message": "Registration successful",
  "data": {
    "userId": "guid-here",
    "email": "vendor@example.com",
    "message": "Registration successful. Please verify your email with the OTP sent to your email."
  }
}
```

### 2. Verify OTP
```http
POST /api/auth/verify-otp
Content-Type: application/json

{
  "email": "vendor@example.com",
  "otpCode": "123456",
  "type": 1
}
```

### 3. Login
```http
POST /api/auth/login
Content-Type: application/json

{
  "email": "vendor@example.com",
  "password": "SecurePass123!"
}
```

**Response:**
```json
{
  "success": true,
  "message": "Login successful",
  "data": {
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "refreshToken": "refresh-token-here",
    "tokenExpiry": "2024-01-01T12:00:00Z",
    "user": {
      "id": "guid-here",
      "firstName": "John",
      "lastName": "Doe",
      "email": "vendor@example.com",
      "phoneNumber": "+94771234567",
      "role": 2,
      "status": 2
    }
  }
}
```

## User Management Examples

### 4. Upload KYC Documents
```http
POST /api/users/kyc
Authorization: Bearer {token}
Content-Type: multipart/form-data

NICFrontPhoto: [file]
NICBackPhoto: [file]
SelfiePhoto: [file]
AddressProof: [file]
```

### 5. Add Bank Details
```http
POST /api/users/bank-details
Authorization: Bearer {token}
Content-Type: application/json

{
  "bankName": "Commercial Bank",
  "accountNumber": "1234567890",
  "accountHolderName": "John Doe",
  "branchName": "Colombo",
  "swiftCode": "CBLKLKLX"
}
```

## Product Management Examples

### 6. Create Product (Vendor)
```http
POST /api/products
Authorization: Bearer {token}
Content-Type: multipart/form-data

CategoryId: guid-here
Name: Fresh Tomatoes
Description: Organic tomatoes from local farm
Price: 250.00
StockQuantity: 100
Unit: kg
DiscountPercentage: 10
Images: [file1, file2, file3]
```

### 7. Get All Products (Public)
```http
GET /api/products?searchTerm=tomatoes&categoryId=guid&minPrice=100&maxPrice=500
```

**Response:**
```json
{
  "success": true,
  "data": [
    {
      "id": "guid-here",
      "vendorId": "guid-here",
      "vendorName": "John Doe",
      "categoryId": "guid-here",
      "categoryName": "Vegetables",
      "name": "Fresh Tomatoes",
      "description": "Organic tomatoes",
      "price": 250.00,
      "stockQuantity": 100,
      "unit": "kg",
      "isActive": true,
      "isPremium": false,
      "discountPercentage": 10,
      "averageRating": 4.5,
      "totalRatings": 20,
      "imageUrls": ["/uploads/products/image1.jpg"],
      "createdAt": "2024-01-01T10:00:00Z"
    }
  ]
}
```

### 8. Update Stock
```http
PUT /api/products/{productId}/stock
Authorization: Bearer {token}
Content-Type: application/json

{
  "quantity": 150
}
```

## Order Management Examples

### 9. Create Order (Customer)
```http
POST /api/orders
Authorization: Bearer {token}
Content-Type: application/json

{
  "vendorId": "guid-here",
  "items": [
    {
      "productId": "guid-here",
      "quantity": 5
    }
  ],
  "paymentMethod": 1,
  "scheduledDeliveryDate": "2024-01-15T14:00:00Z",
  "deliveryAddress": "123 Main Street, Colombo",
  "deliveryNotes": "Please deliver before 3 PM",
  "isBulkOrder": false,
  "promotionCode": "DISCOUNT10"
}
```

**Response:**
```json
{
  "success": true,
  "message": "Order created successfully",
  "data": {
    "id": "guid-here",
    "orderNumber": "ORD-20240101-ABC12345",
    "customerId": "guid-here",
    "customerName": "Jane Smith",
    "vendorId": "guid-here",
    "vendorName": "John Doe",
    "status": 1,
    "totalAmount": 1125.00,
    "deliveryFee": 50.00,
    "discountAmount": 125.00,
    "paymentMethod": 1,
    "paymentStatus": 1,
    "deliveryAddress": "123 Main Street, Colombo",
    "orderItems": [
      {
        "id": "guid-here",
        "productId": "guid-here",
        "productName": "Fresh Tomatoes",
        "quantity": 5,
        "unitPrice": 225.00,
        "totalPrice": 1125.00
      }
    ],
    "createdAt": "2024-01-01T12:00:00Z"
  }
}
```

### 10. Accept Order (Vendor)
```http
POST /api/orders/{orderId}/accept
Authorization: Bearer {token}
```

### 11. Get Customer Orders
```http
GET /api/orders/customer/my-orders
Authorization: Bearer {token}
```

## Admin Examples

### 12. Get Dashboard Stats
```http
GET /api/admin/dashboard/stats
Authorization: Bearer {admin-token}
```

**Response:**
```json
{
  "success": true,
  "data": {
    "totalUsers": 150,
    "totalVendors": 50,
    "totalCustomers": 80,
    "totalDeliveryPartners": 20,
    "pendingKYCApprovals": 5,
    "totalOrders": 500,
    "totalRevenue": 250000.00,
    "activeProducts": 200,
    "topVendors": [
      {
        "vendorId": "guid-here",
        "vendorName": "John Doe",
        "totalRevenue": 50000.00,
        "totalOrders": 100
      }
    ],
    "recentOrders": [...]
  }
}
```

### 13. Review KYC
```http
POST /api/admin/kyc/review
Authorization: Bearer {admin-token}
Content-Type: application/json

{
  "userId": "guid-here",
  "isApproved": true,
  "adminNotes": "All documents verified and approved"
}
```

## Delivery Partner Examples

### 14. Get Assigned Deliveries
```http
GET /api/delivery/jobs
Authorization: Bearer {delivery-token}
```

### 15. Update Delivery Status
```http
PUT /api/delivery/jobs/status
Authorization: Bearer {delivery-token}
Content-Type: multipart/form-data

OrderId: guid-here
Status: 8
Notes: Delivered successfully
DeliveryPhoto: [file]
```

### 16. Update Live Location
```http
POST /api/delivery/location
Authorization: Bearer {delivery-token}
Content-Type: application/json

{
  "orderId": "guid-here",
  "latitude": 6.9271,
  "longitude": 79.8612,
  "timestamp": "2024-01-01T14:30:00Z"
}
```

### 17. Get Weekly Earnings
```http
GET /api/delivery/earnings/weekly
Authorization: Bearer {delivery-token}
```

**Response:**
```json
{
  "success": true,
  "data": {
    "startDate": "2024-01-01T00:00:00Z",
    "endDate": "2024-01-08T00:00:00Z",
    "totalEarnings": 5000.00,
    "totalDeliveries": 25,
    "averageEarningPerDelivery": 200.00
  }
}
```

## Error Response Format

All error responses follow this format:
```json
{
  "success": false,
  "message": "Error message",
  "errors": [
    "Error detail 1",
    "Error detail 2"
  ]
}
```

## Authentication Header

For protected endpoints, include the JWT token in the Authorization header:
```
Authorization: Bearer {your-jwt-token}
```

## Role Values

- Admin: 1
- Vendor: 2
- Customer: 3
- DeliveryPartner: 4

## Order Status Values

- Pending: 1
- Confirmed: 2
- Processing: 3
- ReadyForPickup: 4
- AssignedToDelivery: 5
- PickedUp: 6
- InTransit: 7
- Delivered: 8
- Cancelled: 9
- Rejected: 10

## Payment Method Values

- CashOnDelivery: 1
- Card: 2
- BankTransfer: 3


