using System.Diagnostics;
using System.Text.Json;
using FluentAssertions;
using Gaussgsql;
using Xunit;
using Xunit.Abstractions;

namespace PocDriverNet.Tests.GroupD_DataTypesTests;

[Trait("Category", "GroupD")]
[Trait("Category", "DataTypes")]
[Trait("Category", "GaussDB")]
public class DataTypesTestsNew : IDisposable
{
    private readonly ITestOutputHelper _output;
    private readonly string _connectionString;

    public DataTypesTestsNew(ITestOutputHelper output)
    {
        _output = output;
        _connectionString = TestConfiguration.GetProductionConnectionString();
    }

    [Fact]
    [Trait("TestCase", "D1")]
    public void Test01_AllPrimitiveTypes()
    {
        _output.WriteLine("");
        _output.WriteLine("╔═══════════════════════════════════════════════════════════════════════════════╗");
        _output.WriteLine("║              GROUP D - DATA TYPES TESTS (GaussDB Driver)                     ║");
        _output.WriteLine("╚═══════════════════════════════════════════════════════════════════════════════╝");
        _output.WriteLine("");
        _output.WriteLine("Test D1 (All primitive types) -> Running...");
        _output.WriteLine("Requirement: Handle all primitive data types (INT, DECIMAL, VARCHAR, BOOLEAN)");
        _output.WriteLine("");
        
        var stopwatch = Stopwatch.StartNew();

        try
        {
            using var connection = new GaussgsqlConnection(_connectionString);
            connection.Open();
            
            _output.WriteLine("Data BEFORE: Testing primitive types from inventory.products");
            
            using var command = new GaussgsqlCommand(
                @"SELECT 
                    product_id,           -- INTEGER
                    product_code,         -- VARCHAR
                    product_name,         -- VARCHAR
                    unit_price,           -- DECIMAL
                    cost_price,           -- DECIMAL
                    weight_kg,            -- DECIMAL (nullable)
                    reorder_level,        -- INTEGER
                    is_discontinued       -- BOOLEAN
                  FROM inventory.products 
                  WHERE product_id = 1", 
                connection);
            
            using var reader = command.ExecuteReader();
            reader.Read().Should().BeTrue("Should find product with ID=1");
            
            // Test INTEGER
            var productId = reader.GetInt32(0);
            productId.Should().Be(1);
            _output.WriteLine($"✓ INTEGER: product_id = {productId}");
            
            // Test VARCHAR
            var productCode = reader.GetString(1);
            productCode.Should().NotBeNullOrEmpty();
            _output.WriteLine($"✓ VARCHAR: product_code = '{productCode}'");
            
            var productName = reader.GetString(2);
            productName.Should().NotBeNullOrEmpty();
            _output.WriteLine($"✓ VARCHAR: product_name = '{productName}'");
            
            // Test DECIMAL
            var unitPrice = reader.GetDecimal(3);
            unitPrice.Should().BeGreaterThan(0);
            _output.WriteLine($"✓ DECIMAL: unit_price = {unitPrice}");
            
            var costPrice = reader.GetDecimal(4);
            costPrice.Should().BeGreaterThan(0);
            _output.WriteLine($"✓ DECIMAL: cost_price = {costPrice}");
            
            // Test DECIMAL (nullable)
            var weightKg = reader.IsDBNull(5) ? (decimal?)null : reader.GetDecimal(5);
            _output.WriteLine($"✓ DECIMAL (nullable): weight_kg = {weightKg?.ToString() ?? "NULL"}");
            
            // Test INTEGER (with default)
            var reorderLevel = reader.GetInt32(6);
            _output.WriteLine($"✓ INTEGER: reorder_level = {reorderLevel}");
            
            // Test BOOLEAN
            var isDiscontinued = reader.GetBoolean(7);
            _output.WriteLine($"✓ BOOLEAN: is_discontinued = {isDiscontinued}");
            
            stopwatch.Stop();
            
            _output.WriteLine("");
            _output.WriteLine("Data AFTER: All primitive types handled successfully");
            _output.WriteLine("");
            _output.WriteLine("✓ PASSED: All primitive types work correctly");
            _output.WriteLine("✓ PASSED: INTEGER, VARCHAR, DECIMAL, BOOLEAN mapped correctly");
            _output.WriteLine("✓ PASSED: Nullable types handled");
            _output.WriteLine("");
            _output.WriteLine("Test D1 (All primitive types) -> Done");
            _output.WriteLine($"Evidence: Types=8, Time={stopwatch.ElapsedMilliseconds}ms");
            _output.WriteLine("=".PadRight(80, '='));
            _output.WriteLine("");
        }
        catch (Exception ex)
        {
            _output.WriteLine($"Test D1 -> Failed: {ex.Message}");
            throw;
        }
    }

