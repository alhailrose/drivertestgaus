using System.Diagnostics;
using FluentAssertions;
using Gaussgsql;
using Xunit;
using Xunit.Abstractions;

namespace PocDriverNet.Tests.GroupB_CrudOperationsTests;

[Trait("Category", "GroupB")]
[Trait("Category", "CRUD")]
[Trait("Category", "GaussDB")]
public class CrudTestsNew : IDisposable
{
    private readonly ITestOutputHelper _output;
    private readonly string _connectionString;

    public CrudTestsNew(ITestOutputHelper output)
    {
        _output = output;
        _connectionString = TestConfiguration.GetProductionConnectionString();
    }

    [Fact]
    [Trait("TestCase", "B1")]
    public void Test01_SimpleSelect()
    {
        _output.WriteLine("");
        _output.WriteLine("╔═══════════════════════════════════════════════════════════════════════════════╗");
        _output.WriteLine("║              GROUP B - CRUD OPERATIONS TESTS (GaussDB Driver)                ║");
        _output.WriteLine("╚═══════════════════════════════════════════════════════════════════════════════╝");
        _output.WriteLine("");
        _output.WriteLine("Test B1 (Simple SELECT) -> Running...");
        _output.WriteLine("Requirement: Execute simple SELECT query to retrieve all records");
        _output.WriteLine("");
        
        var stopwatch = Stopwatch.StartNew();

        try
        {
            using var connection = new GaussgsqlConnection(_connectionString);
            connection.Open();
            
            using var command = new GaussgsqlCommand(
                "SELECT product_id, product_code, product_name, unit_price FROM inventory.products ORDER BY product_id LIMIT 5", 
                connection);
            
            using var reader = command.ExecuteReader();
            
            var count = 0;
            _output.WriteLine("Data AFTER: Retrieved products:");
            while (reader.Read())
            {
                count++;
                var id = reader.GetInt32(0);
                var code = reader.GetString(1);
                var name = reader.GetString(2);
                var price = reader.GetDecimal(3);
                _output.WriteLine($"  {count}. ID={id}, Code={code}, Name={name}, Price=${price}");
            }
            
            stopwatch.Stop();
            
            count.Should().BeGreaterThan(0, "Should retrieve at least one product");
            
            _output.WriteLine("");
            _output.WriteLine("✓ PASSED: Simple SELECT executed successfully");
            _output.WriteLine($"✓ PASSED: Retrieved {count} products");
            _output.WriteLine("✓ PASSED: GaussgsqlDataReader reads all columns correctly");
            _output.WriteLine("");
            _output.WriteLine("Test B1 (Simple SELECT) -> Done");
            _output.WriteLine($"Evidence: Rows={count}, Time={stopwatch.ElapsedMilliseconds}ms");
            _output.WriteLine("=".PadRight(80, '='));
            _output.WriteLine("");
        }
        catch (Exception ex)
        {
            _output.WriteLine($"Test B1 -> Failed: {ex.Message}");
            throw;
        }
    }

    [Fact]
    [Trait("TestCase", "B2")]
    public void Test02_ParamSelect()
    {
        _output.WriteLine("");
        _output.WriteLine("╔═══════════════════════════════════════════════════════════════════════════════╗");
        _output.WriteLine("║              GROUP B - CRUD OPERATIONS TESTS (GaussDB Driver)                ║");
        _output.WriteLine("╚═══════════════════════════════════════════════════════════════════════════════╝");
        _output.WriteLine("");
        _output.WriteLine("Test B2 (Param SELECT) -> Running...");
        _output.WriteLine("Requirement: Execute parameterized SELECT with WHERE clause");
        _output.WriteLine("");
        
        var stopwatch = Stopwatch.StartNew();

        try
        {
            using var connection = new GaussgsqlConnection(_connectionString);
            connection.Open();
            
            using var command = new GaussgsqlCommand(
                "SELECT product_id, product_name, unit_price FROM inventory.products WHERE unit_price >= @minPrice ORDER BY unit_price", 
                connection);
            
            command.Parameters.AddWithValue("@minPrice", 100.00m);
            
            using var reader = command.ExecuteReader();
            
            var count = 0;
            _output.WriteLine("Data AFTER: Products with price >= $100:");
            while (reader.Read())
            {
                count++;
                var id = reader.GetInt32(0);
                var name = reader.GetString(1);
                var price = reader.GetDecimal(2);
                _output.WriteLine($"  {count}. ID={id}, Name={name}, Price=${price}");
                
                price.Should().BeGreaterOrEqualTo(100.00m, "All products should match filter");
            }
            
            stopwatch.Stop();
            
            count.Should().BeGreaterThan(0, "Should find products with price >= $100");
            
            _output.WriteLine("");
            _output.WriteLine("✓ PASSED: Param SELECT executed successfully");
            _output.WriteLine($"✓ PASSED: Retrieved {count} products matching filter");
            _output.WriteLine("✓ PASSED: GaussgsqlParameter works correctly");
            _output.WriteLine("✓ PASSED: All results match WHERE clause (price >= $100)");
            _output.WriteLine("");
            _output.WriteLine("Test B2 (Param SELECT) -> Done");
            _output.WriteLine($"Evidence: Rows={count}, Filter=price>=100, Time={stopwatch.ElapsedMilliseconds}ms");
            _output.WriteLine("=".PadRight(80, '='));
            _output.WriteLine("");
        }
        catch (Exception ex)
        {
            _output.WriteLine($"Test B2 -> Failed: {ex.Message}");
            throw;
        }
    }

