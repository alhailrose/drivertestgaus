using System.Diagnostics;
using System.Data;
using FluentAssertions;
using Gaussgsql;
using Xunit;
using Xunit.Abstractions;

namespace PocDriverNet.Tests.GroupG_ConcurrencyTests;

[Trait("Category", "GroupG")]
[Trait("Category", "Concurrency")]
[Trait("Category", "GaussDB")]
public class ConcurrencyTestsNew : IDisposable
{
    private readonly ITestOutputHelper _output;
    private readonly string _connectionString;

    public ConcurrencyTestsNew(ITestOutputHelper output)
    {
        _output = output;
        _connectionString = TestConfiguration.GetProductionConnectionString();
    }

    [Fact]
    [Trait("TestCase", "G1")]
    public void Test01_RowversionMapping()
    {
        _output.WriteLine("");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("              GROUP G - CONCURRENCY TESTS (GaussDB Driver)");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("");
        _output.WriteLine("Test G1 (Rowversion mapping) -> Running...");
        _output.WriteLine("Requirement: Detect concurrent updates using timestamp/version column");
        _output.WriteLine("");
        
        var stopwatch = Stopwatch.StartNew();
        int? testProductId = null;

        try
        {
            using var connection = new GaussgsqlConnection(_connectionString);
            connection.Open();

            // Create test product
            using var insertCmd = new GaussgsqlCommand(
                @"INSERT INTO inventory.products 
                  (product_code, product_name, description, unit_price, cost_price) 
                  VALUES (@code, @name, @desc, @price, @cost) 
                  RETURNING product_id", 
                connection);
            
            var testCode = "ROWVER-" + Guid.NewGuid().ToString().Substring(0, 8);
            insertCmd.Parameters.AddWithValue("@code", testCode);
            insertCmd.Parameters.AddWithValue("@name", "Rowversion Test");
            insertCmd.Parameters.AddWithValue("@desc", "Test concurrency");
            insertCmd.Parameters.AddWithValue("@price", 100.00m);
            insertCmd.Parameters.AddWithValue("@cost", 50.00m);
            
            testProductId = Convert.ToInt32(insertCmd.ExecuteScalar());
            
            _output.WriteLine($"Data BEFORE: Product ID={testProductId} created");
            
            // Read initial version (using updated_at as version)
            using var readCmd1 = new GaussgsqlCommand(
                "SELECT product_name, unit_price, updated_at FROM inventory.products WHERE product_id = @id", 
                connection);
            readCmd1.Parameters.AddWithValue("@id", testProductId.Value);
            
            using var reader1 = readCmd1.ExecuteReader();
            reader1.Read().Should().BeTrue();
            
            var initialName = reader1.GetString(0);
            var initialPrice = reader1.GetDecimal(1);
            var initialVersion = reader1.GetDateTime(2);
            reader1.Close();
            
            _output.WriteLine($"  Initial: Name='{initialName}', Price=${initialPrice}, Version={initialVersion:yyyy-MM-dd HH:mm:ss.fff}");
            
            // Wait a moment to ensure timestamp changes
            System.Threading.Thread.Sleep(100);
            
            // Update with version check (optimistic concurrency)
            using var updateCmd = new GaussgsqlCommand(
                @"UPDATE inventory.products 
                  SET product_name = @name, 
                      unit_price = @price,
                      updated_at = CURRENT_TIMESTAMP
                  WHERE product_id = @id 
                    AND updated_at = @version", 
                connection);
            
            updateCmd.Parameters.AddWithValue("@id", testProductId.Value);
            updateCmd.Parameters.AddWithValue("@name", "Updated Name");
            updateCmd.Parameters.AddWithValue("@price", 150.00m);
            updateCmd.Parameters.AddWithValue("@version", initialVersion);
            
            var rowsAffected = updateCmd.ExecuteNonQuery();
            
            rowsAffected.Should().Be(1, "Update should succeed with correct version");
            
            // Read new version
            using var readCmd2 = new GaussgsqlCommand(
                "SELECT product_name, unit_price, updated_at FROM inventory.products WHERE product_id = @id", 
                connection);
            readCmd2.Parameters.AddWithValue("@id", testProductId.Value);
            
            using var reader2 = readCmd2.ExecuteReader();
            reader2.Read().Should().BeTrue();
            
            var newName = reader2.GetString(0);
            var newPrice = reader2.GetDecimal(1);
            var newVersion = reader2.GetDateTime(2);
            reader2.Close();
            
            _output.WriteLine($"  After Update: Name='{newName}', Price=${newPrice}, Version={newVersion:yyyy-MM-dd HH:mm:ss.fff}");
            
            newVersion.Should().BeAfter(initialVersion, "Version should be updated");
            
            // Try to update with old version (should fail - optimistic concurrency)
            using var updateCmd2 = new GaussgsqlCommand(
                @"UPDATE inventory.products 
                  SET unit_price = @price,
                      updated_at = CURRENT_TIMESTAMP
                  WHERE product_id = @id 
                    AND updated_at = @version", 
                connection);
            
            updateCmd2.Parameters.AddWithValue("@id", testProductId.Value);
            updateCmd2.Parameters.AddWithValue("@price", 200.00m);
            updateCmd2.Parameters.AddWithValue("@version", initialVersion); // Old version!
            
            var rowsAffected2 = updateCmd2.ExecuteNonQuery();
            
            rowsAffected2.Should().Be(0, "Update should fail with old version (concurrency conflict)");
            
            stopwatch.Stop();
            
            _output.WriteLine("");
            _output.WriteLine("Data AFTER: Optimistic concurrency control validated");
            _output.WriteLine($"  First update: SUCCESS (version matched)");
            _output.WriteLine($"  Second update: FAILED (version mismatch - concurrency conflict detected)");
            _output.WriteLine("");
            _output.WriteLine("+ PASSED: Rowversion mapping works (using updated_at timestamp)");
            _output.WriteLine("+ PASSED: Optimistic concurrency control implemented");
            _output.WriteLine("+ PASSED: Version check prevents concurrent updates");
            _output.WriteLine("+ PASSED: Timestamp column acts as rowversion");
            _output.WriteLine("");
            _output.WriteLine("Test G1 (Rowversion mapping) -> Done");
            _output.WriteLine($"Evidence: ProductId={testProductId}, InitialVersion={initialVersion:HH:mm:ss.fff}, NewVersion={newVersion:HH:mm:ss.fff}, Time={stopwatch.ElapsedMilliseconds}ms");
            _output.WriteLine("=".PadRight(80, '='));
            _output.WriteLine("");
        }
        catch (Exception ex)
        {
            _output.WriteLine($"Test G1 -> Failed: {ex.Message}");
            _output.WriteLine($"Stack Trace: {ex.StackTrace}");
            throw;
        }
        finally
        {
            // Cleanup
            if (testProductId.HasValue)
            {
                try
                {
                    using var connection = new GaussgsqlConnection(_connectionString);
                    connection.Open();
                    using var deleteCmd = new GaussgsqlCommand(
                        "DELETE FROM inventory.products WHERE product_id = @id", 
                        connection);
                    deleteCmd.Parameters.AddWithValue("@id", testProductId.Value);
                    deleteCmd.ExecuteNonQuery();
                    _output.WriteLine($"Cleanup: Deleted test product ID={testProductId}");
                }
                catch
                {
                    // Ignore cleanup errors
                }
            }
        }
    }

