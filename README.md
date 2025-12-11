# DreamLanka - Multi-Sided Marketplace Backend

A comprehensive ASP.NET Core Web API backend for a multi-sided marketplace connecting vendors (farmers, fishermen), customers (hotels, restaurants, wedding halls, local people), and delivery partners.

## 🏗️ Architecture

This project follows **Clean Architecture** principles with the following layers:

- **DreamLanka.Domain**: Entities, Enums, Domain Models
- **DreamLanka.Application**: DTOs, Interfaces, Services, AutoMapper, Validators
- **DreamLanka.Infrastructure**: EF Core, Repositories, External Services, Background Services
- **DreamLanka.API**: Controllers, Middleware, Configuration

## 🚀 Features

### Authentication & Authorization
- JWT-based authentication
- Role-based authorization (Admin, Vendor, Customer, DeliveryPartner)
- Refresh token system
- OTP verification (Email & SMS)
- Password reset via OTP

### User Management
- User registration with role selection
- KYC document upload and verification
- Profile management
- Bank details management (for vendors and delivery partners)

### Vendor Features
- Product management (CRUD)
- Stock and price updates
- Order management (accept/reject)
- Sales statistics
- Subscription system (Free/Premium)

### Customer Features
- Product browsing and search
- Shopping cart and checkout
- Order placement and tracking
- Order scheduling
- Payment integration (Card/Cash on Delivery)
- Repeat order functionality
- Ratings and reviews

### Delivery Partner Features
- View assigned deliveries
- Accept delivery jobs
- Update delivery status
- Live location tracking
- Delivery completion photo upload
- Weekly earnings summary

### Admin Features
- KYC approval/rejection
- User management
- Dashboard analytics
- Order management
- Weekly payout processing

## 📋 Prerequisites

- .NET 8.0 SDK
- SQL Server (LocalDB or SQL Server Express)
- Visual Studio 2022 or VS Code

## 🔧 Setup Instructions

### 1. Clone the Repository
```bash
git clone <repository-url>
cd Last_Final
```

### 2. Update Connection String
Edit `src/DreamLanka.API/appsettings.json` and update the connection string:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=DreamLankaDb;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true"
}
```

### 3. Update JWT Configuration
Update the JWT key in `appsettings.json`:
```json
"Jwt": {
  "Key": "YourSuperSecretKeyThatIsAtLeast32CharactersLong!",
  "Issuer": "DreamLankaAPI",
  "Audience": "DreamLankaUsers",
  "ExpiryMinutes": "60"
}
```

### 4. Create Database Migration
```bash
cd src/DreamLanka.Infrastructure
dotnet ef migrations add InitialCreate --startup-project ../DreamLanka.API
dotnet ef database update --startup-project ../DreamLanka.API
```

### 5. Run the Application
```bash
cd src/DreamLanka.API
dotnet run
```

The API will be available at:
- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`
- Swagger UI: `https://localhost:5001/swagger`

## 📁 Project Structure

```
DreamLanka/
├── src/
│   ├── DreamLanka.API/              # API Layer
│   │   ├── Controllers/             # API Controllers
│   │   ├── Middleware/              # Global Exception Middleware
│   │   └── Program.cs               # Startup Configuration
│   ├── DreamLanka.Application/      # Application Layer
│   │   ├── DTOs/                    # Data Transfer Objects
│   │   ├── Interfaces/              # Service Interfaces
│   │   ├── Services/                # Business Logic Services
│   │   ├── Mappings/                # AutoMapper Profiles
│   │   └── Validators/              # FluentValidation Rules
│   ├── DreamLanka.Domain/           # Domain Layer
│   │   ├── Entities/                # Domain Entities
│   │   └── Enums/                   # Enumerations
│   └── DreamLanka.Infrastructure/   # Infrastructure Layer
│       ├── Data/                    # EF Core DbContext
│       ├── Repositories/            # Repository Implementations
│       ├── Services/                # Infrastructure Services
│       └── BackgroundServices/      # Background Jobs
└── README.md
```

## 🔐 API Endpoints

### Authentication
- `POST /api/auth/register` - Register new user
- `POST /api/auth/login` - Login
- `POST /api/auth/refresh-token` - Refresh JWT token
- `POST /api/auth/verify-otp` - Verify OTP
- `POST /api/auth/resend-otp` - Resend OTP
- `POST /api/auth/forgot-password` - Request password reset
- `POST /api/auth/reset-password` - Reset password