    [Fact]
    [Trait("TestCase", "B3")]
    public void Test03_InsertWithIdentityReturned()
    {
        _output.WriteLine("");
        _output.WriteLine("╔═══════════════════════════════════════════════════════════════════════════════╗");
        _output.WriteLine("║              GROUP B - CRUD OPERATIONS TESTS (GaussDB Driver)                ║");
        _output.WriteLine("╚═══════════════════════════════════════════════════════════════════════════════╝");
        _output.WriteLine("");
        _output.WriteLine("Test B3 (INSERT with identity returned) -> Running...");
        _output.WriteLine("Requirement: INSERT record and return auto-generated ID using RETURNING clause");
        _output.WriteLine("");
        
        var stopwatch = Stopwatch.StartNew();
        int? newId = null;

        try
        {
            using var connection = new GaussgsqlConnection(_connectionString);
            connection.Open();
            
            var testCode = "TEST-B3-" + Guid.NewGuid().ToString().Substring(0, 8);
            
            _output.WriteLine($"Data BEFORE: Inserting product with code: {testCode}");
            
            using var command = new GaussgsqlCommand(
                @"INSERT INTO inventory.products (product_code, product_name, description, unit_price, cost_price) 
                  VALUES (@code, @name, @desc, @price, @cost) 
                  RETURNING product_id", 
                connection);
            
            command.Parameters.AddWithValue("@code", testCode);
            command.Parameters.AddWithValue("@name", "Test Product B3");
            command.Parameters.AddWithValue("@desc", "Test INSERT");
            command.Parameters.AddWithValue("@price", 99.99m);
            command.Parameters.AddWithValue("@cost", 50.00m);
            
            var result = command.ExecuteScalar();
            newId = Convert.ToInt32(result);
            
            stopwatch.Stop();
            
            newId.Should().NotBeNull("RETURNING should return generated ID");
            newId.Should().BeGreaterThan(0, "Generated ID should be positive");
            
            _output.WriteLine($"Data AFTER: Product inserted with ID: {newId}");
            
            // Verify insert
            using var verifyCmd = new GaussgsqlCommand(
                "SELECT product_name, unit_price FROM inventory.products WHERE product_id = @id", 
                connection);
            verifyCmd.Parameters.AddWithValue("@id", newId.Value);
            
            using var reader = verifyCmd.ExecuteReader();
            reader.Read().Should().BeTrue("Inserted product should exist");
            var name = reader.GetString(0);
            var price = reader.GetDecimal(1);
            
            name.Should().Be("Test Product B3");
            price.Should().Be(99.99m);
            
            _output.WriteLine($"✓ Verified: Name={name}, Price=${price}");
            
            _output.WriteLine("");
            _output.WriteLine("✓ PASSED: INSERT with identity returned works");
            _output.WriteLine($"✓ PASSED: Generated ID: {newId}");
            _output.WriteLine("✓ PASSED: RETURNING clause works correctly");
            _output.WriteLine("✓ PASSED: Data persisted and verified");
            _output.WriteLine("");
            _output.WriteLine("Test B3 (INSERT with identity returned) -> Done");
            _output.WriteLine($"Evidence: NewID={newId}, Time={stopwatch.ElapsedMilliseconds}ms");
            _output.WriteLine("=".PadRight(80, '='));
            _output.WriteLine("");
        }
        catch (Exception ex)
        {
            _output.WriteLine($"Test B3 -> Failed: {ex.Message}");
            throw;
        }
        finally
        {
            // Cleanup
            if (newId.HasValue)
            {
                try
                {
                    using var connection = new GaussgsqlConnection(_connectionString);
                    connection.Open();
                    using var deleteCmd = new GaussgsqlCommand(
                        "DELETE FROM inventory.products WHERE product_id = @id", 
                        connection);
                    deleteCmd.Parameters.AddWithValue("@id", newId.Value);
                    deleteCmd.ExecuteNonQuery();
                    _output.WriteLine($"Cleanup: Deleted test product ID={newId}");
                }
                catch
                {
                    // Ignore cleanup errors
                }
            }
        }
    }

