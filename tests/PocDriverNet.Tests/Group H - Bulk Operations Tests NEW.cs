using System.Diagnostics;
using System.Data;
using FluentAssertions;
using Gaussgsql;
using Xunit;
using Xunit.Abstractions;

namespace PocDriverNet.Tests.GroupH_BulkOperationsTests;

[Trait("Category", "GroupH")]
[Trait("Category", "BulkOperations")]
[Trait("Category", "GaussDB")]
public class BulkOperationsTestsNew : IDisposable
{
    private readonly ITestOutputHelper _output;
    private readonly string _connectionString;

    public BulkOperationsTestsNew(ITestOutputHelper output)
    {
        _output = output;
        _connectionString = TestConfiguration.GetProductionConnectionString();
    }

    [Fact]
    [Trait("TestCase", "H1")]
    public async Task Test01_BulkInsert()
    {
        _output.WriteLine("");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("              GROUP H - BULK OPERATIONS TESTS (GaussDB Driver)");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("");
        _output.WriteLine("Test H1 (Bulk insert) -> Running...");
        _output.WriteLine("Requirement: Insert multiple records efficiently using batch operations");
        _output.WriteLine("");
        
        var stopwatch = Stopwatch.StartNew();
        var insertedIds = new List<int>();
        var batchSize = 1000; // Insert 1000 records

        try
        {
            using var connection = new GaussgsqlConnection(_connectionString);
            await connection.OpenAsync();

            _output.WriteLine($"Data BEFORE: Preparing to insert {batchSize} records");
            _output.WriteLine("  Method: Multi-row INSERT with VALUES");
            _output.WriteLine("");

            // Build multi-row INSERT statement
            var values = new List<string>();
            var parameters = new List<GaussgsqlParameter>();
            
            for (int i = 0; i < batchSize; i++)
            {
                var paramPrefix = $"p{i}";
                values.Add($"(@{paramPrefix}_code, @{paramPrefix}_name, @{paramPrefix}_desc, @{paramPrefix}_price, @{paramPrefix}_cost)");
                
                parameters.Add(new GaussgsqlParameter($"@{paramPrefix}_code", $"BULK-INS-{Guid.NewGuid().ToString().Substring(0, 8)}"));
                parameters.Add(new GaussgsqlParameter($"@{paramPrefix}_name", $"Bulk Insert Product {i + 1}"));
                parameters.Add(new GaussgsqlParameter($"@{paramPrefix}_desc", $"Bulk insert test record {i + 1}"));
                parameters.Add(new GaussgsqlParameter($"@{paramPrefix}_price", 100.00m + i));
                parameters.Add(new GaussgsqlParameter($"@{paramPrefix}_cost", 50.00m + (i * 0.5m)));
            }

            var sql = $@"INSERT INTO inventory.products 
                        (product_code, product_name, description, unit_price, cost_price) 
                        VALUES {string.Join(", ", values)}";

            using var insertCmd = new GaussgsqlCommand(sql, connection);
            insertCmd.Parameters.AddRange(parameters.ToArray());
            
            var insertStopwatch = Stopwatch.StartNew();
            var rowsInserted = await insertCmd.ExecuteNonQueryAsync();
            insertStopwatch.Stop();

            rowsInserted.Should().Be(batchSize, $"Should insert {batchSize} records");

            _output.WriteLine($"Data AFTER: Bulk insert completed");
            _output.WriteLine($"  Records inserted: {rowsInserted}");
            _output.WriteLine($"  Insert time: {insertStopwatch.ElapsedMilliseconds}ms");
            _output.WriteLine($"  Throughput: {rowsInserted * 1000.0 / insertStopwatch.ElapsedMilliseconds:F2} records/second");
            _output.WriteLine("");

            // Verify insert by counting
            using var countCmd = new GaussgsqlCommand(
                "SELECT COUNT(*) FROM inventory.products WHERE product_code LIKE 'BULK-INS-%'", 
                connection);
            var count = Convert.ToInt32(await countCmd.ExecuteScalarAsync());
            
            count.Should().BeGreaterOrEqualTo(batchSize, "All records should be inserted");

            // Get sample IDs for cleanup
            using var getIdsCmd = new GaussgsqlCommand(
                "SELECT product_id FROM inventory.products WHERE product_code LIKE 'BULK-INS-%' LIMIT 10", 
                connection);
            using var reader = await getIdsCmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                insertedIds.Add(reader.GetInt32(0));
            }

            stopwatch.Stop();

            _output.WriteLine($"Verification: {count} records found in database");
            _output.WriteLine($"Sample IDs: {string.Join(", ", insertedIds.Take(5))}...");
            _output.WriteLine("");
            _output.WriteLine("+ PASSED: Bulk insert works with multi-row VALUES");
            _output.WriteLine($"+ PASSED: {batchSize} records inserted successfully");
            _output.WriteLine($"+ PASSED: Insert time: {insertStopwatch.ElapsedMilliseconds}ms");
            _output.WriteLine($"+ PASSED: Throughput: {rowsInserted * 1000.0 / insertStopwatch.ElapsedMilliseconds:F2} records/sec");
            _output.WriteLine("");
            _output.WriteLine("Test H1 (Bulk insert) -> Done");
            _output.WriteLine($"Evidence: Records={rowsInserted}, Time={insertStopwatch.ElapsedMilliseconds}ms, Throughput={rowsInserted * 1000.0 / insertStopwatch.ElapsedMilliseconds:F2} rec/s");
            _output.WriteLine("=".PadRight(80, '='));
            _output.WriteLine("");
        }
        catch (Exception ex)
        {
            _output.WriteLine($"Test H1 -> Failed: {ex.Message}");
            _output.WriteLine($"Stack Trace: {ex.StackTrace}");
            throw;
        }
        finally
        {
            // Cleanup
            try
            {
                using var connection = new GaussgsqlConnection(_connectionString);
                await connection.OpenAsync();
                using var deleteCmd = new GaussgsqlCommand(
                    "DELETE FROM inventory.products WHERE product_code LIKE 'BULK-INS-%'", 
                    connection);
                var deleted = await deleteCmd.ExecuteNonQueryAsync();
                _output.WriteLine($"Cleanup: Deleted {deleted} test records");
            }
            catch
            {
                // Ignore cleanup errors
            }
        }
    }

    [Fact]
    [Trait("TestCase", "H2")]
    public async Task Test02_BulkUpdate()
    {
        _output.WriteLine("");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("              GROUP H - BULK OPERATIONS TESTS (GaussDB Driver)");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("");
        _output.WriteLine("Test H2 (Bulk update) -> Running...");
        _output.WriteLine("Requirement: Update multiple records efficiently");
        _output.WriteLine("");
        
        var stopwatch = Stopwatch.StartNew();
        var batchSize = 1000;

        try
        {
            using var connection = new GaussgsqlConnection(_connectionString);
            await connection.OpenAsync();

            _output.WriteLine($"Data BEFORE: Creating {batchSize} test records for bulk update");

            // First, insert test records
            var insertValues = new List<string>();
            var insertParams = new List<GaussgsqlParameter>();
            
            for (int i = 0; i < batchSize; i++)
            {
                var paramPrefix = $"p{i}";
                insertValues.Add($"(@{paramPrefix}_code, @{paramPrefix}_name, @{paramPrefix}_price, @{paramPrefix}_cost)");
                
                insertParams.Add(new GaussgsqlParameter($"@{paramPrefix}_code", $"BULK-UPD-{i:D6}"));
                insertParams.Add(new GaussgsqlParameter($"@{paramPrefix}_name", $"Bulk Update Test {i}"));
                insertParams.Add(new GaussgsqlParameter($"@{paramPrefix}_price", 100.00m));
                insertParams.Add(new GaussgsqlParameter($"@{paramPrefix}_cost", 50.00m));
            }

            var insertSql = $@"INSERT INTO inventory.products 
                              (product_code, product_name, unit_price, cost_price) 
                              VALUES {string.Join(", ", insertValues)}";

            using var insertCmd = new GaussgsqlCommand(insertSql, connection);
            insertCmd.Parameters.AddRange(insertParams.ToArray());
            await insertCmd.ExecuteNonQueryAsync();

            _output.WriteLine($"  {batchSize} test records created");
            _output.WriteLine("");
            _output.WriteLine("Executing bulk update...");

            // Bulk update using WHERE clause
            var updateStopwatch = Stopwatch.StartNew();
            
            using var updateCmd = new GaussgsqlCommand(
                @"UPDATE inventory.products 
                  SET unit_price = unit_price * 1.10,
                      updated_at = CURRENT_TIMESTAMP
                  WHERE product_code LIKE 'BULK-UPD-%'", 
                connection);
            
            var rowsUpdated = await updateCmd.ExecuteNonQueryAsync();
            updateStopwatch.Stop();

            rowsUpdated.Should().Be(batchSize, $"Should update {batchSize} records");

            _output.WriteLine("");
            _output.WriteLine($"Data AFTER: Bulk update completed");
            _output.WriteLine($"  Records updated: {rowsUpdated}");
            _output.WriteLine($"  Update time: {updateStopwatch.ElapsedMilliseconds}ms");
            _output.WriteLine($"  Throughput: {rowsUpdated * 1000.0 / updateStopwatch.ElapsedMilliseconds:F2} records/second");
            _output.WriteLine("");

            // Verify update
            using var verifyCmd = new GaussgsqlCommand(
                "SELECT COUNT(*) FROM inventory.products WHERE product_code LIKE 'BULK-UPD-%' AND unit_price = 110.00", 
                connection);
            var verifyCount = Convert.ToInt32(await verifyCmd.ExecuteScalarAsync());
            
            verifyCount.Should().Be(batchSize, "All records should have updated price");

            stopwatch.Stop();

            _output.WriteLine($"Verification: {verifyCount} records have updated price (100 * 1.10 = 110)");
            _output.WriteLine("");
            _output.WriteLine("+ PASSED: Bulk update works with WHERE clause");
            _output.WriteLine($"+ PASSED: {batchSize} records updated successfully");
            _output.WriteLine($"+ PASSED: Update time: {updateStopwatch.ElapsedMilliseconds}ms");
            _output.WriteLine($"+ PASSED: Throughput: {rowsUpdated * 1000.0 / updateStopwatch.ElapsedMilliseconds:F2} records/sec");
            _output.WriteLine("");
            _output.WriteLine("Test H2 (Bulk update) -> Done");
            _output.WriteLine($"Evidence: Records={rowsUpdated}, Time={updateStopwatch.ElapsedMilliseconds}ms, Throughput={rowsUpdated * 1000.0 / updateStopwatch.ElapsedMilliseconds:F2} rec/s");
            _output.WriteLine("=".PadRight(80, '='));
            _output.WriteLine("");
        }
        catch (Exception ex)
        {
            _output.WriteLine($"Test H2 -> Failed: {ex.Message}");
            _output.WriteLine($"Stack Trace: {ex.StackTrace}");
            throw;
        }
        finally
        {
            // Cleanup
            try
            {
                using var connection = new GaussgsqlConnection(_connectionString);
                await connection.OpenAsync();
                using var deleteCmd = new GaussgsqlCommand(
                    "DELETE FROM inventory.products WHERE product_code LIKE 'BULK-UPD-%'", 
                    connection);
                var deleted = await deleteCmd.ExecuteNonQueryAsync();
                _output.WriteLine($"Cleanup: Deleted {deleted} test records");
            }
            catch
            {
                // Ignore cleanup errors
            }
        }
    }

    [Fact]
    [Trait("TestCase", "H3")]
    public async Task Test03_PerformanceTest_10k_100k()
    {
        _output.WriteLine("");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("              GROUP H - BULK OPERATIONS TESTS (GaussDB Driver)");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("");
        _output.WriteLine("Test H3 (10k / 100k performance test) -> Running...");
        _output.WriteLine("Requirement: Measure performance for large-scale operations (10k and 100k records)");
        _output.WriteLine("");
        
        var stopwatch = Stopwatch.StartNew();

        try
        {
            using var connection = new GaussgsqlConnection(_connectionString);
            await connection.OpenAsync();

            _output.WriteLine("=== PERFORMANCE TEST: 10,000 RECORDS ===");
            _output.WriteLine("");
            
            // Test 1: 10k records
            var result10k = await PerformBulkInsertTest(connection, 10000, "PERF-10K");
            
            _output.WriteLine($"10k INSERT Results:");
            _output.WriteLine($"  Records: {result10k.RecordsInserted}");
            _output.WriteLine($"  Time: {result10k.ElapsedMs}ms ({result10k.ElapsedMs / 1000.0:F2} seconds)");
            _output.WriteLine($"  Throughput: {result10k.Throughput:F2} records/second");
            _output.WriteLine($"  Avg per record: {result10k.AvgTimePerRecord:F4}ms");
            _output.WriteLine("");

            result10k.RecordsInserted.Should().Be(10000);
            result10k.Throughput.Should().BeGreaterThan(100, "Should insert at least 100 records/sec");

            // Cleanup 10k
            await CleanupTestRecords(connection, "PERF-10K");
            
            _output.WriteLine("=== PERFORMANCE TEST: 100,000 RECORDS ===");
            _output.WriteLine("");
            _output.WriteLine("Note: 100k test will take longer (estimated 30-60 seconds)");
            _output.WriteLine("Testing in batches of 5000 records...");
            _output.WriteLine("");

            // Test 2: 100k records (in batches to avoid parameter limit)
            var result100k = await PerformBulkInsertInBatches(connection, 100000, 5000, "PERF-100K");
            
            _output.WriteLine($"100k INSERT Results:");
            _output.WriteLine($"  Records: {result100k.RecordsInserted}");
            _output.WriteLine($"  Time: {result100k.ElapsedMs}ms ({result100k.ElapsedMs / 1000.0:F2} seconds)");
            _output.WriteLine($"  Throughput: {result100k.Throughput:F2} records/second");
            _output.WriteLine($"  Avg per record: {result100k.AvgTimePerRecord:F4}ms");
            _output.WriteLine($"  Batches: {result100k.BatchCount}");
            _output.WriteLine($"  Avg per batch: {result100k.AvgTimePerBatch:F2}ms");
            _output.WriteLine("");

            result100k.RecordsInserted.Should().Be(100000);
            result100k.Throughput.Should().BeGreaterThan(100, "Should insert at least 100 records/sec");

            // Cleanup 100k
            await CleanupTestRecords(connection, "PERF-100K");

            stopwatch.Stop();

            _output.WriteLine("=== PERFORMANCE COMPARISON ===");
            _output.WriteLine("");
            _output.WriteLine($"| Metric              | 10k Records      | 100k Records     |");
            _output.WriteLine($"|---------------------|------------------|------------------|");
            _output.WriteLine($"| Total Time          | {result10k.ElapsedMs,8}ms      | {result100k.ElapsedMs,8}ms      |");
            _output.WriteLine($"| Throughput          | {result10k.Throughput,8:F2} rec/s | {result100k.Throughput,8:F2} rec/s |");
            _output.WriteLine($"| Avg per Record      | {result10k.AvgTimePerRecord,8:F4}ms    | {result100k.AvgTimePerRecord,8:F4}ms    |");
            _output.WriteLine("");
            _output.WriteLine("+ PASSED: 10k records inserted successfully");
            _output.WriteLine("+ PASSED: 100k records inserted successfully");
            _output.WriteLine($"+ PASSED: 10k throughput: {result10k.Throughput:F2} records/sec");
            _output.WriteLine($"+ PASSED: 100k throughput: {result100k.Throughput:F2} records/sec");
            _output.WriteLine("+ PASSED: Performance acceptable for large-scale operations");
            _output.WriteLine("");
            _output.WriteLine("Test H3 (10k / 100k performance test) -> Done");
            _output.WriteLine($"Evidence: 10k={result10k.ElapsedMs}ms, 100k={result100k.ElapsedMs}ms, TotalTime={stopwatch.ElapsedMilliseconds}ms");
            _output.WriteLine("=".PadRight(80, '='));
            _output.WriteLine("");
        }
        catch (Exception ex)
        {
            _output.WriteLine($"Test H3 -> Failed: {ex.Message}");
            _output.WriteLine($"Stack Trace: {ex.StackTrace}");
            throw;
        }
    }

    private async Task<PerformanceResult> PerformBulkInsertTest(GaussgsqlConnection connection, int recordCount, string codePrefix)
    {
        var values = new List<string>();
        var parameters = new List<GaussgsqlParameter>();
        
        for (int i = 0; i < recordCount; i++)
        {
            var paramPrefix = $"p{i}";
            values.Add($"(@{paramPrefix}_code, @{paramPrefix}_name, @{paramPrefix}_price, @{paramPrefix}_cost)");
            
            parameters.Add(new GaussgsqlParameter($"@{paramPrefix}_code", $"{codePrefix}-{i:D6}"));
            parameters.Add(new GaussgsqlParameter($"@{paramPrefix}_name", $"Performance Test {i}"));
            parameters.Add(new GaussgsqlParameter($"@{paramPrefix}_price", 100.00m + (i % 1000)));
            parameters.Add(new GaussgsqlParameter($"@{paramPrefix}_cost", 50.00m + (i % 500)));
        }

        var sql = $@"INSERT INTO inventory.products 
                    (product_code, product_name, unit_price, cost_price) 
                    VALUES {string.Join(", ", values)}";

        using var cmd = new GaussgsqlCommand(sql, connection);
        cmd.Parameters.AddRange(parameters.ToArray());
        cmd.CommandTimeout = 300; // 5 minutes timeout
        
        var sw = Stopwatch.StartNew();
        var rowsInserted = await cmd.ExecuteNonQueryAsync();
        sw.Stop();

        return new PerformanceResult
        {
            RecordsInserted = rowsInserted,
            ElapsedMs = sw.ElapsedMilliseconds,
            Throughput = rowsInserted * 1000.0 / sw.ElapsedMilliseconds,
            AvgTimePerRecord = (double)sw.ElapsedMilliseconds / rowsInserted,
            BatchCount = 1,
            AvgTimePerBatch = sw.ElapsedMilliseconds
        };
    }

    private async Task<PerformanceResult> PerformBulkInsertInBatches(GaussgsqlConnection connection, int totalRecords, int batchSize, string codePrefix)
    {
        var totalSw = Stopwatch.StartNew();
        var totalInserted = 0;
        var batchCount = 0;

        for (int offset = 0; offset < totalRecords; offset += batchSize)
        {
            var currentBatchSize = Math.Min(batchSize, totalRecords - offset);
            batchCount++;

            var values = new List<string>();
            var parameters = new List<GaussgsqlParameter>();
            
            for (int i = 0; i < currentBatchSize; i++)
            {
                var recordIndex = offset + i;
                var paramPrefix = $"p{i}";
                values.Add($"(@{paramPrefix}_code, @{paramPrefix}_name, @{paramPrefix}_price, @{paramPrefix}_cost)");
                
                parameters.Add(new GaussgsqlParameter($"@{paramPrefix}_code", $"{codePrefix}-{recordIndex:D6}"));
                parameters.Add(new GaussgsqlParameter($"@{paramPrefix}_name", $"Performance Test {recordIndex}"));
                parameters.Add(new GaussgsqlParameter($"@{paramPrefix}_price", 100.00m + (recordIndex % 1000)));
                parameters.Add(new GaussgsqlParameter($"@{paramPrefix}_cost", 50.00m + (recordIndex % 500)));
            }

            var sql = $@"INSERT INTO inventory.products 
                        (product_code, product_name, unit_price, cost_price) 
                        VALUES {string.Join(", ", values)}";

            using var cmd = new GaussgsqlCommand(sql, connection);
            cmd.Parameters.AddRange(parameters.ToArray());
            cmd.CommandTimeout = 300;
            
            var rowsInserted = await cmd.ExecuteNonQueryAsync();
            totalInserted += rowsInserted;

            if (batchCount % 5 == 0)
            {
                _output.WriteLine($"  Progress: {totalInserted:N0} / {totalRecords:N0} records ({totalInserted * 100.0 / totalRecords:F1}%)");
            }
        }

        totalSw.Stop();

        return new PerformanceResult
        {
            RecordsInserted = totalInserted,
            ElapsedMs = totalSw.ElapsedMilliseconds,
            Throughput = totalInserted * 1000.0 / totalSw.ElapsedMilliseconds,
            AvgTimePerRecord = (double)totalSw.ElapsedMilliseconds / totalInserted,
            BatchCount = batchCount,
            AvgTimePerBatch = (double)totalSw.ElapsedMilliseconds / batchCount
        };
    }

    private async Task CleanupTestRecords(GaussgsqlConnection connection, string codePrefix)
    {
        using var deleteCmd = new GaussgsqlCommand(
            $"DELETE FROM inventory.products WHERE product_code LIKE '{codePrefix}-%'", 
            connection);
        deleteCmd.CommandTimeout = 300;
        var deleted = await deleteCmd.ExecuteNonQueryAsync();
        _output.WriteLine($"  Cleanup: Deleted {deleted:N0} test records");
        _output.WriteLine("");
    }

    private class PerformanceResult
    {
        public int RecordsInserted { get; set; }
        public long ElapsedMs { get; set; }
        public double Throughput { get; set; }
        public double AvgTimePerRecord { get; set; }
        public int BatchCount { get; set; }
        public double AvgTimePerBatch { get; set; }
    }

    public void Dispose()
    {
        // Cleanup if needed
    }
}
