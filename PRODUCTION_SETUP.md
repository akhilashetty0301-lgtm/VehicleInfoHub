# Vehicle Info Hub - Production Setup Guide

## Quick Start for SQL Server

### 1. Database Setup

**Step 1: Create Database**
```sql
-- Run this in SQL Server Management Studio
CREATE DATABASE [Akhila];
GO

USE [Akhila];
GO

-- Create the VehicleAssignments table
CREATE TABLE [dbo].[VehicleAssignments] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [VehicleNumber] NVARCHAR(50) NOT NULL,
    [Terminal] NVARCHAR(50) NULL,
    [LocationNumber] NVARCHAR(50) NULL,
    [FOINum] NVARCHAR(50) NULL,
    [OTRNum] NVARCHAR(50) NULL,
    [CallNum] NVARCHAR(50) NULL,
    [AssignedBy] NVARCHAR(50) NULL,
    [AssignedByName] NVARCHAR(100) NULL,
    [AssignedByPhNum] NVARCHAR(20) NULL,
    [DateAssigned] DATETIME2 NOT NULL DEFAULT GETDATE(),
    [DateUpdated] DATETIME2 NOT NULL DEFAULT GETDATE(),
    [IsDeleted] BIT NOT NULL DEFAULT 0
);
GO

-- Create indexes for better performance
CREATE INDEX IX_VehicleAssignments_VehicleNumber ON [dbo].[VehicleAssignments] ([VehicleNumber]);
CREATE INDEX IX_VehicleAssignments_Terminal ON [dbo].[VehicleAssignments] ([Terminal]);
CREATE INDEX IX_VehicleAssignments_IsDeleted ON [dbo].[VehicleAssignments] ([IsDeleted]);
GO
```

**Step 2: Insert Sample Data (Optional)**
```sql
-- Insert sample data for testing
INSERT INTO dbo.VehicleAssignments
(VehicleNumber, Terminal, LocationNumber, FOINum, OTRNum, CallNum, AssignedBy, AssignedByName, AssignedByPhNum, DateAssigned, DateUpdated, IsDeleted)
VALUES
('VH001','T1','LOC001','FOI001','OTR001','CALL001','U001','John Doe','1234567890',GETDATE(),GETDATE(),0),
('VH002','T1','LOC002','FOI002','OTR002','CALL002','U002','Jane Smith','1234567891',GETDATE(),GETDATE(),0),
('VH003','T2','LOC003','FOI003','OTR003','CALL003','U003','Mark Lee','1234567892',GETDATE(),GETDATE(),0),
('VH004','T1','LOC004','FOI004','OTR004','CALL004','U004','Sarah Wilson','1234567893',GETDATE(),GETDATE(),0),
('VH005','T3','LOC005','FOI005','OTR005','CALL005','U005','Michael Brown','1234567894',GETDATE(),GETDATE(),0);
GO
```

### 2. Configuration

**Update Connection String in `VehicleInfoHub.Api/appsettings.json`:**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=Akhila;Trusted_Connection=true;TrustServerCertificate=true;"
  }
}
```

**For SQL Server Authentication:**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=Akhila;User Id=YOUR_USERNAME;Password=YOUR_PASSWORD;TrustServerCertificate=true;"
  }
}
```

### 3. Running the Application

**Option 1: Using Visual Studio**
1. Open `VehicleInfoHub.sln`
2. Set both projects as startup projects
3. Press F5 to run

**Option 2: Command Line**

Terminal 1 (API):
```bash
cd VehicleInfoHub.Api
dotnet run --urls "https://localhost:7000"
```

Terminal 2 (Web App):
```bash
cd VehicleInfoHub.Web
dotnet run --urls "https://localhost:5001"
```

**Option 3: Using Launch Scripts**
```bash
# Linux/Mac
./launch-both.sh

# Windows PowerShell
.\launch-both.ps1
```

### 4. Access Points

- **Web Application**: https://localhost:5001
- **API Documentation**: https://localhost:7000 (Swagger UI)

### 5. Production Deployment

For production deployment:

1. **Update appsettings.Production.json** with production connection string
2. **Configure CORS** for production domains in `Program.cs`
3. **Deploy to IIS** or your preferred hosting platform
4. **Configure SSL certificates** for HTTPS
5. **Set up proper logging** and monitoring

### 6. Troubleshooting

**Common Issues:**
- **Connection String**: Ensure SQL Server is accessible and connection string is correct
- **Database Permissions**: Ensure the application user has read/write permissions
- **Firewall**: Ensure SQL Server port (usually 1433) is accessible
- **CORS**: Update CORS policy for production domains

**Check Database Connection:**
```sql
-- Test if the application can connect
SELECT COUNT(*) FROM VehicleAssignments;
```

### 7. Features Available

✅ **Complete CRUD Operations**
✅ **Professional Dashboard**
✅ **Search and Filtering**
✅ **Responsive Design**
✅ **Form Validation**
✅ **REST API with Swagger Documentation**
✅ **Professional UI with Bootstrap 5**

The application is ready for production use with SQL Server!
