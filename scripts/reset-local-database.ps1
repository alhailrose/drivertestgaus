# Reset Local OpenGauss Database with New Schema
# This script will drop and recreate the inventory_test database

Write-Host "╔═══════════════════════════════════════════════════════════════╗" -ForegroundColor Cyan
Write-Host "║     Reset Local OpenGauss Database - inventory_test          ║" -ForegroundColor Cyan
Write-Host "╚═══════════════════════════════════════════════════════════════╝" -ForegroundColor Cyan
Write-Host ""

# Configuration
$PGHOST = "localhost"
$PGPORT = "5433"
$PGUSER = "gaussdb"
$PGPASSWORD = "Gauss@123"
$PGDATABASE = "inventory_test"
$SQL_FILE = "database/inventory_test.sql"

# Set environment variable for password
$env:PGPASSWORD = $PGPASSWORD

Write-Host "Step 1: Checking if database exists..." -ForegroundColor Yellow

# Check if database exists
$checkDb = & psql -h $PGHOST -p $PGPORT -U $PGUSER -d postgres -t -c "SELECT 1 FROM pg_database WHERE datname='$PGDATABASE'" 2>$null

if ($checkDb -match "1") {
    Write-Host "  ✓ Database '$PGDATABASE' exists" -ForegroundColor Green
    Write-Host ""
    Write-Host "Step 2: Dropping existing database..." -ForegroundColor Yellow
    
    # Terminate existing connections
    & psql -h $PGHOST -p $PGPORT -U $PGUSER -d postgres -c "SELECT pg_terminate_backend(pid) FROM pg_stat_activity WHERE datname='$PGDATABASE' AND pid <> pg_backend_pid();" 2>$null | Out-Null
    
    # Drop database
    & psql -h $PGHOST -p $PGPORT -U $PGUSER -d postgres -c "DROP DATABASE IF EXISTS $PGDATABASE;" 2>$null
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host "  ✓ Database dropped successfully" -ForegroundColor Green
    } else {
        Write-Host "  ✗ Failed to drop database" -ForegroundColor Red
        exit 1
    }
} else {
    Write-Host "  ℹ Database '$PGDATABASE' does not exist" -ForegroundColor Gray
}

Write-Host ""
Write-Host "Step 3: Creating new database..." -ForegroundColor Yellow

# Create database
& psql -h $PGHOST -p $PGPORT -U $PGUSER -d postgres -c "CREATE DATABASE $PGDATABASE;" 2>$null

if ($LASTEXITCODE -eq 0) {
    Write-Host "  ✓ Database '$PGDATABASE' created successfully" -ForegroundColor Green
} else {
    Write-Host "  ✗ Failed to create database" -ForegroundColor Red
    exit 1
}

Write-Host ""
Write-Host "Step 4: Importing schema and data..." -ForegroundColor Yellow

# Check if SQL file exists
if (-not (Test-Path $SQL_FILE)) {
    Write-Host "  ✗ SQL file not found: $SQL_FILE" -ForegroundColor Red
    exit 1
}

# Import SQL file
& psql -h $PGHOST -p $PGPORT -U $PGUSER -d $PGDATABASE -f $SQL_FILE 2>$null

if ($LASTEXITCODE -eq 0) {
    Write-Host "  ✓ Schema and data imported successfully" -ForegroundColor Green
} else {
    Write-Host "  ✗ Failed to import schema" -ForegroundColor Red
    exit 1
}

Write-Host ""
Write-Host "Step 5: Verifying database setup..." -ForegroundColor Yellow

# Verify schemas
$schemas = & psql -h $PGHOST -p $PGPORT -U $PGUSER -d $PGDATABASE -t -c "SELECT schema_name FROM information_schema.schemata WHERE schema_name IN ('inventory', 'sales', 'hr', 'audit') ORDER BY schema_name;" 2>$null

Write-Host "  Schemas created:" -ForegroundColor Cyan
$schemas | ForEach-Object { 
    $schema = $_.Trim()
    if ($schema) {
        Write-Host "    * $schema" -ForegroundColor Green
    }
}

# Verify tables
$tableCount = & psql -h $PGHOST -p $PGPORT -U $PGUSER -d $PGDATABASE -t -c "SELECT COUNT(*) FROM information_schema.tables WHERE table_schema IN ('inventory', 'sales', 'hr', 'audit');" 2>$null
$tableCountTrimmed = $tableCount.Trim()
Write-Host "  Tables created: $tableCountTrimmed" -ForegroundColor Cyan

# Verify products
$productCount = & psql -h $PGHOST -p $PGPORT -U $PGUSER -d $PGDATABASE -t -c "SELECT COUNT(*) FROM inventory.products;" 2>$null
$productCountTrimmed = $productCount.Trim()
Write-Host "  Sample products: $productCountTrimmed" -ForegroundColor Cyan

# Verify employees
$employeeCount = & psql -h $PGHOST -p $PGPORT -U $PGUSER -d $PGDATABASE -t -c "SELECT COUNT(*) FROM hr.employees;" 2>$null
$employeeCountTrimmed = $employeeCount.Trim()
Write-Host "  Sample employees: $employeeCountTrimmed" -ForegroundColor Cyan

# Verify customers
$customerCount = & psql -h $PGHOST -p $PGPORT -U $PGUSER -d $PGDATABASE -t -c "SELECT COUNT(*) FROM sales.customers;" 2>$null
$customerCountTrimmed = $customerCount.Trim()
Write-Host "  Sample customers: $customerCountTrimmed" -ForegroundColor Cyan

Write-Host ""
Write-Host "╔═══════════════════════════════════════════════════════════════╗" -ForegroundColor Green
Write-Host "║              Database Setup Complete!                         ║" -ForegroundColor Green
Write-Host "╚═══════════════════════════════════════════════════════════════╝" -ForegroundColor Green
Write-Host ""
Write-Host "Connection Details:" -ForegroundColor Cyan
Write-Host "  Host: $PGHOST" -ForegroundColor White
Write-Host "  Port: $PGPORT" -ForegroundColor White
Write-Host "  Database: $PGDATABASE" -ForegroundColor White
Write-Host "  Username: $PGUSER" -ForegroundColor White
Write-Host ""
Write-Host "Connection String:" -ForegroundColor Cyan
Write-Host "  host=$PGHOST;port=$PGPORT;database=$PGDATABASE;username=$PGUSER;password=$PGPASSWORD" -ForegroundColor Yellow
Write-Host ""
Write-Host "Next Steps:" -ForegroundColor Cyan
Write-Host "  1. Update test connection strings to use 'inventory_test' database" -ForegroundColor White
Write-Host "  2. Run tests: dotnet test --filter 'Category=GroupA'" -ForegroundColor White
Write-Host ""

# Clean up environment variable
Remove-Item Env:\PGPASSWORD
