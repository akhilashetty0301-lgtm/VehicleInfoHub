# Vehicle Info Hub - PowerShell Launch Script
# This script starts both the API and Web applications on Windows

Write-Host "Starting Vehicle Info Hub..." -ForegroundColor Green
Write-Host "==========================" -ForegroundColor Green

# Check if .NET is installed
try {
    $dotnetVersion = dotnet --version
    Write-Host "Using .NET version: $dotnetVersion" -ForegroundColor Cyan
} catch {
    Write-Host "Error: .NET SDK is not installed or not in PATH" -ForegroundColor Red
    exit 1
}

# Function to handle cleanup
function Cleanup {
    Write-Host "Shutting down applications..." -ForegroundColor Yellow
    if ($apiProcess) { Stop-Process -Id $apiProcess.Id -Force -ErrorAction SilentlyContinue }
    if ($webProcess) { Stop-Process -Id $webProcess.Id -Force -ErrorAction SilentlyContinue }
    exit 0
}

# Set up Ctrl+C handler
$null = Register-EngineEvent PowerShell.Exiting -Action { Cleanup }

try {
    # Start the API
    Write-Host "Starting API server on https://localhost:7000..." -ForegroundColor Cyan
    Set-Location "VehicleInfoHub.Api"
    $apiProcess = Start-Process -FilePath "dotnet" -ArgumentList "run", "--urls", "https://localhost:7000" -PassThru -NoNewWindow
    
    # Wait for API to start
    Start-Sleep -Seconds 3
    
    # Start the Web application
    Write-Host "Starting Web application on https://localhost:5001..." -ForegroundColor Cyan
    Set-Location "../VehicleInfoHub.Web"
    $webProcess = Start-Process -FilePath "dotnet" -ArgumentList "run", "--urls", "https://localhost:5001" -PassThru -NoNewWindow
    
    # Wait for Web app to start
    Start-Sleep -Seconds 3
    
    Write-Host ""
    Write-Host "Applications started successfully!" -ForegroundColor Green
    Write-Host "=================================" -ForegroundColor Green
    Write-Host "API (Swagger):     https://localhost:7000" -ForegroundColor White
    Write-Host "Web Application:   https://localhost:5001" -ForegroundColor White
    Write-Host ""
    Write-Host "Press Ctrl+C to stop both applications" -ForegroundColor Yellow
    
    # Keep the script running
    while ($true) {
        Start-Sleep -Seconds 1
        
        # Check if processes are still running
        if ($apiProcess.HasExited -or $webProcess.HasExited) {
            Write-Host "One or more applications have stopped unexpectedly." -ForegroundColor Red
            break
        }
    }
} catch {
    Write-Host "Error starting applications: $_" -ForegroundColor Red
} finally {
    Cleanup
}
