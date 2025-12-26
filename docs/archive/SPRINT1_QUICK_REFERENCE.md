# Sprint 1 - Quick Reference Guide

## 🚀 Quick Start

### Run All Sprint 1 Tests
```powershell
dotnet test --filter "Category=GroupA|Category=GroupB|Category=GroupD|Category=GroupN"
```

### Run Individual Groups
```powershell
dotnet test --filter "Category=GroupA"  # Connectivity (6 tests)
dotnet test --filter "Category=GroupB"  # CRUD (5 tests)
dotnet test --filter "Category=GroupD"  # Parameter Mapping (5 tests)
dotnet test --filter "Category=GroupN"  # Error Handling (4 tests)
```

---

## 📊 Test Status

| Group | Tests | Status | Pass Rate |
|-------|-------|--------|-----------|
| D | 5 | ✅ Validated | 100% (5/5) |
| N | 4 | ✅ Validated | 100% (4/4) |
| A | 6 | ⏳ Ready | - |
| B | 5 | ⏳ Ready | - |

---

## 🔧 Connection Strings

### Production (Current)
```
host=110.239.88.7;port=5432;database=inventory_test;username=root;password=PelindoTesting!;sslmode=Require;Trust Server Certificate=true
```

### Local (Development)
```
host=localhost;port=5433;database=inventory_test;username=gaussdb;password=Gauss@123
```

---

## 🔄 Switch Environments

### To Production
```powershell
.\scripts\switch-to-production.ps1
```

### To Local
```powershell
.\scripts\rollback-to-local.ps1
```

---

## 📁 Key Files

### Test Files
- `tests/PocDriverNet.Tests/Group A - Connectivity Tests.cs`
- `tests/PocDriverNet.Tests/Group B - CRUD Operations Tests.cs`
- `tests/PocDriverNet.Tests/Group D - Parameter Mapping Tests.cs`
- `tests/PocDriverNet.Tests/Group N - Error Handling Tests.cs`

### Documentation
- `docs/SPRINT1_PRODUCTION_VALIDATION.md` - Full documentation
- `docs/SPRINT1_EXECUTIVE_SUMMARY.md` - Executive summary
- `PRODUCTION_VALIDATION_CHECKLIST.md` - Validation checklist

### Scripts
- `scripts/switch-to-production.ps1` - Switch to production
- `scripts/rollback-to-local.ps1` - Rollback to local
- `scripts/setup-inventory-db.ps1` - Setup database

### Database
- `database/inventory_test.sql` - Schema definition

---

## ✅ Validated Features

### Group D - Parameter Mapping ✅
- ✅ Primitive types (Int, Long, Bool, Float, Double, Decimal, String)
- ✅ DateTime & TimeSpan (with timezone handling)
- ✅ JSON/JSONB (nested objects, arrays)
- ✅ Large strings (100B - 100KB)
- ✅ NULL handling (all types)

### Group N - Error Handling ✅
- ✅ Duplicate key error (23505)
- ✅ Foreign key violation (23503)
- ✅ Timeout handling
- ✅ Network error handling

---

## 🐛 Common Issues & Fixes

### Issue 1: SSL Connection Failed
**Error**: `SSL connection required`  
**Fix**: Ensure connection string has `sslmode=Require;Trust Server Certificate=true`

### Issue 2: Timezone Mismatch
**Error**: DateTime off by 7 hours  
**Cause**: Server uses WIB (UTC+7)  
**Fix**: Use timezone-aware comparisons

### Issue 3: Parameter Not Found
**Error**: `Parameter @Name not found`  
**Fix**: Use database column names (`@ProductName` not `@Name`)

### Issue 4: Table Not Found
**Error**: `relation "products" does not exist`  
**Fix**: Use schema-qualified names (`inventory.products`)

---

## 📊 Database Schema

### Schemas
- `inventory` - Products, categories, warehouses, stock
- `sales` - Customers, orders, invoices
- `hr` - Employees
- `audit` - Change logs, price history

### Key Tables
```sql
inventory.products (product_id, product_code, product_name, unit_price, cost_price)
inventory.categories (category_id, category_name, parent_category_id)
inventory.warehouses (warehouse_id, warehouse_code, warehouse_name)
sales.customers (customer_id, customer_code, customer_name)
hr.employees (employee_id, employee_code, first_name, last_name)
```

---

## 🎯 Test Commands

### Run Specific Test
```powershell
dotnet test --filter "TestCase=D1"  # Primitive types
dotnet test --filter "TestCase=D2"  # DateTime types
dotnet test --filter "TestCase=N1"  # Duplicate key error
dotnet test --filter "TestCase=A1"  # Connection open/close
```

### Run with Detailed Output
```powershell
dotnet test --filter "Category=GroupD" --logger "console;verbosity=detailed"
```

### Run with Normal Output
```powershell
dotnet test --filter "Category=GroupD" --logger "console;verbosity=normal"
```

---

## 📈 Performance Benchmarks

| Operation | Time | Status |
|-----------|------|--------|
| Connection Open | ~50ms | ✅ Good |
| Simple Query | ~30ms | ✅ Excellent |
| Parameterized Query | ~50ms | ✅ Good |
| INSERT | ~70ms | ✅ Good |
| UPDATE | ~60ms | ✅ Good |
| DELETE | ~50ms | ✅ Good |
| JSON Query | ~500ms | ✅ Acceptable |
| Large String (100KB) | ~120ms | ✅ Good |

---

## 🔍 Troubleshooting

### Check Connection
```powershell
Test-NetConnection -ComputerName 110.239.88.7 -Port 5432
```

### Check Database
```sql
SELECT version();
SELECT current_database();
SELECT current_schema();
```

### Check Tables
```sql
SELECT table_schema, table_name 
FROM information_schema.tables 
WHERE table_schema IN ('inventory', 'sales', 'hr', 'audit')
ORDER BY table_schema, table_name;
```

### Check Data
```sql
SELECT COUNT(*) FROM inventory.products;
SELECT COUNT(*) FROM hr.employees;
SELECT COUNT(*) FROM sales.customers;
```

---

## 📞 Quick Contacts

### Issues
- **SSL/Connection**: Check VPN, verify connection string
- **Schema/Table**: Verify database setup, check schema names
- **Tests Failing**: Check diagnostics, review error messages
- **Performance**: Check network, verify server load

### Support
- **Technical**: Development Team
- **Database**: DBA Team
- **Network**: IT Support
- **Vendor**: Huawei GaussDB Support

---

## ✅ Checklist

### Before Testing
- [ ] VPN connected
- [ ] Connection string updated
- [ ] Database schema verified
- [ ] Backup created

### During Testing
- [ ] Run tests one group at a time
- [ ] Document any failures
- [ ] Check error messages
- [ ] Verify data integrity

### After Testing
- [ ] Review test results
- [ ] Document findings
- [ ] Update status
- [ ] Plan next steps

---

## 🎯 Success Criteria

- ✅ All tests pass (100% success rate)
- ✅ SSL connection works
- ✅ No data corruption
- ✅ Performance acceptable (< 5s total)
- ✅ Error handling robust

---

**Last Updated**: December 10, 2024  
**Version**: 1.0  
**Status**: Active
