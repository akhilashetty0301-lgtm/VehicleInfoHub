#!/bin/bash

# Vehicle Info Hub - Launch Script
# This script starts both the API and Web applications

echo "Starting Vehicle Info Hub..."
echo "=========================="

# Check if .NET is installed
if ! command -v dotnet &> /dev/null; then
    echo "Error: .NET SDK is not installed or not in PATH"
    exit 1
fi

# Function to kill background processes on exit
cleanup() {
    echo "Shutting down applications..."
    kill $API_PID $WEB_PID 2>/dev/null
    exit 0
}

# Set up signal handlers
trap cleanup SIGINT SIGTERM

# Start the API in the background
echo "Starting API server on https://localhost:7000..."
cd VehicleInfoHub.Api
dotnet run --urls "https://localhost:7000" &
API_PID=$!

# Wait a moment for API to start
sleep 3

# Start the Web application in the background
echo "Starting Web application on https://localhost:5001..."
cd ../VehicleInfoHub.Web
dotnet run --urls "https://localhost:5001" &
WEB_PID=$!

# Wait a moment for Web app to start
sleep 3

echo ""
echo "Applications started successfully!"
echo "================================="
echo "API (Swagger):     https://localhost:7000"
echo "Web Application:   https://localhost:5001"
echo ""
echo "Press Ctrl+C to stop both applications"

# Wait for both processes
wait $API_PID $WEB_PID
