# Vehicle Info Hub

A comprehensive vehicle assignment management system for Broward County Public Schools Transportation Division.

## Overview

Vehicle Info Hub is a modern web application built with .NET 9 that provides a complete solution for managing vehicle assignments. The application features a Blazor Server frontend with a REST API backend, offering full CRUD operations for vehicle data management.

## Features

- **Dashboard**: Overview of vehicle assignments with key statistics
- **Vehicle Management**: Complete CRUD operations for vehicle assignments
- **Search & Filter**: Advanced search capabilities by vehicle number, terminal, and assigned staff
- **Professional UI**: Modern, responsive design with Bootstrap and custom styling
- **Real-time Updates**: Server-side Blazor for real-time user interactions
- **Data Validation**: Comprehensive form validation and error handling

## Technology Stack

- **Backend**: .NET 9 Web API
- **Frontend**: Blazor Server (.NET 9)
- **Database**: SQL Server with Entity Framework Core
- **UI Framework**: Bootstrap 5 with custom CSS
- **Icons**: Font Awesome 6
- **Authentication**: Ready for integration with existing systems

## Project Structure

```
VehicleInfoHub/
├── VehicleInfoHub.Api/          # REST API Backend
│   ├── Controllers/             # API Controllers
│   ├── Data/                   # Entity Framework DbContext
│   ├── DTOs/                   # Data Transfer Objects
│   └── Models/                 # Entity Models
├── VehicleInfoHub.Web/         # Blazor Frontend
│   ├── Components/             # Blazor Components
│   ├── Models/                 # Frontend Models
│   ├── Services/               # API Communication Services
│   └── wwwroot/               # Static Assets
└── database_setup.sql          # Database Schema Script
```

## Prerequisites

- .NET 9 SDK
- SQL Server (LocalDB, Express, or Full)
- Visual Studio 2022 or VS Code (optional)

## Setup Instructions

### 1. Database Setup

1. Open SQL Server Management Studio
2. Connect to your SQL Server instance
3. Execute the `database_setup.sql` script to create the database and sample data

### 2. API Configuration

1. Navigate to `VehicleInfoHub.Api`
2. Update the connection string in `appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=YOUR_SERVER;Database=Akhila;Trusted_Connection=true;TrustServerCertificate=true;"
     }
   }
   ```

### 3. Running the Application

#### Option 1: Using Visual Studio
1. Open `VehicleInfoHub.sln`
2. Set multiple startup projects:
   - `VehicleInfoHub.Api` (Port: 7000)
   - `VehicleInfoHub.Web` (Port: 5001)
3. Press F5 to run both projects

#### Option 2: Using Command Line

**Terminal 1 - API:**
```bash
cd VehicleInfoHub.Api
dotnet run --urls "https://localhost:7000"
```

**Terminal 2 - Web App:**
```bash
cd VehicleInfoHub.Web
dotnet run --urls "https://localhost:5001"
```

### 4. Access the Application

- **Web Application**: https://localhost:5001
- **API Documentation**: https://localhost:7000 (Swagger UI)

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/vehicleassignments` | Get all vehicle assignments |
| GET | `/api/vehicleassignments/{id}` | Get vehicle assignment by ID |
| POST | `/api/vehicleassignments` | Create new vehicle assignment |
| PUT | `/api/vehicleassignments/{id}` | Update vehicle assignment |
| DELETE | `/api/vehicleassignments/{id}` | Delete vehicle assignment (soft delete) |
| GET | `/api/vehicleassignments/search` | Search vehicle assignments |

## Database Schema

### VehicleAssignments Table

| Column | Type | Description |
|--------|------|-------------|
| Id | INT (PK) | Primary key, auto-increment |
| VehicleNumber | NVARCHAR(50) | Vehicle identifier (required) |
| Terminal | NVARCHAR(50) | Terminal assignment |
| LocationNumber | NVARCHAR(50) | Location identifier |
| FOINum | NVARCHAR(50) | FOI number |
| OTRNum | NVARCHAR(50) | OTR number |
| CallNum | NVARCHAR(50) | Call number |
| AssignedBy | NVARCHAR(50) | User ID who assigned |
| AssignedByName | NVARCHAR(100) | Name of assigning user |
| AssignedByPhNum | NVARCHAR(20) | Phone number |
| DateAssigned | DATETIME2 | Assignment date |
| DateUpdated | DATETIME2 | Last update date |
| IsDeleted | BIT | Soft delete flag |

## Features in Detail

### Dashboard
- Real-time statistics display
- Quick action buttons
- Recent activity feed
- Professional card-based layout

### Vehicle Management
- Add new vehicle assignments
- Edit existing assignments
- Delete assignments (soft delete)
- Form validation with error messages
- Modal-based forms for better UX

### Search & Filtering
- Search by vehicle number
- Filter by terminal
- Filter by assigned staff name
- Real-time search results
- Keyboard shortcuts (Enter to search)

## Customization

### Styling
- Custom CSS in `VehicleInfoHub.Web/wwwroot/css/custom.css`
- Bootstrap 5 classes for responsive design
- Font Awesome icons for visual elements
- Professional color scheme and animations

### Configuration
- API base URL configurable in `Program.cs`
- Connection strings in `appsettings.json`
- CORS policies for cross-origin requests

## Deployment

### Production Considerations

1. **Database**: Update connection string for production SQL Server
2. **HTTPS**: Ensure SSL certificates are properly configured
3. **CORS**: Update CORS policies for production domains
4. **Logging**: Configure appropriate logging levels
5. **Security**: Implement authentication and authorization as needed

### IIS Deployment

1. Publish both projects:
   ```bash
   dotnet publish -c Release
   ```
2. Deploy API to IIS as a separate application
3. Deploy Web app to IIS
4. Update configuration files with production settings

## Troubleshooting

### Common Issues

1. **Connection String**: Ensure SQL Server is accessible and connection string is correct
2. **CORS Errors**: Verify API and Web app URLs match CORS configuration
3. **Port Conflicts**: Ensure ports 7000 and 5001 are available
4. **Database**: Verify database exists and user has appropriate permissions

### Logs

- API logs: Check console output or configure file logging
- Web app logs: Available in browser developer tools console
- Database logs: Enable EF Core command logging in `appsettings.json`

## Support

For technical support or questions about this application, please contact the development team or refer to the project documentation.

## License

This project is developed for Broward County Public Schools Transportation Division. All rights reserved.
