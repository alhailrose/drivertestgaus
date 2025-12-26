# Setup inventory_test database in OpenGauss Docker
Write-Host "Setup inventory_test Database in OpenGauss" -ForegroundColor Cyan
Write-Host "==========================================" -ForegroundColor Cyan
Write-Host ""

# Wait for OpenGauss to be ready
Write-Host "Step 1: Waiting for OpenGauss to be ready..." -ForegroundColor Yellow
Start-Sleep -Seconds 5
Write-Host "  Done" -ForegroundColor Green

# Copy SQL file to container
Write-Host ""
Write-Host "Step 2: Copying SQL file to container..." -ForegroundColor Yellow
docker cp database/inventory_test.sql opengauss:/tmp/inventory_test.sql
Write-Host "  SQL file copied" -ForegroundColor Green

# Create database
Write-Host ""
Write-Host "Step 3: Creating database..." -ForegroundColor Yellow
docker exec opengauss su - omm -c "gsql -d postgres -c 'CREATE DATABASE inventory_test;'"
Write-Host "  Database created (or already exists)" -ForegroundColor Green

# Import schema and data
Write-Host ""
Write-Host "Step 4: Importing schema and data..." -ForegroundColor Yellow
docker exec opengauss su - omm -c "gsql -d inventory_test -f /tmp/inventory_test.sql"
Write-Host "  Schema imported" -ForegroundColor Green

# Verify setup
Write-Host ""
Write-Host "Step 5: Verifying database setup..." -ForegroundColor Yellow
Write-Host ""

Write-Host "Schemas:" -ForegroundColor Cyan
docker exec opengauss su - omm -c "gsql -d inventory_test -t -c 'SELECT schema_name FROM information_schema.schemata WHERE schema_name IN (''inventory'', ''sales'', ''hr'', ''audit'') ORDER BY schema_name;'"

Write-Host ""
Write-Host "Sample Data:" -ForegroundColor Cyan
docker exec opengauss su - omm -c "gsql -d inventory_test -t -c 'SELECT COUNT(*) as products FROM inventory.products;'"
docker exec opengauss su - omm -c "gsql -d inventory_test -t -c 'SELECT COUNT(*) as employees FROM hr.employees;'"
docker exec opengauss su - omm -c "gsql -d inventory_test -t -c 'SELECT COUNT(*) as customers FROM sales.customers;'"

Write-Host ""
Write-Host "==========================================" -ForegroundColor Green
Write-Host "Database Setup Complete!" -ForegroundColor Green
Write-Host "==========================================" -ForegroundColor Green
Write-Host ""
Write-Host "Connection String:" -ForegroundColor Cyan
Write-Host "host=localhost;port=5433;database=inventory_test;username=gaussdb;password=Gauss@123" -ForegroundColor Yellow
Write-Host ""