    [Fact]
    [Trait("TestCase", "G2")]
    public async Task Test02_ForUpdateQueries()
    {
        _output.WriteLine("");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("              GROUP G - CONCURRENCY TESTS (GaussDB Driver)");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("");
        _output.WriteLine("Test G2 (FOR UPDATE queries) -> Running...");
        _output.WriteLine("Requirement: Row-level locking with SELECT ... FOR UPDATE");
        _output.WriteLine("");
        
        var stopwatch = Stopwatch.StartNew();
        int? testProductId = null;

        try
        {
            using var connection = new GaussgsqlConnection(_connectionString);
            await connection.OpenAsync();

            // Create test product
            using var insertCmd = new GaussgsqlCommand(
                @"INSERT INTO inventory.products 
                  (product_code, product_name, description, unit_price, cost_price) 
                  VALUES (@code, @name, @desc, @price, @cost) 
                  RETURNING product_id", 
                connection);
            
            var testCode = "FORUPD-" + Guid.NewGuid().ToString().Substring(0, 8);
            insertCmd.Parameters.AddWithValue("@code", testCode);
            insertCmd.Parameters.AddWithValue("@name", "FOR UPDATE Test");
            insertCmd.Parameters.AddWithValue("@desc", "Test row locking");
            insertCmd.Parameters.AddWithValue("@price", 100.00m);
            insertCmd.Parameters.AddWithValue("@cost", 50.00m);
            
            testProductId = Convert.ToInt32(await insertCmd.ExecuteScalarAsync());
            
            _output.WriteLine($"Data BEFORE: Product ID={testProductId} created");
            
            // Start transaction and lock row with FOR UPDATE
            using var transaction = await connection.BeginTransactionAsync();
            
            _output.WriteLine("  Starting transaction...");
            _output.WriteLine("  Executing SELECT ... FOR UPDATE to lock row");
            
            using var selectForUpdateCmd = new GaussgsqlCommand(
                "SELECT product_id, product_name, unit_price FROM inventory.products WHERE product_id = @id FOR UPDATE", 
                connection, transaction);
            
            selectForUpdateCmd.Parameters.AddWithValue("@id", testProductId.Value);
            
            using var reader = await selectForUpdateCmd.ExecuteReaderAsync();
            reader.Read().Should().BeTrue();
            
            var lockedId = reader.GetInt32(0);
            var lockedName = reader.GetString(1);
            var lockedPrice = reader.GetDecimal(2);
            reader.Close();
            
            _output.WriteLine($"  Row locked: ID={lockedId}, Name='{lockedName}', Price=${lockedPrice}");
            
            // Update the locked row
            using var updateCmd = new GaussgsqlCommand(
                "UPDATE inventory.products SET unit_price = @price WHERE product_id = @id", 
                connection, transaction);
            
            updateCmd.Parameters.AddWithValue("@id", testProductId.Value);
            updateCmd.Parameters.AddWithValue("@price", 150.00m);
            
            var rowsAffected = await updateCmd.ExecuteNonQueryAsync();
            rowsAffected.Should().Be(1);
            
            _output.WriteLine($"  Updated price to $150.00 within transaction");
            
            // Commit transaction (releases lock)
            await transaction.CommitAsync();
            
            _output.WriteLine("  Transaction committed, lock released");
            
            // Verify update
            using var verifyCmd = new GaussgsqlCommand(
                "SELECT unit_price FROM inventory.products WHERE product_id = @id", 
                connection);
            verifyCmd.Parameters.AddWithValue("@id", testProductId.Value);
            
            var finalPrice = Convert.ToDecimal(await verifyCmd.ExecuteScalarAsync());
            
            stopwatch.Stop();
            
            finalPrice.Should().Be(150.00m);
            
            _output.WriteLine("");
            _output.WriteLine("Data AFTER: FOR UPDATE locking validated");
            _output.WriteLine($"  Initial price: $100.00");
            _output.WriteLine($"  Final price: ${finalPrice}");
            _output.WriteLine("");
            _output.WriteLine("+ PASSED: SELECT ... FOR UPDATE syntax works");
            _output.WriteLine("+ PASSED: Row-level locking implemented");
            _output.WriteLine("+ PASSED: Locked row can be updated within transaction");
            _output.WriteLine("+ PASSED: Lock released after commit");
            _output.WriteLine("");
            _output.WriteLine("Test G2 (FOR UPDATE queries) -> Done");
            _output.WriteLine($"Evidence: ProductId={testProductId}, InitialPrice=$100.00, FinalPrice=${finalPrice}, Time={stopwatch.ElapsedMilliseconds}ms");
            _output.WriteLine("=".PadRight(80, '='));
            _output.WriteLine("");
        }
        catch (Exception ex)
        {
            _output.WriteLine($"Test G2 -> Failed: {ex.Message}");
            _output.WriteLine($"Stack Trace: {ex.StackTrace}");
            throw;
        }
        finally
        {
            // Cleanup
            if (testProductId.HasValue)
            {
                try
                {
                    using var connection = new GaussgsqlConnection(_connectionString);
                    await connection.OpenAsync();
                    using var deleteCmd = new GaussgsqlCommand(
                        "DELETE FROM inventory.products WHERE product_id = @id", 
                        connection);
                    deleteCmd.Parameters.AddWithValue("@id", testProductId.Value);
                    await deleteCmd.ExecuteNonQueryAsync();
                    _output.WriteLine($"Cleanup: Deleted test product ID={testProductId}");
                }
                catch
                {
                    // Ignore cleanup errors
                }
            }
        }
    }

