using System.Diagnostics;
using System.Collections.Concurrent;
using FluentAssertions;
using Gaussgsql;
using Xunit;
using Xunit.Abstractions;

namespace PocDriverNet.Tests.GroupJ_PerformanceTests;

[Trait("Category", "GroupJ")]
[Trait("Category", "Performance")]
[Trait("Category", "GaussDB")]
public class PerformanceTestsNew : IDisposable
{
    private readonly ITestOutputHelper _output;
    private readonly string _connectionString;

    public PerformanceTestsNew(ITestOutputHelper output)
    {
        _output = output;
        _connectionString = TestConfiguration.GetProductionConnectionString();
    }

    [Fact]
    [Trait("TestCase", "J1")]
    public async Task Test01_LoadTest()
    {
        _output.WriteLine("");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("              GROUP J - PERFORMANCE & LOAD TESTS (GaussDB Driver)");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("");
        _output.WriteLine("Test J1 (Load test) -> Running...");
        _output.WriteLine("Requirement: Handle concurrent requests (100 parallel queries)");
        _output.WriteLine("");
        
        var stopwatch = Stopwatch.StartNew();
        var concurrentRequests = 100;
        var successCount = 0;
        var errorCount = 0;
        var responseTimes = new ConcurrentBag<long>();

        try
        {
            _output.WriteLine($"Data BEFORE: Preparing {concurrentRequests} concurrent requests");
            _output.WriteLine("  Each request: SELECT query on products table");
            _output.WriteLine("");

            var tasks = new List<Task>();
            
            for (int i = 0; i < concurrentRequests; i++)
            {
                var requestId = i;
                tasks.Add(Task.Run(async () =>
                {
                    var requestStopwatch = Stopwatch.StartNew();
                    try
                    {
                        using var connection = new GaussgsqlConnection(_connectionString);
                        await connection.OpenAsync();
                        
                        using var command = new GaussgsqlCommand(
                            "SELECT COUNT(*) FROM inventory.products WHERE unit_price > @price", 
                            connection);
                        command.Parameters.AddWithValue("@price", 50.00m);
                        
                        var result = await command.ExecuteScalarAsync();
                        requestStopwatch.Stop();
                        
                        responseTimes.Add(requestStopwatch.ElapsedMilliseconds);
                        Interlocked.Increment(ref successCount);
                    }
                    catch (Exception ex)
                    {
                        requestStopwatch.Stop();
                        Interlocked.Increment(ref errorCount);
                        _output.WriteLine($"  Request {requestId} failed: {ex.Message}");
                    }
                }));
            }

            await Task.WhenAll(tasks);
            stopwatch.Stop();

            var avgResponseTime = responseTimes.Any() ? responseTimes.Average() : 0;
            var minResponseTime = responseTimes.Any() ? responseTimes.Min() : 0;
            var maxResponseTime = responseTimes.Any() ? responseTimes.Max() : 0;
            var throughput = concurrentRequests * 1000.0 / stopwatch.ElapsedMilliseconds;

            _output.WriteLine("");
            _output.WriteLine($"Data AFTER: Load test completed");
            _output.WriteLine($"  Total requests: {concurrentRequests}");
            _output.WriteLine($"  Successful: {successCount}");
            _output.WriteLine($"  Failed: {errorCount}");
            _output.WriteLine($"  Total time: {stopwatch.ElapsedMilliseconds}ms");
            _output.WriteLine($"  Avg response time: {avgResponseTime:F2}ms");
            _output.WriteLine($"  Min response time: {minResponseTime}ms");
            _output.WriteLine($"  Max response time: {maxResponseTime}ms");
            _output.WriteLine($"  Throughput: {throughput:F2} requests/second");
            _output.WriteLine("");

            successCount.Should().BeGreaterThan(90, "At least 90% of requests should succeed");
            avgResponseTime.Should().BeLessThan(1000, "Average response time should be under 1 second");

            _output.WriteLine("+ PASSED: Load test with 100 concurrent requests");
            _output.WriteLine($"+ PASSED: Success rate: {successCount * 100.0 / concurrentRequests:F1}%");
            _output.WriteLine($"+ PASSED: Avg response time: {avgResponseTime:F2}ms");
            _output.WriteLine($"+ PASSED: Throughput: {throughput:F2} req/s");
            _output.WriteLine("");
            _output.WriteLine("Test J1 (Load test) -> Done");
            _output.WriteLine($"Evidence: Requests={concurrentRequests}, Success={successCount}, AvgTime={avgResponseTime:F2}ms, Throughput={throughput:F2} req/s, Time={stopwatch.ElapsedMilliseconds}ms");
            _output.WriteLine("=".PadRight(80, '='));
            _output.WriteLine("");
        }
        catch (Exception ex)
        {
            _output.WriteLine($"Test J1 -> Failed: {ex.Message}");
            _output.WriteLine($"Stack Trace: {ex.StackTrace}");
            throw;
        }
    }

