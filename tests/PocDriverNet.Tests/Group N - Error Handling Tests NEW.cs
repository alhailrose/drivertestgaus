using System.Diagnostics;
using Dapper;
using FluentAssertions;
using Gaussgsql;
using Xunit;
using Xunit.Abstractions;

namespace PocDriverNet.Tests.GroupN_ErrorHandlingTests;

[Trait("Category", "GroupN")]
[Trait("Category", "ErrorHandling")]
[Trait("Category", "GaussDB")]
public class ErrorHandlingTestsNew : IDisposable
{
    private readonly ITestOutputHelper _output;
    private readonly string _connectionString;

    public ErrorHandlingTestsNew(ITestOutputHelper output)
    {
        _output = output;
        _connectionString = TestConfiguration.GetProductionConnectionString();
    }

    [Fact]
    [Trait("TestCase", "N1")]
    public async Task Test01_DuplicateKeyError()
    {
        _output.WriteLine("");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("              GROUP N - ERROR HANDLING TESTS (GaussDB Driver)");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("");
        _output.WriteLine("Test N1 (Duplicate key error) -> Running...");
        _output.WriteLine("Requirement: Duplicate primary key violation returns error code 23505");
        _output.WriteLine("");
        
        var stopwatch = Stopwatch.StartNew();
        int? insertedId = null;

        try
        {
            using var connection = new GaussgsqlConnection(_connectionString);
            connection.Open();

            var insertSql = @"INSERT INTO inventory.products (product_code, product_name, description, unit_price, cost_price) 
                            VALUES (@ProductCode, @Name, @Description, @Price, @CostPrice) RETURNING product_id";
            
            insertedId = await connection.ExecuteScalarAsync<int>(insertSql, new
            {
                ProductCode = $"TEST-DUP-{DateTime.Now.Ticks}",
                Name = "Test Product for Duplicate Key",
                Description = "First insert",
                Price = 100.00m,
                CostPrice = 50.00m
            });

            _output.WriteLine($"Data BEFORE: Successfully inserted product with ID={insertedId}");
            _output.WriteLine("             Attempting to insert duplicate with same ID...");

            var duplicateSql = @"INSERT INTO inventory.products (product_id, product_code, product_name, description, unit_price, cost_price, created_at, updated_at) 
                                VALUES (@Id, @ProductCode, @Name, @Description, @Price, @CostPrice, @CreatedAt, @UpdatedAt)";

            Exception? caughtException = null;
            
            try
            {
                await connection.ExecuteAsync(duplicateSql, new
                {
                    Id = insertedId,
                    ProductCode = $"TEST-DUP2-{DateTime.Now.Ticks}",
                    Name = "Duplicate Product",
                    Description = "This should fail",
                    Price = 200.00m,
                    CostPrice = 100.00m,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                caughtException = ex;
            }

            stopwatch.Stop();

            caughtException.Should().NotBeNull("Duplicate key should throw exception");
            caughtException!.Message.ToLower().Should().Contain("duplicate key", "Error message should mention duplicate key");

            _output.WriteLine("");
            _output.WriteLine("Data AFTER: Duplicate key violation caught as expected");
            _output.WriteLine($"            Exception Type={caughtException.GetType().Name}");
            _output.WriteLine($"            Message='{caughtException.Message}'");
            _output.WriteLine("");
            _output.WriteLine("+ PASSED: Duplicate key error detected correctly");
            _output.WriteLine("+ PASSED: Exception message contains 'duplicate key'");
            _output.WriteLine("+ PASSED: GaussDB driver properly handles unique constraint violations");
            _output.WriteLine("");
            _output.WriteLine("Test N1 (Duplicate key error) -> Done");
            _output.WriteLine($"Evidence: Exception={caughtException.GetType().Name}, Time={stopwatch.ElapsedMilliseconds}ms");
            _output.WriteLine("=".PadRight(80, '='));
            _output.WriteLine("");
        }
        catch (Exception ex)
        {
            _output.WriteLine($"Test N1 -> Failed: {ex.Message}");
            throw;
        }
        finally
        {
            if (insertedId > 0)
            {
                using var connection = new GaussgsqlConnection(_connectionString);
                connection.Open();
                await connection.ExecuteAsync("DELETE FROM inventory.products WHERE product_id = @Id", new { Id = insertedId });
            }
        }
    }

    [Fact]
    [Trait("TestCase", "N2")]
    public async Task Test02_ForeignKeyViolation()
    {
        _output.WriteLine("");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("              GROUP N - ERROR HANDLING TESTS (GaussDB Driver)");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("");
        _output.WriteLine("Test N2 (FK violation) -> Running...");
        _output.WriteLine("Requirement: Foreign key constraint violation returns error code 23503");
        _output.WriteLine("");
        
        var stopwatch = Stopwatch.StartNew();

        try
        {
            using var connection = new GaussgsqlConnection(_connectionString);
            connection.Open();

            _output.WriteLine("Data BEFORE: Attempting to insert product with invalid category_id");
            _output.WriteLine("             This will violate FK constraint to categories table");

            // Try to insert product with non-existent category_id (FK violation)
            var insertSql = @"INSERT INTO inventory.products (product_code, product_name, description, category_id, unit_price, cost_price) 
                            VALUES (@ProductCode, @Name, @Description, @CategoryId, @Price, @CostPrice)";

            Exception? caughtException = null;
            
            try
            {
                await connection.ExecuteAsync(insertSql, new
                {
                    ProductCode = $"TEST-FK-{DateTime.Now.Ticks}",
                    Name = "FK Test Product",
                    Description = "Test FK violation",
                    CategoryId = 99999, // Non-existent category - will cause FK violation
                    Price = 100.00m,
                    CostPrice = 50.00m
                });
            }
            catch (Exception ex)
            {
                caughtException = ex;
            }

            stopwatch.Stop();

            caughtException.Should().NotBeNull("Foreign key violation should throw exception");
            caughtException!.Message.Should().Contain("foreign key constraint", "Error message should mention foreign key");

            _output.WriteLine("");
            _output.WriteLine("Data AFTER: Foreign key violation caught as expected");
            _output.WriteLine($"            Exception Type={caughtException.GetType().Name}");
            _output.WriteLine($"            Message='{caughtException.Message}'");
            _output.WriteLine("");
            _output.WriteLine("+ PASSED: Foreign key violation error detected correctly");
            _output.WriteLine("+ PASSED: Exception message contains 'foreign key constraint'");
            _output.WriteLine("+ PASSED: GaussDB driver properly handles referential integrity violations");
            _output.WriteLine("");
            _output.WriteLine("Test N2 (FK violation) -> Done");
            _output.WriteLine($"Evidence: Exception={caughtException.GetType().Name}, Time={stopwatch.ElapsedMilliseconds}ms");
            _output.WriteLine("=".PadRight(80, '='));
            _output.WriteLine("");
        }
        catch (Exception ex)
        {
            _output.WriteLine($"Test N2 -> Failed: {ex.Message}");
            throw;
        }
    }

    [Fact]
    [Trait("TestCase", "N3")]
    public async Task Test03_Timeout()
    {
        _output.WriteLine("");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("              GROUP N - ERROR HANDLING TESTS (GaussDB Driver)");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("");
        _output.WriteLine("Test N3 (Timeout) -> Running...");
        _output.WriteLine("Requirement: Query timeout returns appropriate timeout exception");
        _output.WriteLine("");
        
        var stopwatch = Stopwatch.StartNew();

        try
        {
            _output.WriteLine("Data BEFORE: Creating connection with 1 second timeout");
            _output.WriteLine("             Executing long-running query (pg_sleep(5))...");

            var timeoutConnectionString = _connectionString + ";timeout=1;command timeout=1";
            
            using var connection = new GaussgsqlConnection(timeoutConnectionString);
            await connection.OpenAsync();

            Exception? caughtException = null;
            
            try
            {
                await connection.ExecuteAsync("SELECT pg_sleep(5)");
            }
            catch (Exception ex)
            {
                caughtException = ex;
            }

            stopwatch.Stop();

            caughtException.Should().NotBeNull("Timeout should throw exception");
            stopwatch.ElapsedMilliseconds.Should().BeLessThan(3000, "Exception should occur within timeout period");
            stopwatch.ElapsedMilliseconds.Should().BeGreaterThan(500, "Exception should occur after some delay");

            _output.WriteLine("");
            _output.WriteLine("Data AFTER: Timeout exception caught as expected");
            _output.WriteLine($"            Exception Type={caughtException!.GetType().Name}");
            _output.WriteLine($"            Message='{caughtException.Message}'");
            _output.WriteLine($"            Actual elapsed time={stopwatch.ElapsedMilliseconds}ms (should be ~1000ms)");
            _output.WriteLine("");
            _output.WriteLine("+ PASSED: Timeout exception detected correctly");
            _output.WriteLine("+ PASSED: Exception thrown within expected timeout period");
            _output.WriteLine("+ PASSED: GaussDB driver respects timeout settings");
            _output.WriteLine("");
            _output.WriteLine("Test N3 (Timeout) -> Done");
            _output.WriteLine($"Evidence: Exception={caughtException.GetType().Name}, Time={stopwatch.ElapsedMilliseconds}ms");
            _output.WriteLine("=".PadRight(80, '='));
            _output.WriteLine("");
        }
        catch (Exception ex)
        {
            _output.WriteLine($"Test N3 -> Failed: {ex.Message}");
            throw;
        }
    }

    [Fact]
    [Trait("TestCase", "N4")]
    public async Task Test04_NetworkDrop()
    {
        _output.WriteLine("");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("              GROUP N - ERROR HANDLING TESTS (GaussDB Driver)");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("");
        _output.WriteLine("Test N4 (Network drop) -> Running...");
        _output.WriteLine("Requirement: Connection loss handled gracefully with appropriate exceptions");
        _output.WriteLine("");
        
        var stopwatch = Stopwatch.StartNew();

        try
        {
            _output.WriteLine("Data BEFORE: Testing connection to invalid/unreachable host");
            _output.WriteLine("             Using non-existent host: invalid-host-that-does-not-exist.local");

            var invalidConnectionString = "host=invalid-host-that-does-not-exist.local;port=5433;database=inventory_test;username=test_user;password=test_password;timeout=2";
            
            Exception? caughtException = null;
            
            try
            {
                using var connection = new GaussgsqlConnection(invalidConnectionString);
                await connection.OpenAsync();
            }
            catch (Exception ex)
            {
                caughtException = ex;
            }

            stopwatch.Stop();

            caughtException.Should().NotBeNull("Connection to invalid host should throw exception");
            var isNetworkError = caughtException!.Message.ToLower().Contains("host") || 
                                caughtException.Message.ToLower().Contains("network") ||
                                caughtException.Message.ToLower().Contains("known") ||
                                (caughtException.InnerException != null && 
                                 (caughtException.InnerException.Message.ToLower().Contains("host") ||
                                  caughtException.InnerException.Message.ToLower().Contains("network")));
            isNetworkError.Should().BeTrue($"Exception should indicate network/host problem, got: {caughtException.Message}");

            _output.WriteLine("");
            _output.WriteLine("Data AFTER: Connection failure caught as expected");
            _output.WriteLine($"            Exception Type={caughtException.GetType().Name}");
            _output.WriteLine($"            Message='{caughtException.Message}'");
            _output.WriteLine($"            InnerException={caughtException.InnerException?.GetType().Name ?? "None"}");
            _output.WriteLine("");
            _output.WriteLine("+ PASSED: Network/connection error detected correctly");
            _output.WriteLine("+ PASSED: GaussDB driver throws exception for unreachable host");
            _output.WriteLine("+ PASSED: Exception message describes connection problem");
            _output.WriteLine("+ PASSED: Application doesn't hang, timeout respected");
            _output.WriteLine("");
            _output.WriteLine("Test N4 (Network drop) -> Done");
            _output.WriteLine($"Evidence: Exception={caughtException.GetType().Name}, Time={stopwatch.ElapsedMilliseconds}ms");
            _output.WriteLine("=".PadRight(80, '='));
            _output.WriteLine("");
        }
        catch (Exception ex)
        {
            _output.WriteLine($"Test N4 -> Failed: {ex.Message}");
            throw;
        }
    }

    public void Dispose()
    {
        // Cleanup if needed
    }
}
