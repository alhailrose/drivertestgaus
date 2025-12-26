# Switch Connection String to Production GaussDB with SSL
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Switch to Production GaussDB Connection" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Connection strings
$localConnectionString = "host=localhost;port=5433;database=inventory_test;username=gaussdb;password=Gauss@123"

# Production with SSL (correct format)
$productionConnectionString = "host=110.239.88.7;port=5432;database=inventory_test;username=root;password=PelindoTesting!;sslmode=Require;Trust Server Certificate=true"

# Test files to update
$testFiles = @(
    "tests/PocDriverNet.Tests/Group A - Connectivity Tests.cs",
    "tests/PocDriverNet.Tests/Group B - CRUD Operations Tests.cs",
    "tests/PocDriverNet.Tests/Group D - Parameter Mapping Tests.cs",
    "tests/PocDriverNet.Tests/Group N - Error Handling Tests.cs"
)

Write-Host "Step 1: Testing network connectivity..." -ForegroundColor Yellow
Write-Host ""

# Test ping
Write-Host "  Testing ping to 110.239.88.7..." -ForegroundColor Cyan
$pingResult = Test-Connection -ComputerName 110.239.88.7 -Count 2 -Quiet -ErrorAction SilentlyContinue
if ($pingResult) {
    Write-Host "  [OK] Ping successful" -ForegroundColor Green
} else {
    Write-Host "  [FAIL] Ping failed - Check network/VPN connection" -ForegroundColor Red
    Write-Host ""
    Write-Host "WARNING: Cannot reach production server. Please:" -ForegroundColor Yellow
    Write-Host "   1. Check if VPN is connected" -ForegroundColor White
    Write-Host "   2. Verify IP address is correct" -ForegroundColor White
    Write-Host "   3. Check firewall settings" -ForegroundColor White
    Write-Host ""
    $continue = Read-Host "Continue anyway? (y/n)"
    if ($continue -ne "y") {
        exit 1
    } 
}

# Test port
Write-Host "  Testing port 5432..." -ForegroundColor Cyan
$portResult = Test-NetConnection -ComputerName 110.239.88.7 -Port 5432 -WarningAction SilentlyContinue -ErrorAction SilentlyContinue
if ($portResult.TcpTestSucceeded) {
    Write-Host "  [OK] Port 5432 is open" -ForegroundColor Green
} else {
    Write-Host "  [FAIL] Port 5432 is closed or blocked" -ForegroundColor Red
    Write-Host ""
    Write-Host "Trying port 8000..." -ForegroundColor Yellow
    
    $portResult8000 = Test-NetConnection -ComputerName 110.239.88.7 -Port 8000 -WarningAction SilentlyContinue -ErrorAction SilentlyContinue
    if ($portResult8000.TcpTestSucceeded) {
        Write-Host "  [OK] Port 8000 is open" -ForegroundColor Green
        $productionConnectionString = "host=110.239.88.7;port=8000;database=inventory_test;username=root;password=PelindoTesting!;sslmode=Require;Trust Server Certificate=true"
    } else {
        Write-Host "  [FAIL] Port 8000 is also closed" -ForegroundColor Red
        Write-Host ""
        $continue = Read-Host "Continue anyway? (y/n)"
        if ($continue -ne "y") {
            exit 1
        }
    }
}

Write-Host ""
Write-Host "Step 2: Creating backup of current connection strings..." -ForegroundColor Yellow

# Create backup directory
$backupDir = "backup_$(Get-Date -Format 'yyyyMMdd_HHmmss')"
New-Item -ItemType Directory -Path $backupDir -Force | Out-Null

foreach ($file in $testFiles) {
    if (Test-Path $file) {
        $backupFile = Join-Path $backupDir (Split-Path $file -Leaf)
        Copy-Item $file $backupFile
        Write-Host "  [OK] Backed up: $file" -ForegroundColor Green
    }
}

Write-Host ""
Write-Host "Step 3: Updating connection strings to production..." -ForegroundColor Yellow

foreach ($file in $testFiles) {
    if (Test-Path $file) {
        $content = Get-Content $file -Raw
        $newContent = $content -replace [regex]::Escape($localConnectionString), $productionConnectionString
        Set-Content $file $newContent -Encoding UTF8
        Write-Host "  [OK] Updated: $file" -ForegroundColor Green
    }
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "Connection String Updated!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""
Write-Host "Production Connection String:" -ForegroundColor Cyan
Write-Host "  $productionConnectionString" -ForegroundColor Yellow
Write-Host ""
Write-Host "SSL Configuration:" -ForegroundColor Cyan
Write-Host "  SSL Mode: Require" -ForegroundColor Yellow
Write-Host "  Trust Server Certificate: true" -ForegroundColor Yellow
Write-Host ""
Write-Host "Backup Location:" -ForegroundColor Cyan
Write-Host "  $backupDir" -ForegroundColor Yellow
Write-Host ""
Write-Host "Next Steps:" -ForegroundColor Cyan
Write-Host "  1. Test connection: dotnet test --filter TestCase=A1" -ForegroundColor White
Write-Host "  2. Run all Group A: dotnet test --filter Category=GroupA" -ForegroundColor White
Write-Host "  3. Run all tests: dotnet test --filter Category=GroupA|Category=GroupB|Category=GroupD|Category=GroupN" -ForegroundColor White
Write-Host ""
Write-Host "To rollback: .\scripts\rollback-to-local.ps1" -ForegroundColor Gray
Write-Host ""