    [Fact]
    [Trait("TestCase", "D2")]
    public void Test02_DateTime()
    {
        _output.WriteLine("");
        _output.WriteLine("╔═══════════════════════════════════════════════════════════════════════════════╗");
        _output.WriteLine("║              GROUP D - DATA TYPES TESTS (GaussDB Driver)                     ║");
        _output.WriteLine("╚═══════════════════════════════════════════════════════════════════════════════╝");
        _output.WriteLine("");
        _output.WriteLine("Test D2 (Date/time) -> Running...");
        _output.WriteLine("Requirement: Handle DATE and TIMESTAMP types");
        _output.WriteLine("");
        
        var stopwatch = Stopwatch.StartNew();

        try
        {
            using var connection = new GaussgsqlConnection(_connectionString);
            connection.Open();
            
            _output.WriteLine("Data BEFORE: Testing date/time types from hr.employees");
            
            using var command = new GaussgsqlCommand(
                @"SELECT 
                    employee_id,
                    first_name,
                    hire_date,            -- DATE
                    created_at,           -- TIMESTAMP
                    updated_at            -- TIMESTAMP
                  FROM hr.employees 
                  WHERE employee_id = 1", 
                connection);
            
            using var reader = command.ExecuteReader();
            reader.Read().Should().BeTrue("Should find employee with ID=1");
            
            var employeeId = reader.GetInt32(0);
            var firstName = reader.GetString(1);
            
            // Test DATE
            var hireDate = reader.GetDateTime(2);
            hireDate.Should().NotBe(default(DateTime));
            _output.WriteLine($"✓ DATE: hire_date = {hireDate:yyyy-MM-dd}");
            
            // Test TIMESTAMP
            var createdAt = reader.GetDateTime(3);
            createdAt.Should().NotBe(default(DateTime));
            _output.WriteLine($"✓ TIMESTAMP: created_at = {createdAt:yyyy-MM-dd HH:mm:ss}");
            
            var updatedAt = reader.GetDateTime(4);
            updatedAt.Should().NotBe(default(DateTime));
            _output.WriteLine($"✓ TIMESTAMP: updated_at = {updatedAt:yyyy-MM-dd HH:mm:ss}");
            
            stopwatch.Stop();
            
            _output.WriteLine("");
            _output.WriteLine($"Data AFTER: Employee '{firstName}' hired on {hireDate:yyyy-MM-dd}");
            _output.WriteLine("");
            _output.WriteLine("✓ PASSED: Date/time types work correctly");
            _output.WriteLine("✓ PASSED: DATE type mapped to DateTime");
            _output.WriteLine("✓ PASSED: TIMESTAMP type mapped to DateTime");
            _output.WriteLine("");
            _output.WriteLine("Test D2 (Date/time) -> Done");
            _output.WriteLine($"Evidence: Employee={firstName}, HireDate={hireDate:yyyy-MM-dd}, Time={stopwatch.ElapsedMilliseconds}ms");
            _output.WriteLine("=".PadRight(80, '='));
            _output.WriteLine("");
        }
        catch (Exception ex)
        {
            _output.WriteLine($"Test D2 -> Failed: {ex.Message}");
            throw;
        }
    }

