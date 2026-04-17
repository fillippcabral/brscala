#!/usr/bin/env pwsh
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Starting BRPlantao Docker Environment" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Check if Docker is running
try {
    docker version | Out-Null
    if ($LASTEXITCODE -ne 0) {
        throw "Docker check failed"
    }
}
catch {
    Write-Host "ERROR: Docker is not running or not installed!" -ForegroundColor Red
    Write-Host "Please start Docker Desktop and try again." -ForegroundColor Yellow
    Read-Host "Press Enter to exit"
    exit 1
}

# Set environment variables
$env:SA_PASSWORD = "Bla@12345"

# Stop and remove existing containers and volumes
Write-Host "Cleaning up existing containers and volumes..." -ForegroundColor Yellow
docker-compose -f docker-compose-dev.yaml -p br-plantao-docker down -v 2>$null

# Build and start services
Write-Host "Building and starting services..." -ForegroundColor Yellow
docker-compose -f docker-compose-dev.yaml -p br-plantao-docker up -d

if ($LASTEXITCODE -ne 0) {
    Write-Host "ERROR: Failed to start services!" -ForegroundColor Red
    Read-Host "Press Enter to exit"
    exit 1
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Services are starting..." -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Waiting for database to be ready..." -ForegroundColor Yellow
Start-Sleep -Seconds 10

# Check service status
docker-compose -f docker-compose-dev.yaml -p br-plantao-docker ps

Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "BR Plantão Services are running!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""
Write-Host "SQL Server is available at: " -NoNewline
Write-Host "localhost:1433" -ForegroundColor Cyan
Write-Host "  Username: " -NoNewline
Write-Host "sa" -ForegroundColor Yellow
Write-Host "  Password: " -NoNewline
Write-Host "Bla@12345" -ForegroundColor Yellow
Write-Host ""
Write-Host "Keycloak is available at: " -NoNewline
Write-Host "http://localhost:8082" -ForegroundColor Cyan
Write-Host "Keycloak Admin Console: " -NoNewline
Write-Host "http://localhost:8082/admin" -ForegroundColor Cyan
Write-Host "  Admin Username: " -NoNewline
Write-Host "admin" -ForegroundColor Yellow
Write-Host "  Admin Password: " -NoNewline
Write-Host "admin123" -ForegroundColor Yellow
Write-Host ""
Write-Host "Default Application User: " -ForegroundColor Green
Write-Host "  Name: " -NoNewline
Write-Host "BR Plantão Admin" -ForegroundColor Yellow
Write-Host "  Email: " -NoNewline
Write-Host "admin@brplantao.com.br" -ForegroundColor Yellow
Write-Host "  Password: " -NoNewline
Write-Host "Brplantao@2025!" -ForegroundColor Yellow
Write-Host "  Roles: " -NoNewline
Write-Host "user, admin" -ForegroundColor Yellow
Write-Host ""
Write-Host "To view logs: " -NoNewline -ForegroundColor Yellow
Write-Host "docker-compose -f docker-compose-dev.yaml -p br-plantao-docker logs -f"
Write-Host "To stop: " -NoNewline -ForegroundColor Yellow
Write-Host "docker-compose -f docker-compose-dev.yaml -p br-plantao-docker down"
Write-Host ""
Read-Host "Press Enter to exit"