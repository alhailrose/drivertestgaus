# Setup .NET Projects for POC Driver
# Run this script from the root folder (poc-driver-net/)

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "POC Driver .NET Projects Setup" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Check if .NET SDK is installed
Write-Host "Checking .NET SDK..." -ForegroundColor Yellow
$dotnetVersion = dotnet --version 2>$null
if ($LASTEXITCODE -ne 0) {
    Write-Host "ERROR: .NET SDK not found!" -ForegroundColor Red
    Write-Host "Please install .NET 8 SDK from: https://dotnet.microsoft.com/download/dotnet/8.0" -ForegroundColor Red
    Write-Host "Or use: winget install Microsoft.DotNet.SDK.8" -ForegroundColor Yellow
    exit 1
}
Write-Host "✓ .NET SDK version: $dotnetVersion" -ForegroundColor Green
Write-Host ""

# Create solution
Write-Host "Creating solution..." -ForegroundColor Yellow
if (Test-Path "PocDriverNet.sln") {
    Write-Host "Solution already exists, skipping..." -ForegroundColor Gray
} else {
    dotnet new sln -n PocDriverNet
    Write-Host "✓ Solution created" -ForegroundColor Green
}
Write-Host ""

# Create Core project (Class Library)
Write-Host "Creating Core project..." -ForegroundColor Yellow
if (Test-Path "src/PocDriverNet.Core") {
    Write-Host "Core project already exists, skipping..." -ForegroundColor Gray
} else {
    dotnet new classlib -n PocDriverNet.Core -o src/PocDriverNet.Core -f net8.0
    dotnet sln add src/PocDriverNet.Core/PocDriverNet.Core.csproj
    Write-Host "✓ Core project created" -ForegroundColor Green
}
Write-Host ""

# Create Infrastructure project (Class Library)
Write-Host "Creating Infrastructure project..." -ForegroundColor Yellow
if (Test-Path "src/PocDriverNet.Infrastructure") {
    Write-Host "Infrastructure project already exists, skipping..." -ForegroundColor Gray
} else {
    dotnet new classlib -n PocDriverNet.Infrastructure -o src/PocDriverNet.Infrastructure -f net8.0
    dotnet sln add src/PocDriverNet.Infrastructure/PocDriverNet.Infrastructure.csproj
    dotnet add src/PocDriverNet.Infrastructure reference src/PocDriverNet.Core
    Write-Host "✓ Infrastructure project created" -ForegroundColor Green
}
Write-Host ""

# Create API project (Web API)
Write-Host "Creating API project..." -ForegroundColor Yellow
if (Test-Path "src/PocDriverNet.API") {
    Write-Host "API project already exists, skipping..." -ForegroundColor Gray
} else {
    dotnet new webapi -n PocDriverNet.API -o src/PocDriverNet.API -f net8.0
    dotnet sln add src/PocDriverNet.API/PocDriverNet.API.csproj
    dotnet add src/PocDriverNet.API reference src/PocDriverNet.Core
    dotnet add src/PocDriverNet.API reference src/PocDriverNet.Infrastructure
    Write-Host "✓ API project created" -ForegroundColor Green
}
Write-Host ""

# Create Test project (xUnit)
Write-Host "Creating Test project..." -ForegroundColor Yellow
if (Test-Path "tests/PocDriverNet.Tests") {
    Write-Host "Test project already exists, skipping..." -ForegroundColor Gray
} else {
    dotnet new xunit -n PocDriverNet.Tests -o tests/PocDriverNet.Tests -f net8.0
    dotnet sln add tests/PocDriverNet.Tests/PocDriverNet.Tests.csproj
    dotnet add tests/PocDriverNet.Tests reference src/PocDriverNet.Core
    dotnet add tests/PocDriverNet.Tests reference src/PocDriverNet.Infrastructure
    dotnet add tests/PocDriverNet.Tests reference src/PocDriverNet.API
    Write-Host "✓ Test project created" -ForegroundColor Green
}
Write-Host ""

# Add NuGet packages to Infrastructure
Write-Host "Adding NuGet packages to Infrastructure..." -ForegroundColor Yellow
dotnet add src/PocDriverNet.Infrastructure package Npgsql --version 8.0.*
dotnet add src/PocDriverNet.Infrastructure package Npgsql.EntityFrameworkCore.PostgreSQL --version 8.0.*
dotnet add src/PocDriverNet.Infrastructure package Microsoft.EntityFrameworkCore --version 8.0.*
dotnet add src/PocDriverNet.Infrastructure package Microsoft.EntityFrameworkCore.Design --version 8.0.*
dotnet add src/PocDriverNet.Infrastructure package Dapper --version 2.1.*
dotnet add src/PocDriverNet.Infrastructure package EFCore.BulkExtensions --version 8.0.*
Write-Host "✓ Infrastructure packages added" -ForegroundColor Green
Write-Host ""

# Add NuGet packages to API
Write-Host "Adding NuGet packages to API..." -ForegroundColor Yellow
dotnet add src/PocDriverNet.API package Npgsql.EntityFrameworkCore.PostgreSQL --version 8.0.*
dotnet add src/PocDriverNet.API package Microsoft.EntityFrameworkCore.Design --version 8.0.*
dotnet add src/PocDriverNet.API package Swashbuckle.AspNetCore --version 6.5.*
Write-Host "✓ API packages added" -ForegroundColor Green
Write-Host ""

# Add NuGet packages to Tests
Write-Host "Adding NuGet packages to Tests..." -ForegroundColor Yellow
dotnet add tests/PocDriverNet.Tests package FluentAssertions --version 6.12.*
dotnet add tests/PocDriverNet.Tests package Microsoft.NET.Test.Sdk --version 17.8.*
dotnet add tests/PocDriverNet.Tests package Npgsql --version 8.0.*
Write-Host "✓ Test packages added" -ForegroundColor Green
Write-Host ""

# Restore all projects
Write-Host "Restoring all projects..." -ForegroundColor Yellow
dotnet restore
Write-Host "✓ Restore completed" -ForegroundColor Green
Write-Host ""

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Setup completed successfully!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Next steps:" -ForegroundColor Yellow
Write-Host "1. Start PostgreSQL: docker-compose up -d" -ForegroundColor White
Write-Host "2. Run migrations: cd src\PocDriverNet.API; dotnet ef database update" -ForegroundColor White
Write-Host "3. Run tests: cd tests\PocDriverNet.Tests; dotnet test --filter Category=GroupA" -ForegroundColor White
Write-Host "4. Run API: cd src\PocDriverNet.API; dotnet run" -ForegroundColor White
Write-Host ""