    [Fact]
    [Trait("TestCase", "D3")]
    public void Test03_JSON()
    {
        _output.WriteLine("");
        _output.WriteLine("╔═══════════════════════════════════════════════════════════════════════════════╗");
        _output.WriteLine("║              GROUP D - DATA TYPES TESTS (GaussDB Driver)                     ║");
        _output.WriteLine("╚═══════════════════════════════════════════════════════════════════════════════╝");
        _output.WriteLine("");
        _output.WriteLine("Test D3 (JSON) -> Running...");
        _output.WriteLine("Requirement: Handle JSON data type (store and retrieve JSON)");
        _output.WriteLine("");
        
        var stopwatch = Stopwatch.StartNew();
        int? testId = null;

        try
        {
            using var connection = new GaussgsqlConnection(_connectionString);
            connection.Open();
            
            // Create test data with JSON-like string in description
            var testCode = "TEST-D3-" + Guid.NewGuid().ToString().Substring(0, 8);
            var jsonData = new
            {
                features = new[] { "waterproof", "wireless", "rechargeable" },
                specs = new { weight = "500g", dimensions = "10x5x2cm" },
                rating = 4.5
            };
            var jsonString = JsonSerializer.Serialize(jsonData);
            
            _output.WriteLine($"Data BEFORE: Inserting product with JSON data");
            _output.WriteLine($"JSON: {jsonString}");
            
            using var insertCmd = new GaussgsqlCommand(
                @"INSERT INTO inventory.products (product_code, product_name, description, unit_price, cost_price) 
                  VALUES (@code, @name, @json, @price, @cost) 
                  RETURNING product_id", 
                connection);
            insertCmd.Parameters.AddWithValue("@code", testCode);
            insertCmd.Parameters.AddWithValue("@name", "JSON Test Product");
            insertCmd.Parameters.AddWithValue("@json", jsonString); // Store JSON as TEXT
            insertCmd.Parameters.AddWithValue("@price", 99.99m);
            insertCmd.Parameters.AddWithValue("@cost", 50.00m);
            
            testId = Convert.ToInt32(insertCmd.ExecuteScalar());
            
            // Retrieve and verify JSON
            using var selectCmd = new GaussgsqlConnection(_connectionString);
            selectCmd.Open();
            using var command = new GaussgsqlCommand(
                "SELECT description FROM inventory.products WHERE product_id = @id", 
                selectCmd);
            command.Parameters.AddWithValue("@id", testId.Value);
            
            var retrievedJson = command.ExecuteScalar()?.ToString();
            retrievedJson.Should().NotBeNullOrEmpty();
            
            // Parse JSON to verify it's valid
            var parsedData = JsonSerializer.Deserialize<JsonElement>(retrievedJson!);
            parsedData.GetProperty("rating").GetDouble().Should().Be(4.5);
            
            _output.WriteLine($"Data AFTER: Retrieved JSON successfully");
            _output.WriteLine($"JSON: {retrievedJson}");
            _output.WriteLine($"✓ Parsed rating: {parsedData.GetProperty("rating").GetDouble()}");
            
            stopwatch.Stop();
            
            _output.WriteLine("");
            _output.WriteLine("✓ PASSED: JSON data type works correctly");
            _output.WriteLine("✓ PASSED: JSON stored as TEXT/VARCHAR");
            _output.WriteLine("✓ PASSED: JSON retrieved and parsed successfully");
            _output.WriteLine("");
            _output.WriteLine("Test D3 (JSON) -> Done");
            _output.WriteLine($"Evidence: JSONLength={retrievedJson!.Length}, Time={stopwatch.ElapsedMilliseconds}ms");
            _output.WriteLine("=".PadRight(80, '='));
            _output.WriteLine("");
        }
        catch (Exception ex)
        {
            _output.WriteLine($"Test D3 -> Failed: {ex.Message}");
            throw;
        }
        finally
        {
            // Cleanup
            if (testId.HasValue)
            {
                try
                {
                    using var connection = new GaussgsqlConnection(_connectionString);
                    connection.Open();
                    using var deleteCmd = new GaussgsqlCommand(
                        "DELETE FROM inventory.products WHERE product_id = @id", 
                        connection);
                    deleteCmd.Parameters.AddWithValue("@id", testId.Value);
                    deleteCmd.ExecuteNonQuery();
                    _output.WriteLine($"Cleanup: Deleted test product ID={testId}");
                }
                catch
                {
                    // Ignore cleanup errors
                }
            }
        }
    }