    [Fact]
    [Trait("TestCase", "B4")]
    public void Test04_Update()
    {
        _output.WriteLine("");
        _output.WriteLine("╔═══════════════════════════════════════════════════════════════════════════════╗");
        _output.WriteLine("║              GROUP B - CRUD OPERATIONS TESTS (GaussDB Driver)                ║");
        _output.WriteLine("╚═══════════════════════════════════════════════════════════════════════════════╝");
        _output.WriteLine("");
        _output.WriteLine("Test B4 (UPDATE) -> Running...");
        _output.WriteLine("Requirement: UPDATE existing record and verify changes");
        _output.WriteLine("");
        
        var stopwatch = Stopwatch.StartNew();
        int? testId = null;

        try
        {
            using var connection = new GaussgsqlConnection(_connectionString);
            connection.Open();
            
            // First, insert a test record
            var testCode = "TEST-B4-" + Guid.NewGuid().ToString().Substring(0, 8);
            using var insertCmd = new GaussgsqlCommand(
                @"INSERT INTO inventory.products (product_code, product_name, description, unit_price, cost_price) 
                  VALUES (@code, @name, @desc, @price, @cost) 
                  RETURNING product_id", 
                connection);
            insertCmd.Parameters.AddWithValue("@code", testCode);
            insertCmd.Parameters.AddWithValue("@name", "Original Name");
            insertCmd.Parameters.AddWithValue("@desc", "Original Description");
            insertCmd.Parameters.AddWithValue("@price", 100.00m);
            insertCmd.Parameters.AddWithValue("@cost", 50.00m);
            
            testId = Convert.ToInt32(insertCmd.ExecuteScalar());
            
            _output.WriteLine($"Data BEFORE: ID={testId}, Name='Original Name', Price=$100.00");
            
            // Now UPDATE the record
            using var updateCmd = new GaussgsqlCommand(
                @"UPDATE inventory.products 
                  SET product_name = @name, unit_price = @price, description = @desc 
                  WHERE product_id = @id", 
                connection);
            updateCmd.Parameters.AddWithValue("@id", testId.Value);
            updateCmd.Parameters.AddWithValue("@name", "Updated Name");
            updateCmd.Parameters.AddWithValue("@price", 200.00m);
            updateCmd.Parameters.AddWithValue("@desc", "Updated Description");
            
            var rowsAffected = updateCmd.ExecuteNonQuery();
            
            stopwatch.Stop();
            
            rowsAffected.Should().Be(1, "Should update exactly 1 row");
            
            // Verify update
            using var verifyCmd = new GaussgsqlCommand(
                "SELECT product_name, unit_price, description FROM inventory.products WHERE product_id = @id", 
                connection);
            verifyCmd.Parameters.AddWithValue("@id", testId.Value);
            
            using var reader = verifyCmd.ExecuteReader();
            reader.Read().Should().BeTrue();
            var name = reader.GetString(0);
            var price = reader.GetDecimal(1);
            var desc = reader.GetString(2);
            
            name.Should().Be("Updated Name");
            price.Should().Be(200.00m);
            desc.Should().Be("Updated Description");
            
            _output.WriteLine($"Data AFTER: ID={testId}, Name='{name}', Price=${price}");
            
            _output.WriteLine("");
            _output.WriteLine("✓ PASSED: UPDATE executed successfully");
            _output.WriteLine($"✓ PASSED: Rows affected: {rowsAffected}");
            _output.WriteLine("✓ PASSED: Changes verified (Name, Price, Description updated)");
            _output.WriteLine("");
            _output.WriteLine("Test B4 (UPDATE) -> Done");
            _output.WriteLine($"Evidence: RowsAffected={rowsAffected}, Time={stopwatch.ElapsedMilliseconds}ms");
            _output.WriteLine("=".PadRight(80, '='));
            _output.WriteLine("");
        }
        catch (Exception ex)
        {
            _output.WriteLine($"Test B4 -> Failed: {ex.Message}");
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
    [Trait("TestCase", "B5")]
    public void Test05_Delete()
    {
        _output.WriteLine("");
        _output.WriteLine("╔═══════════════════════════════════════════════════════════════════════════════╗");
        _output.WriteLine("║              GROUP B - CRUD OPERATIONS TESTS (GaussDB Driver)                ║");
        _output.WriteLine("╚═══════════════════════════════════════════════════════════════════════════════╝");
        _output.WriteLine("");
        _output.WriteLine("Test B5 (DELETE) -> Running...");
        _output.WriteLine("Requirement: DELETE record and verify removal");
        _output.WriteLine("");
        
        var stopwatch = Stopwatch.StartNew();
        int? testId = null;

        try
        {
            using var connection = new GaussgsqlConnection(_connectionString);
            connection.Open();
            
            // First, insert a test record
            var testCode = "TEST-B5-" + Guid.NewGuid().ToString().Substring(0, 8);
            using var insertCmd = new GaussgsqlCommand(
                @"INSERT INTO inventory.products (product_code, product_name, description, unit_price, cost_price) 
                  VALUES (@code, @name, @desc, @price, @cost) 
                  RETURNING product_id", 
                connection);
            insertCmd.Parameters.AddWithValue("@code", testCode);
            insertCmd.Parameters.AddWithValue("@name", "To Be Deleted");
            insertCmd.Parameters.AddWithValue("@desc", "Test DELETE");
            insertCmd.Parameters.AddWithValue("@price", 50.00m);
            insertCmd.Parameters.AddWithValue("@cost", 25.00m);
            
            testId = Convert.ToInt32(insertCmd.ExecuteScalar());
            
            _output.WriteLine($"Data BEFORE: Created test product ID={testId}");
            
            // Now DELETE the record
            using var deleteCmd = new GaussgsqlCommand(
                "DELETE FROM inventory.products WHERE product_id = @id", 
                connection);
            deleteCmd.Parameters.AddWithValue("@id", testId.Value);
            
            var rowsAffected = deleteCmd.ExecuteNonQuery();
            
            stopwatch.Stop();
            
            rowsAffected.Should().Be(1, "Should delete exactly 1 row");
            
            // Verify deletion
            using var verifyCmd = new GaussgsqlCommand(
                "SELECT COUNT(*) FROM inventory.products WHERE product_id = @id", 
                connection);
            verifyCmd.Parameters.AddWithValue("@id", testId.Value);
            
            var count = Convert.ToInt32(verifyCmd.ExecuteScalar());
            count.Should().Be(0, "Product should no longer exist");
            
            _output.WriteLine($"Data AFTER: Product ID={testId} deleted successfully");
            _output.WriteLine($"✓ Verified: Product no longer exists (count={count})");
            
            _output.WriteLine("");
            _output.WriteLine("✓ PASSED: DELETE executed successfully");
            _output.WriteLine($"✓ PASSED: Rows affected: {rowsAffected}");
            _output.WriteLine("✓ PASSED: Record removed from database");
            _output.WriteLine("");
            _output.WriteLine("Test B5 (DELETE) -> Done");
            _output.WriteLine($"Evidence: RowsAffected={rowsAffected}, Time={stopwatch.ElapsedMilliseconds}ms");
            _output.WriteLine("=".PadRight(80, '='));
            _output.WriteLine("");
            
            testId = null; // Mark as deleted, no cleanup needed
        }
        catch (Exception ex)
        {
            _output.WriteLine($"Test B5 -> Failed: {ex.Message}");
            throw;
        }
        finally
        {
            // Cleanup (in case delete failed)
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
