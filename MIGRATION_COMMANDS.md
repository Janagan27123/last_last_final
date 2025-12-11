# Database Migration Commands

## Initial Setup

### 1. Install EF Core Tools (if not already installed)
```bash
dotnet tool install --global dotnet-ef
```

### 2. Navigate to Infrastructure Project
```bash
cd src/DreamLanka.Infrastructure
```

### 3. Create Initial Migration
```bash
dotnet ef migrations add InitialCreate --startup-project ../DreamLanka.API
```

This will create a migration file in `Migrations/` folder with all the database schema.

### 4. Apply Migration to Database
```bash
dotnet ef database update --startup-project ../DreamLanka.API
```

## Additional Migrations

### Create a New Migration
```bash
dotnet ef migrations add MigrationName --startup-project ../DreamLanka.API
```

### Update Database
```bash
dotnet ef database update --startup-project ../DreamLanka.API
```

### Rollback Last Migration
```bash
dotnet ef database update PreviousMigrationName --startup-project ../DreamLanka.API
```

### Remove Last Migration (if not applied)
```bash
dotnet ef migrations remove --startup-project ../DreamLanka.API
```

### Generate SQL Script
```bash
dotnet ef migrations script --startup-project ../DreamLanka.API --output migration.sql
```

### Generate SQL Script for Specific Migration
```bash
dotnet ef migrations script InitialCreate --startup-project ../DreamLanka.API --output migration.sql
```

## Connection String

Make sure your `appsettings.json` has the correct connection string:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=DreamLankaDb;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true"
}
```

For SQL Server:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=DreamLankaDb;User Id=sa;Password=YourPassword;TrustServerCertificate=true"
}
```

## Troubleshooting

### If migration fails:
1. Check connection string
2. Ensure SQL Server is running
3. Check if database exists (or let EF create it)
4. Verify all entity configurations are correct

### To drop and recreate database:
```bash
dotnet ef database drop --startup-project ../DreamLanka.API --force
dotnet ef database update --startup-project ../DreamLanka.API
```