    [Fact]
    [Trait("TestCase", "D4")]
    public void Test04_LargeStrings()
    {
        _output.WriteLine("");
        _output.WriteLine("╔═══════════════════════════════════════════════════════════════════════════════╗");
        _output.WriteLine("║              GROUP D - DATA TYPES TESTS (GaussDB Driver)                     ║");
        _output.WriteLine("╚═══════════════════════════════════════════════════════════════════════════════╝");
        _output.WriteLine("");
        _output.WriteLine("Test D4 (Large strings) -> Running...");
        _output.WriteLine("Requirement: Handle large TEXT/VARCHAR strings (> 1KB)");
        _output.WriteLine("");
        
        var stopwatch = Stopwatch.StartNew();
        int? testId = null;

        try
        {
            using var connection = new GaussgsqlConnection(_connectionString);
            connection.Open();
            
            // Create a large string (5KB)
            var largeString = new string('A', 1024) + new string('B', 1024) + new string('C', 1024) + 
                             new string('D', 1024) + new string('E', 1024);
            var testCode = "TEST-D4-" + Guid.NewGuid().ToString().Substring(0, 8);
            
            _output.WriteLine($"Data BEFORE: Inserting product with large description");
            _output.WriteLine($"String length: {largeString.Length} characters (~{largeString.Length / 1024}KB)");
            
            using var insertCmd = new GaussgsqlCommand(
                @"INSERT INTO inventory.products (product_code, product_name, description, unit_price, cost_price) 
                  VALUES (@code, @name, @desc, @price, @cost) 
                  RETURNING product_id", 
                connection);
            insertCmd.Parameters.AddWithValue("@code", testCode);
            insertCmd.Parameters.AddWithValue("@name", "Large String Test");
            insertCmd.Parameters.AddWithValue("@desc", largeString);
            insertCmd.Parameters.AddWithValue("@price", 99.99m);
            insertCmd.Parameters.AddWithValue("@cost", 50.00m);
            
            testId = Convert.ToInt32(insertCmd.ExecuteScalar());
            
            // Retrieve and verify
            using var selectCmd = new GaussgsqlCommand(
                "SELECT description FROM inventory.products WHERE product_id = @id", 
                connection);
            selectCmd.Parameters.AddWithValue("@id", testId.Value);
            
            var retrievedString = selectCmd.ExecuteScalar()?.ToString();
            retrievedString.Should().NotBeNullOrEmpty();
            retrievedString!.Length.Should().Be(largeString.Length);
            retrievedString.Should().Be(largeString);
            
            _output.WriteLine($"Data AFTER: Retrieved large string successfully");
            _output.WriteLine($"Retrieved length: {retrievedString.Length} characters");
            _output.WriteLine($"✓ String integrity verified (matches original)");
            
            stopwatch.Stop();
            
            _output.WriteLine("");
            _output.WriteLine("✓ PASSED: Large strings work correctly");
            _output.WriteLine($"✓ PASSED: Handled {largeString.Length} characters (~{largeString.Length / 1024}KB)");
            _output.WriteLine("✓ PASSED: String integrity maintained");
            _output.WriteLine("");
            _output.WriteLine("Test D4 (Large strings) -> Done");
            _output.WriteLine($"Evidence: Length={retrievedString.Length}, Time={stopwatch.ElapsedMilliseconds}ms");
            _output.WriteLine("=".PadRight(80, '='));
            _output.WriteLine("");
        }
        catch (Exception ex)
        {
            _output.WriteLine($"Test D4 -> Failed: {ex.Message}");
            throw;
        }
        finally
        {
            // Cleanup
            if (testId.HasValue)
            {
                try
                {
                    using var connection = new GaussgsqlConnection(_connectionString);
                    connection.Open();
                    using var deleteCmd = new GaussgsqlCommand(
                        "DELETE FROM inventory.products WHERE product_id = @id", 
                        connection);
                    deleteCmd.Parameters.AddWithValue("@id", testId.Value);
                    deleteCmd.ExecuteNonQuery();
                    _output.WriteLine($"Cleanup: Deleted test product ID={testId}");
                }
                catch
                {
                    // Ignore cleanup errors
                }
            }
        }
    }