### Users
- `GET /api/users/profile` - Get user profile
- `PUT /api/users/profile` - Update profile
- `POST /api/users/kyc` - Upload KYC documents
- `POST /api/users/bank-details` - Add bank details
- `GET /api/users/bank-details` - Get bank details
- `POST /api/users/change-password` - Change password

### Products
- `GET /api/products` - Get all products (with filters)
- `GET /api/products/{id}` - Get product by ID
- `POST /api/products` - Create product (Vendor)
- `PUT /api/products/{id}` - Update product (Vendor)
- `DELETE /api/products/{id}` - Delete product (Vendor)
- `GET /api/products/vendor/my-products` - Get vendor's products
- `PUT /api/products/{id}/stock` - Update stock
- `PUT /api/products/{id}/price` - Update price

### Orders
- `POST /api/orders` - Create order (Customer)
- `GET /api/orders/{id}` - Get order by ID
- `GET /api/orders/customer/my-orders` - Get customer orders
- `GET /api/orders/vendor/my-orders` - Get vendor orders
- `POST /api/orders/{id}/accept` - Accept order (Vendor)
- `POST /api/orders/{id}/reject` - Reject order (Vendor)
- `POST /api/orders/{id}/repeat` - Repeat order (Customer)

### Admin
- `GET /api/admin/dashboard/stats` - Get dashboard statistics
- `GET /api/admin/kyc/pending` - Get pending KYC approvals
- `POST /api/admin/kyc/review` - Review KYC
- `GET /api/admin/users` - Get all users
- `POST /api/admin/users/{userId}/suspend` - Suspend user
- `POST /api/admin/users/{userId}/activate` - Activate user

### Delivery
- `GET /api/delivery/jobs` - Get assigned deliveries
- `POST /api/delivery/jobs/{orderId}/accept` - Accept delivery job
- `PUT /api/delivery/jobs/status` - Update delivery status
- `POST /api/delivery/location` - Update live location
- `GET /api/delivery/earnings/weekly` - Get weekly earnings

## 🔄 Registration Workflow

1. User submits registration with role (Vendor/Customer/DeliveryPartner)
2. System creates user with status `PendingKYC`
3. OTP sent to email/phone
4. User verifies OTP → Status changes to `WaitingForAdminApproval`
5. User uploads KYC documents
6. Admin reviews and approves/rejects KYC
7. If approved → Status changes to `Active`

## 💳 Payment Integration

The system supports:
- **Cash on Delivery**: Payment status set to Pending
- **Card Payment**: Integration interfaces for Stripe/PayHere (implement in `PaymentService`)

## 📧 Email & SMS Integration

Email and SMS services are implemented as interfaces. To integrate:
- **Email**: Update `EmailService.cs` with your SMTP provider (SendGrid, SMTP, etc.)
- **SMS**: Update `SmsService.cs` with your SMS provider (Twilio, etc.)

## 🔄 Background Services

- **WeeklyPayoutBackgroundService**: Processes weekly payouts for vendors and delivery partners automatically

## 🗄️ Database Schema

Key entities:
- Users (with roles and status)
- Products (with categories and images)
- Orders (with items and tracking)
- Payments
- KYCDetails
- BankDetails
- Ratings & Reviews
- Subscriptions
- Payouts
- Notifications
- DeliveryLocations

## 🧪 Testing

Use Swagger UI at `/swagger` to test all endpoints. Ensure you:
1. Register a user
2. Verify OTP
3. Upload KYC documents
4. Login to get JWT token
5. Use the token in Authorization header for protected endpoints

## 📝 Notes

- All file uploads are stored in `wwwroot/uploads/`
- JWT tokens expire after 60 minutes (configurable)
- Refresh tokens expire after 7 days
- OTP codes expire after 10 minutes
- Weekly payouts run automatically every 7 days

## 🔒 Security

- Passwords are hashed using BCrypt
- JWT tokens for authentication
- Role-based authorization
- Input validation using FluentValidation
- Global exception handling
- SQL injection protection via EF Core

## 📄 License

This project is proprietary software.

## 👥 Support

For issues or questions, please contact the development team.


