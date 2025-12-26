# Rollback Connection String to Local OpenGauss
Write-Host "╔═══════════════════════════════════════════════════════════════╗" -ForegroundColor Cyan
Write-Host "║     Rollback to Local OpenGauss Connection                   ║" -ForegroundColor Cyan
Write-Host "╚═══════════════════════════════════════════════════════════════╝" -ForegroundColor Cyan
Write-Host ""

# Connection strings
$productionConnectionString = "host=110.239.88.7;port=5432;database=inventory_test;username=root;password=PelindoTesting!"
$productionConnectionString8000 = "host=110.239.88.7;port=8000;database=inventory_test;username=root;password=PelindoTesting!"
$localConnectionString = "host=localhost;port=5433;database=inventory_test;username=gaussdb;password=Gauss@123"

# Test files to update
$testFiles = @(
    "tests/PocDriverNet.Tests/Group A - Connectivity Tests.cs",
    "tests/PocDriverNet.Tests/Group B - CRUD Operations Tests.cs",
    "tests/PocDriverNet.Tests/Group D - Parameter Mapping Tests.cs",
    "tests/PocDriverNet.Tests/Group N - Error Handling Tests.cs"
)

Write-Host "Reverting connection strings to local OpenGauss..." -ForegroundColor Yellow
Write-Host ""

foreach ($file in $testFiles) {
    if (Test-Path $file) {
        $content = Get-Content $file -Raw
        $newContent = $content -replace [regex]::Escape($productionConnectionString), $localConnectionString
        $newContent = $newContent -replace [regex]::Escape($productionConnectionString8000), $localConnectionString
        Set-Content $file $newContent
        Write-Host "  ✓ Reverted: $file" -ForegroundColor Green
    }
}

Write-Host ""
Write-Host "╔═══════════════════════════════════════════════════════════════╗" -ForegroundColor Green
Write-Host "║              Rollback Complete!                               ║" -ForegroundColor Green
Write-Host "╚═══════════════════════════════════════════════════════════════╝" -ForegroundColor Green
Write-Host ""
Write-Host "Local Connection String:" -ForegroundColor Cyan
Write-Host "  $localConnectionString" -ForegroundColor Yellow
Write-Host ""
Write-Host "Test with: dotnet test --filter Category=GroupA" -ForegroundColor White
Write-Host ""