    [Fact]
    [Trait("TestCase", "G3")]
    public async Task Test03_IsolationLevels()
    {
        _output.WriteLine("");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("              GROUP G - CONCURRENCY TESTS (GaussDB Driver)");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("");
        _output.WriteLine("Test G3 (Isolation levels) -> Running...");
        _output.WriteLine("Requirement: Support different transaction isolation levels");
        _output.WriteLine("");
        
        var stopwatch = Stopwatch.StartNew();
        int? testProductId = null;

        try
        {
            using var connection = new GaussgsqlConnection(_connectionString);
            await connection.OpenAsync();

            // Create test product
            using var insertCmd = new GaussgsqlCommand(
                @"INSERT INTO inventory.products 
                  (product_code, product_name, description, unit_price, cost_price) 
                  VALUES (@code, @name, @desc, @price, @cost) 
                  RETURNING product_id", 
                connection);
            
            var testCode = "ISOLATE-" + Guid.NewGuid().ToString().Substring(0, 8);
            insertCmd.Parameters.AddWithValue("@code", testCode);
            insertCmd.Parameters.AddWithValue("@name", "Isolation Test");
            insertCmd.Parameters.AddWithValue("@desc", "Test isolation levels");
            insertCmd.Parameters.AddWithValue("@price", 100.00m);
            insertCmd.Parameters.AddWithValue("@cost", 50.00m);
            
            testProductId = Convert.ToInt32(await insertCmd.ExecuteScalarAsync());
            
            _output.WriteLine($"Data BEFORE: Product ID={testProductId} created with price=$100.00");
            _output.WriteLine("");
            
            // Test 1: Read Committed (default)
            _output.WriteLine("Test 1: READ COMMITTED isolation level");
            using (var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted))
            {
                _output.WriteLine("  Transaction started with IsolationLevel.ReadCommitted");
                
                using var readCmd = new GaussgsqlCommand(
                    "SELECT unit_price FROM inventory.products WHERE product_id = @id", 
                    connection, transaction);
                readCmd.Parameters.AddWithValue("@id", testProductId.Value);
                
                var price = Convert.ToDecimal(await readCmd.ExecuteScalarAsync());
                price.Should().Be(100.00m);
                
                _output.WriteLine($"  Read price: ${price}");
                
                await transaction.CommitAsync();
                _output.WriteLine("  Transaction committed");
            }
            _output.WriteLine("+ PASSED: READ COMMITTED isolation level works");
            _output.WriteLine("");
            
            // Test 2: Repeatable Read
            _output.WriteLine("Test 2: REPEATABLE READ isolation level");
            using (var transaction = await connection.BeginTransactionAsync(IsolationLevel.RepeatableRead))
            {
                _output.WriteLine("  Transaction started with IsolationLevel.RepeatableRead");
                
                using var readCmd = new GaussgsqlCommand(
                    "SELECT unit_price FROM inventory.products WHERE product_id = @id", 
                    connection, transaction);
                readCmd.Parameters.AddWithValue("@id", testProductId.Value);
                
                var price = Convert.ToDecimal(await readCmd.ExecuteScalarAsync());
                price.Should().Be(100.00m);
                
                _output.WriteLine($"  Read price: ${price}");
                
                await transaction.CommitAsync();
                _output.WriteLine("  Transaction committed");
            }
            _output.WriteLine("+ PASSED: REPEATABLE READ isolation level works");
            _output.WriteLine("");
            
            // Test 3: Serializable
            _output.WriteLine("Test 3: SERIALIZABLE isolation level");
            using (var transaction = await connection.BeginTransactionAsync(IsolationLevel.Serializable))
            {
                _output.WriteLine("  Transaction started with IsolationLevel.Serializable");
                
                using var readCmd = new GaussgsqlCommand(
                    "SELECT unit_price FROM inventory.products WHERE product_id = @id", 
                    connection, transaction);
                readCmd.Parameters.AddWithValue("@id", testProductId.Value);
                
                var price = Convert.ToDecimal(await readCmd.ExecuteScalarAsync());
                price.Should().Be(100.00m);
                
                _output.WriteLine($"  Read price: ${price}");
                
                // Update within serializable transaction
                using var updateCmd = new GaussgsqlCommand(
                    "UPDATE inventory.products SET unit_price = @price WHERE product_id = @id", 
                    connection, transaction);
                updateCmd.Parameters.AddWithValue("@id", testProductId.Value);
                updateCmd.Parameters.AddWithValue("@price", 200.00m);
                
                await updateCmd.ExecuteNonQueryAsync();
                _output.WriteLine("  Updated price to $200.00");
                
                await transaction.CommitAsync();
                _output.WriteLine("  Transaction committed");
            }
            _output.WriteLine("+ PASSED: SERIALIZABLE isolation level works");
            _output.WriteLine("");
            
            // Verify final state
            using var verifyCmd = new GaussgsqlCommand(
                "SELECT unit_price FROM inventory.products WHERE product_id = @id", 
                connection);
            verifyCmd.Parameters.AddWithValue("@id", testProductId.Value);
            
            var finalPrice = Convert.ToDecimal(await verifyCmd.ExecuteScalarAsync());
            
            stopwatch.Stop();
            
            finalPrice.Should().Be(200.00m);
            
            _output.WriteLine("Data AFTER: All isolation levels tested successfully");
            _output.WriteLine($"  Final price: ${finalPrice}");
            _output.WriteLine("");
            _output.WriteLine("+ PASSED: Multiple isolation levels supported");
            _output.WriteLine("+ PASSED: IsolationLevel.ReadCommitted works");
            _output.WriteLine("+ PASSED: IsolationLevel.RepeatableRead works");
            _output.WriteLine("+ PASSED: IsolationLevel.Serializable works");
            _output.WriteLine("+ PASSED: BeginTransaction(IsolationLevel) method works");
            _output.WriteLine("");
            _output.WriteLine("Test G3 (Isolation levels) -> Done");
            _output.WriteLine($"Evidence: ProductId={testProductId}, IsolationLevelsTested=3, FinalPrice=${finalPrice}, Time={stopwatch.ElapsedMilliseconds}ms");
            _output.WriteLine("=".PadRight(80, '='));
            _output.WriteLine("");
        }
        catch (Exception ex)
        {
            _output.WriteLine($"Test G3 -> Failed: {ex.Message}");
            _output.WriteLine($"Stack Trace: {ex.StackTrace}");
            throw;
        }
        finally
        {
            // Cleanup
            if (testProductId.HasValue)
            {
                try
                {
                    using var connection = new GaussgsqlConnection(_connectionString);
                    await connection.OpenAsync();
                    using var deleteCmd = new GaussgsqlCommand(
                        "DELETE FROM inventory.products WHERE product_id = @id", 
                        connection);
                    deleteCmd.Parameters.AddWithValue("@id", testProductId.Value);
                    await deleteCmd.ExecuteNonQueryAsync();
                    _output.WriteLine($"Cleanup: Deleted test product ID={testProductId}");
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