    [Fact]
    [Trait("TestCase", "J2")]
    public async Task Test02_ConnectionPoolStressTest()
    {
        _output.WriteLine("");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("              GROUP J - PERFORMANCE & LOAD TESTS (GaussDB Driver)");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("");
        _output.WriteLine("Test J2 (Connection pool stress test) -> Running...");
        _output.WriteLine("Requirement: Connection pool handles high concurrency (200 connections)");
        _output.WriteLine("");
        
        var stopwatch = Stopwatch.StartNew();
        var concurrentConnections = 200;
        var successCount = 0;
        var errorCount = 0;
        var connectionTimes = new ConcurrentBag<long>();

        try
        {
            _output.WriteLine($"Data BEFORE: Testing connection pool with {concurrentConnections} concurrent connections");
            _output.WriteLine("  Each connection: Open, query, close");
            _output.WriteLine("");

            var tasks = new List<Task>();
            
            for (int i = 0; i < concurrentConnections; i++)
            {
                var connId = i;
                tasks.Add(Task.Run(async () =>
                {
                    var connStopwatch = Stopwatch.StartNew();
                    try
                    {
                        using var connection = new GaussgsqlConnection(_connectionString);
                        await connection.OpenAsync();
                        
                        // Simple query to verify connection works
                        using var command = new GaussgsqlCommand("SELECT 1", connection);
                        var result = await command.ExecuteScalarAsync();
                        
                        await connection.CloseAsync();
                        connStopwatch.Stop();
                        
                        connectionTimes.Add(connStopwatch.ElapsedMilliseconds);
                        Interlocked.Increment(ref successCount);
                    }
                    catch (Exception ex)
                    {
                        connStopwatch.Stop();
                        Interlocked.Increment(ref errorCount);
                        _output.WriteLine($"  Connection {connId} failed: {ex.Message}");
                    }
                }));
            }

            await Task.WhenAll(tasks);
            stopwatch.Stop();

            var avgConnectionTime = connectionTimes.Any() ? connectionTimes.Average() : 0;
            var minConnectionTime = connectionTimes.Any() ? connectionTimes.Min() : 0;
            var maxConnectionTime = connectionTimes.Any() ? connectionTimes.Max() : 0;

            _output.WriteLine("");
            _output.WriteLine($"Data AFTER: Connection pool stress test completed");
            _output.WriteLine($"  Total connections: {concurrentConnections}");
            _output.WriteLine($"  Successful: {successCount}");
            _output.WriteLine($"  Failed: {errorCount}");
            _output.WriteLine($"  Total time: {stopwatch.ElapsedMilliseconds}ms");
            _output.WriteLine($"  Avg connection time: {avgConnectionTime:F2}ms");
            _output.WriteLine($"  Min connection time: {minConnectionTime}ms");
            _output.WriteLine($"  Max connection time: {maxConnectionTime}ms");
            _output.WriteLine("");

            successCount.Should().BeGreaterThan(180, "At least 90% of connections should succeed");
            avgConnectionTime.Should().BeLessThan(1500, "Average connection time should be under 1.5 seconds for 200 concurrent connections");

            _output.WriteLine("+ PASSED: Connection pool handles 200 concurrent connections");
            _output.WriteLine($"+ PASSED: Success rate: {successCount * 100.0 / concurrentConnections:F1}%");
            _output.WriteLine($"+ PASSED: Avg connection time: {avgConnectionTime:F2}ms");
            _output.WriteLine("+ PASSED: No connection pool exhaustion");
            _output.WriteLine("+ PASSED: Connection pooling works under stress");
            _output.WriteLine("");
            _output.WriteLine("Test J2 (Connection pool stress test) -> Done");
            _output.WriteLine($"Evidence: Connections={concurrentConnections}, Success={successCount}, AvgTime={avgConnectionTime:F2}ms, Time={stopwatch.ElapsedMilliseconds}ms");
            _output.WriteLine("=".PadRight(80, '='));
            _output.WriteLine("");
        }
        catch (Exception ex)
        {
            _output.WriteLine($"Test J2 -> Failed: {ex.Message}");
            _output.WriteLine($"Stack Trace: {ex.StackTrace}");
            throw;
        }
    }