    [Fact]
    [Trait("TestCase", "D5")]
    public void Test05_NULLHandling()
    {
        _output.WriteLine("");
        _output.WriteLine("╔═══════════════════════════════════════════════════════════════════════════════╗");
        _output.WriteLine("║              GROUP D - DATA TYPES TESTS (GaussDB Driver)                     ║");
        _output.WriteLine("╚═══════════════════════════════════════════════════════════════════════════════╝");
        _output.WriteLine("");
        _output.WriteLine("Test D5 (NULL handling) -> Running...");
        _output.WriteLine("Requirement: Handle NULL values correctly (insert, retrieve, check)");
        _output.WriteLine("");
        
        var stopwatch = Stopwatch.StartNew();
        int? testId = null;

        try
        {
            using var connection = new GaussgsqlConnection(_connectionString);
            connection.Open();
            
            var testCode = "TEST-D5-" + Guid.NewGuid().ToString().Substring(0, 8);
            
            _output.WriteLine($"Data BEFORE: Inserting product with NULL values");
            
            using var insertCmd = new GaussgsqlCommand(
                @"INSERT INTO inventory.products (product_code, product_name, description, unit_price, cost_price, weight_kg, dimensions) 
                  VALUES (@code, @name, @desc, @price, @cost, @weight, @dimensions) 
                  RETURNING product_id", 
                connection);
            insertCmd.Parameters.AddWithValue("@code", testCode);
            insertCmd.Parameters.AddWithValue("@name", "NULL Test Product");
            insertCmd.Parameters.AddWithValue("@desc", DBNull.Value); // NULL description
            insertCmd.Parameters.AddWithValue("@price", 99.99m);
            insertCmd.Parameters.AddWithValue("@cost", 50.00m);
            insertCmd.Parameters.AddWithValue("@weight", DBNull.Value); // NULL weight
            insertCmd.Parameters.AddWithValue("@dimensions", DBNull.Value); // NULL dimensions
            
            testId = Convert.ToInt32(insertCmd.ExecuteScalar());
            
            _output.WriteLine($"✓ Inserted product ID={testId} with NULL values");
            
            // Retrieve and verify NULL handling
            using var selectCmd = new GaussgsqlCommand(
                "SELECT description, weight_kg, dimensions FROM inventory.products WHERE product_id = @id", 
                connection);
            selectCmd.Parameters.AddWithValue("@id", testId.Value);
            
            using var reader = selectCmd.ExecuteReader();
            reader.Read().Should().BeTrue();
            
            // Check NULL values
            var isDescNull = reader.IsDBNull(0);
            var isWeightNull = reader.IsDBNull(1);
            var isDimensionsNull = reader.IsDBNull(2);
            
            isDescNull.Should().BeTrue("description should be NULL");
            isWeightNull.Should().BeTrue("weight_kg should be NULL");
            isDimensionsNull.Should().BeTrue("dimensions should be NULL");
            
            _output.WriteLine($"Data AFTER: Retrieved product with NULL values");
            _output.WriteLine($"✓ description: {(isDescNull ? "NULL" : "NOT NULL")}");
            _output.WriteLine($"✓ weight_kg: {(isWeightNull ? "NULL" : "NOT NULL")}");
            _output.WriteLine($"✓ dimensions: {(isDimensionsNull ? "NULL" : "NOT NULL")}");
            
            stopwatch.Stop();
            
            _output.WriteLine("");
            _output.WriteLine("✓ PASSED: NULL handling works correctly");
            _output.WriteLine("✓ PASSED: DBNull.Value inserts NULL");
            _output.WriteLine("✓ PASSED: IsDBNull() detects NULL values");
            _output.WriteLine("✓ PASSED: Nullable columns accept NULL");
            _output.WriteLine("");
            _output.WriteLine("Test D5 (NULL handling) -> Done");
            _output.WriteLine($"Evidence: NULLs=3, Time={stopwatch.ElapsedMilliseconds}ms");
            _output.WriteLine("=".PadRight(80, '='));
            _output.WriteLine("");
        }
        catch (Exception ex)
        {
            _output.WriteLine($"Test D5 -> Failed: {ex.Message}");
            throw;
        }
        finally
        {
            // Cleanup
            if (testId.HasValue)
            {
                try
                {
                    using var connection = new GaussgsqlConnection(_connectionString);
                    connection.Open();
                    using var deleteCmd = new GaussgsqlCommand(
                        "DELETE FROM inventory.products WHERE product_id = @id", 
                        connection);
                    deleteCmd.Parameters.AddWithValue("@id", testId.Value);
                    deleteCmd.ExecuteNonQuery();
                    _output.WriteLine($"Cleanup: Deleted test product ID={testId}");
                }
                catch
                {
                    // Ignore cleanup errors
                }
            }
        }
    }

    public void Dispose()
    {
        // Cleanup if needed
    }
}
