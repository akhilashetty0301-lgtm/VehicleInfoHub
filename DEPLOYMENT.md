# Vehicle Info Hub - Deployment Guide

This guide provides step-by-step instructions for deploying the Vehicle Info Hub application in various environments.

## Table of Contents

1. [Prerequisites](#prerequisites)
2. [Local Development Setup](#local-development-setup)
3. [Production Deployment](#production-deployment)
4. [IIS Deployment](#iis-deployment)
5. [Docker Deployment](#docker-deployment)
6. [Configuration](#configuration)
7. [Troubleshooting](#troubleshooting)

## Prerequisites

### System Requirements
- .NET 9 SDK or Runtime
- SQL Server (2019 or later recommended)
- IIS 10+ (for Windows deployment)
- SSL Certificate (for production)

### Development Tools (Optional)
- Visual Studio 2022 or VS Code
- SQL Server Management Studio
- Git

## Local Development Setup

### 1. Clone and Setup

```bash
# Clone the repository (if using version control)
git clone <repository-url>
cd VehicleInfoHub

# Restore NuGet packages
dotnet restore
```

### 2. Database Configuration

1. **Create Database:**
   - Open SQL Server Management Studio
   - Connect to your SQL Server instance
   - Execute the `database_setup.sql` script

2. **Update Connection String:**
   ```json
   // VehicleInfoHub.Api/appsettings.json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=localhost;Database=Akhila;Trusted_Connection=true;TrustServerCertificate=true;"
     }
   }
   ```

### 3. Run Applications

**Option A: Using Launch Scripts**
```bash
# Linux/Mac
./launch-both.sh

# Windows PowerShell
.\launch-both.ps1
```

**Option B: Manual Start**
```bash
# Terminal 1 - API
cd VehicleInfoHub.Api
dotnet run --urls "https://localhost:7000"

# Terminal 2 - Web App
cd VehicleInfoHub.Web
dotnet run --urls "https://localhost:5001"
```

## Production Deployment

### 1. Build for Production

```bash
# Build API
cd VehicleInfoHub.Api
dotnet publish -c Release -o ./publish

# Build Web App
cd ../VehicleInfoHub.Web
dotnet publish -c Release -o ./publish
```

### 2. Production Configuration

**API Configuration (appsettings.Production.json):**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=PROD_SERVER;Database=VehicleInfoHub_Prod;User Id=app_user;Password=secure_password;TrustServerCertificate=false;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "yourdomain.com"
}
```

**Web App Configuration:**
```csharp
// Update Program.cs with production API URL
builder.Services.AddHttpClient<VehicleAssignmentService>(client =>
{
    client.BaseAddress = new Uri("https://api.yourdomain.com/");
});
```

## IIS Deployment

### 1. Prerequisites
- Install .NET 9 Hosting Bundle on IIS server
- Enable IIS features: ASP.NET Core Module v2

### 2. API Deployment

1. **Create IIS Application:**
   - Site Name: `VehicleInfoHub.Api`
   - Physical Path: `C:\inetpub\wwwroot\VehicleInfoHub.Api`
   - Port: 443 (HTTPS)

2. **Deploy Files:**
   ```bash
   # Copy published files to IIS directory
   xcopy /s VehicleInfoHub.Api\publish\* C:\inetpub\wwwroot\VehicleInfoHub.Api\
   ```

3. **Configure Application Pool:**
   - .NET CLR Version: No Managed Code
   - Managed Pipeline Mode: Integrated
   - Identity: ApplicationPoolIdentity

### 3. Web App Deployment

1. **Create IIS Application:**
   - Site Name: `VehicleInfoHub.Web`
   - Physical Path: `C:\inetpub\wwwroot\VehicleInfoHub.Web`
   - Port: 443 (HTTPS)

2. **Deploy Files:**
   ```bash
   xcopy /s VehicleInfoHub.Web\publish\* C:\inetpub\wwwroot\VehicleInfoHub.Web\
   ```

### 4. SSL Configuration

1. **Install SSL Certificate**
2. **Bind Certificate to Sites**
3. **Redirect HTTP to HTTPS**

## Docker Deployment

### 1. Create Dockerfiles

**API Dockerfile:**
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["VehicleInfoHub.Api/VehicleInfoHub.Api.csproj", "VehicleInfoHub.Api/"]
RUN dotnet restore "VehicleInfoHub.Api/VehicleInfoHub.Api.csproj"
COPY . .
WORKDIR "/src/VehicleInfoHub.Api"
RUN dotnet build "VehicleInfoHub.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "VehicleInfoHub.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "VehicleInfoHub.Api.dll"]
```

**Web App Dockerfile:**
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["VehicleInfoHub.Web/VehicleInfoHub.Web.csproj", "VehicleInfoHub.Web/"]
RUN dotnet restore "VehicleInfoHub.Web/VehicleInfoHub.Web.csproj"
COPY . .
WORKDIR "/src/VehicleInfoHub.Web"
RUN dotnet build "VehicleInfoHub.Web.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "VehicleInfoHub.Web.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "VehicleInfoHub.Web.dll"]
```

### 2. Docker Compose

```yaml
version: '3.8'

services:
  vehicleinfohub-api:
    build:
      context: .
      dockerfile: VehicleInfoHub.Api/Dockerfile
    ports:
      - "7000:80"
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ConnectionStrings__DefaultConnection=Server=sql-server;Database=VehicleInfoHub;User Id=sa;Password=YourPassword123;
    depends_on:
      - sql-server

  vehicleinfohub-web:
    build:
      context: .
      dockerfile: VehicleInfoHub.Web/Dockerfile
    ports:
      - "5001:80"
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
    depends_on:
      - vehicleinfohub-api

  sql-server:
    image: mcr.microsoft.com/mssql/server:2022-latest
    environment:
      - ACCEPT_EULA=Y
      - SA_PASSWORD=YourPassword123
    ports:
      - "1433:1433"
    volumes:
      - sql-data:/var/opt/mssql

volumes:
  sql-data:
```

### 3. Run with Docker

```bash
# Build and run
docker-compose up -d

# View logs
docker-compose logs -f

# Stop services
docker-compose down
```

## Configuration

### Environment Variables

| Variable | Description | Default |
|----------|-------------|---------|
| `ASPNETCORE_ENVIRONMENT` | Environment (Development/Production) | Development |
| `ConnectionStrings__DefaultConnection` | Database connection string | See appsettings.json |
| `ASPNETCORE_URLS` | Listening URLs | https://localhost:5001 |

### CORS Configuration

For production, update CORS policy in API:

```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("Production", policy =>
    {
        policy.WithOrigins("https://yourdomain.com")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});
```

### Logging Configuration

**Production Logging (appsettings.Production.json):**
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "Microsoft.EntityFrameworkCore": "Warning"
    },
    "File": {
      "Path": "logs/app-.log",
      "RollingInterval": "Day",
      "RetainedFileCountLimit": 30
    }
  }
}
```

## Troubleshooting

### Common Issues

1. **Database Connection Errors**
   - Verify connection string
   - Check SQL Server service status
   - Ensure database exists and user has permissions

2. **CORS Errors**
   - Verify API and Web app URLs in CORS configuration
   - Check browser developer tools for specific error messages

3. **SSL Certificate Issues**
   - Ensure certificates are properly installed
   - Check certificate expiration dates
   - Verify certificate chain

4. **Performance Issues**
   - Enable response compression
   - Configure caching headers
   - Monitor database query performance

### Monitoring

**Health Checks:**
```csharp
// Add to API Program.cs
builder.Services.AddHealthChecks()
    .AddDbContext<VehicleInfoHubContext>();

app.MapHealthChecks("/health");
```

**Application Insights (Optional):**
```csharp
builder.Services.AddApplicationInsightsTelemetry();
```

### Backup and Recovery

1. **Database Backup:**
   ```sql
   BACKUP DATABASE [VehicleInfoHub] 
   TO DISK = 'C:\Backups\VehicleInfoHub.bak'
   ```

2. **Application Files:**
   - Backup published application files
   - Backup configuration files
   - Document custom modifications

### Security Considerations

1. **Authentication:** Implement proper authentication system
2. **Authorization:** Add role-based access control
3. **Data Protection:** Encrypt sensitive data
4. **Network Security:** Use HTTPS everywhere
5. **Input Validation:** Validate all user inputs
6. **SQL Injection:** Use parameterized queries (already implemented)

## Support

For deployment assistance or issues:
1. Check application logs
2. Review this deployment guide
3. Contact the development team
4. Refer to Microsoft .NET documentation

## Version History

- **v1.0.0** - Initial release with full CRUD functionality
- Database schema version: 1.0
- Compatible with .NET 9.0