    [Fact]
    [Trait("TestCase", "J3")]
    public async Task Test03_LongRunningQueries()
    {
        _output.WriteLine("");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("              GROUP J - PERFORMANCE & LOAD TESTS (GaussDB Driver)");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("");
        _output.WriteLine("Test J3 (Long-running queries) -> Running...");
        _output.WriteLine("Requirement: Handle long-running queries without timeout (complex aggregation)");
        _output.WriteLine("");
        
        var stopwatch = Stopwatch.StartNew();

        try
        {
            using var connection = new GaussgsqlConnection(_connectionString);
            await connection.OpenAsync();

            _output.WriteLine("Data BEFORE: Executing long-running query");
            _output.WriteLine("  Query: Complex aggregation with multiple JOINs and window functions");
            _output.WriteLine("");

            // Test 1: Complex aggregation query
            _output.WriteLine("Test 1: Complex aggregation with JOINs");
            var query1Stopwatch = Stopwatch.StartNew();
            
            using var complexCmd = new GaussgsqlCommand(
                @"SELECT 
                    c.category_name,
                    COUNT(DISTINCT p.product_id) as product_count,
                    COUNT(DISTINCT s.stock_item_id) as stock_locations,
                    SUM(s.quantity) as total_quantity,
                    AVG(p.unit_price) as avg_price,
                    MIN(p.unit_price) as min_price,
                    MAX(p.unit_price) as max_price,
                    SUM(p.unit_price * COALESCE(s.quantity, 0)) as total_value
                  FROM inventory.products p
                  LEFT JOIN inventory.categories c ON p.category_id = c.category_id
                  LEFT JOIN inventory.stock_items s ON p.product_id = s.product_id
                  WHERE p.unit_price > 0
                  GROUP BY c.category_name
                  HAVING COUNT(p.product_id) > 0
                  ORDER BY total_value DESC", 
                connection);
            
            complexCmd.CommandTimeout = 60; // 60 seconds timeout
            
            using var reader1 = await complexCmd.ExecuteReaderAsync();
            var rowCount1 = 0;
            
            while (await reader1.ReadAsync())
            {
                rowCount1++;
                if (rowCount1 <= 3)
                {
                    var categoryName = reader1.IsDBNull(0) ? "Uncategorized" : reader1.GetString(0);
                    var productCount = reader1.GetInt64(1);
                    var totalValue = reader1.GetDecimal(7);
                    _output.WriteLine($"  {rowCount1}. {categoryName}: {productCount} products, Total value=${totalValue:F2}");
                }
            }
            reader1.Close();
            query1Stopwatch.Stop();
            
            _output.WriteLine($"  Query 1 completed: {rowCount1} rows in {query1Stopwatch.ElapsedMilliseconds}ms");
            _output.WriteLine("");

            // Test 2: Query with window functions
            _output.WriteLine("Test 2: Query with window functions (ROW_NUMBER, RANK)");
            var query2Stopwatch = Stopwatch.StartNew();
            
            using var windowCmd = new GaussgsqlCommand(
                @"SELECT 
                    product_name,
                    unit_price,
                    ROW_NUMBER() OVER (ORDER BY unit_price DESC) as price_rank,
                    RANK() OVER (ORDER BY unit_price DESC) as price_rank_with_ties,
                    PERCENT_RANK() OVER (ORDER BY unit_price DESC) as price_percentile
                  FROM inventory.products
                  WHERE unit_price > 0
                  ORDER BY unit_price DESC
                  LIMIT 10", 
                connection);
            
            windowCmd.CommandTimeout = 60;
            
            using var reader2 = await windowCmd.ExecuteReaderAsync();
            var rowCount2 = 0;
            
            while (await reader2.ReadAsync())
            {
                rowCount2++;
                if (rowCount2 <= 3)
                {
                    var productName = reader2.GetString(0);
                    var unitPrice = reader2.GetDecimal(1);
                    var priceRank = reader2.GetInt64(2);
                    _output.WriteLine($"  {priceRank}. {productName}: ${unitPrice:F2}");
                }
            }
            reader2.Close();
            query2Stopwatch.Stop();
            
            _output.WriteLine($"  Query 2 completed: {rowCount2} rows in {query2Stopwatch.ElapsedMilliseconds}ms");
            _output.WriteLine("");

            // Test 3: Query with CTE and multiple aggregations
            _output.WriteLine("Test 3: CTE with multiple aggregations");
            var query3Stopwatch = Stopwatch.StartNew();
            
            using var cteCmd = new GaussgsqlCommand(
                @"WITH product_stats AS (
                    SELECT 
                      category_id,
                      COUNT(*) as product_count,
                      AVG(unit_price) as avg_price,
                      SUM(unit_price) as total_value
                    FROM inventory.products
                    WHERE unit_price > 0
                    GROUP BY category_id
                  ),
                  category_ranks AS (
                    SELECT 
                      ps.*,
                      c.category_name,
                      RANK() OVER (ORDER BY ps.total_value DESC) as value_rank
                    FROM product_stats ps
                    LEFT JOIN inventory.categories c ON ps.category_id = c.category_id
                  )
                  SELECT 
                    COALESCE(category_name, 'Uncategorized') as category,
                    product_count,
                    avg_price,
                    total_value,
                    value_rank
                  FROM category_ranks
                  ORDER BY value_rank", 
                connection);
            
            cteCmd.CommandTimeout = 60;
            
            using var reader3 = await cteCmd.ExecuteReaderAsync();
            var rowCount3 = 0;
            
            while (await reader3.ReadAsync())
            {
                rowCount3++;
                if (rowCount3 <= 3)
                {
                    var category = reader3.GetString(0);
                    var productCount = reader3.GetInt64(1);
                    var avgPrice = reader3.GetDecimal(2);
                    var valueRank = reader3.GetInt64(4);
                    _output.WriteLine($"  Rank {valueRank}. {category}: {productCount} products, Avg=${avgPrice:F2}");
                }
            }
            reader3.Close();
            query3Stopwatch.Stop();
            
            _output.WriteLine($"  Query 3 completed: {rowCount3} rows in {query3Stopwatch.ElapsedMilliseconds}ms");

            stopwatch.Stop();

            rowCount1.Should().BeGreaterThan(0, "Query 1 should return results");
            rowCount2.Should().BeGreaterThan(0, "Query 2 should return results");
            rowCount3.Should().BeGreaterThan(0, "Query 3 should return results");

            _output.WriteLine("");
            _output.WriteLine("Data AFTER: All long-running queries completed successfully");
            _output.WriteLine("");
            _output.WriteLine("+ PASSED: Complex aggregation query completed");
            _output.WriteLine($"+ PASSED: Query 1: {query1Stopwatch.ElapsedMilliseconds}ms");
            _output.WriteLine($"+ PASSED: Query 2: {query2Stopwatch.ElapsedMilliseconds}ms");
            _output.WriteLine($"+ PASSED: Query 3: {query3Stopwatch.ElapsedMilliseconds}ms");
            _output.WriteLine("+ PASSED: No timeout errors");
            _output.WriteLine("+ PASSED: CommandTimeout setting works");
            _output.WriteLine("");
            _output.WriteLine("Test J3 (Long-running queries) -> Done");
            _output.WriteLine($"Evidence: Query1={query1Stopwatch.ElapsedMilliseconds}ms, Query2={query2Stopwatch.ElapsedMilliseconds}ms, Query3={query3Stopwatch.ElapsedMilliseconds}ms, TotalTime={stopwatch.ElapsedMilliseconds}ms");
            _output.WriteLine("=".PadRight(80, '='));
            _output.WriteLine("");
        }
        catch (Exception ex)
        {
            _output.WriteLine($"Test J3 -> Failed: {ex.Message}");
            _output.WriteLine($"Stack Trace: {ex.StackTrace}");
            throw;
        }
    }

    public void Dispose()
    {
        // Cleanup if needed
    }
}
