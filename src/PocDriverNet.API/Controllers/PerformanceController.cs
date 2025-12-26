using Microsoft.AspNetCore.Mvc;
using Gaussgsql;
using Dapper;
using DotNetEnv;
using System.Diagnostics;
using System.Collections.Concurrent;

namespace PocDriverNet.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class PerformanceController : ControllerBase
{
    private readonly ILogger<PerformanceController> _logger;
    private readonly string _connectionString;

    public PerformanceController(ILogger<PerformanceController> logger)
    {
        _logger = logger;
        _connectionString = GetConnectionString();
    }

    /// <summary>
    /// Load test - Tests Group J (Performance & Load)
    /// </summary>
    [HttpGet("load-test")]
    public async Task<IActionResult> LoadTest([FromQuery] int requests = 50)
    {
        try
        {
            var stopwatch = Stopwatch.StartNew();
            var successCount = 0;
            var errorCount = 0;
            var responseTimes = new ConcurrentBag<long>();

            var tasks = new List<Task>();

            for (int i = 0; i < requests; i++)
            {
                tasks.Add(Task.Run(async () =>
                {
                    var taskStopwatch = Stopwatch.StartNew();
                    try
                    {
                        using var connection = new GaussgsqlConnection(_connectionString);
                        await connection.OpenAsync();

                        var sql = "SELECT COUNT(*) FROM inventory.products WHERE unit_price > @price";
                        var count = await connection.ExecuteScalarAsync<int>(sql, new { price = 0.0m });

                        taskStopwatch.Stop();
                        responseTimes.Add(taskStopwatch.ElapsedMilliseconds);
                        Interlocked.Increment(ref successCount);
                    }
                    catch
                    {
                        Interlocked.Increment(ref errorCount);
                    }
                }));
            }

            await Task.WhenAll(tasks);
            stopwatch.Stop();

            var avgResponseTime = responseTimes.Any() ? responseTimes.Average() : 0;
            var throughput = requests / (stopwatch.ElapsedMilliseconds / 1000.0);

            return Ok(new
            {
                totalRequests = requests,
                successful = successCount,
                failed = errorCount,
                totalTime = $"{stopwatch.ElapsedMilliseconds}ms",
                avgResponseTime = $"{avgResponseTime:F2}ms",
                minResponseTime = $"{responseTimes.Min()}ms",
                maxResponseTime = $"{responseTimes.Max()}ms",
                throughput = $"{throughput:F2} req/s",
                testedFeatures = new[] { 
                    "Group J: Load test",
                    "Group J: Concurrent requests",
                    "Group A: Connection pooling"
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in load test");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// Parallel Dapper queries - Tests Group M (Parallel Operations)
    /// </summary>
    [HttpGet("parallel-dapper")]
    public async Task<IActionResult> ParallelDapper([FromQuery] int parallelTasks = 10)
    {
        try
        {
            var stopwatch = Stopwatch.StartNew();
            var successCount = 0;
            var errorCount = 0;
            var queryTimes = new ConcurrentBag<long>();

            var tasks = new List<Task>();

            for (int i = 0; i < parallelTasks; i++)
            {
                tasks.Add(Task.Run(async () =>
                {
                    var taskStopwatch = Stopwatch.StartNew();
                    try
                    {
                        using var connection = new GaussgsqlConnection(_connectionString);
                        await connection.OpenAsync();

                        var sql = @"SELECT product_id, product_name, unit_price 
                                   FROM inventory.products 
                                   WHERE unit_price > @price 
                                   ORDER BY product_id 
                                   LIMIT 5";

                        var products = await connection.QueryAsync(sql, new { price = 0.0m });

                        taskStopwatch.Stop();
                        queryTimes.Add(taskStopwatch.ElapsedMilliseconds);
                        Interlocked.Increment(ref successCount);
                    }
                    catch
                    {
                        Interlocked.Increment(ref errorCount);
                    }
                }));
            }

            await Task.WhenAll(tasks);
            stopwatch.Stop();

            var avgQueryTime = queryTimes.Any() ? queryTimes.Average() : 0;

            return Ok(new
            {
                parallelTasks,
                successful = successCount,
                failed = errorCount,
                totalTime = $"{stopwatch.ElapsedMilliseconds}ms",
                avgQueryTime = $"{avgQueryTime:F2}ms",
                minQueryTime = $"{queryTimes.Min()}ms",
                maxQueryTime = $"{queryTimes.Max()}ms",
                successRate = $"{successCount * 100.0 / parallelTasks:F1}%",
                testedFeatures = new[] { 
                    "Group M: Parallel Dapper queries",
                    "Group M: Concurrent database operations"
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in parallel Dapper test");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// Test transaction isolation levels - Tests Group G (Concurrency & Locking)
    /// </summary>
    [HttpGet("isolation-levels")]
    public async Task<IActionResult> TestIsolationLevels()
    {
        try
        {
            var results = new List<object>();

            using var connection = new GaussgsqlConnection(_connectionString);
            await connection.OpenAsync();

            // Test READ COMMITTED
            using (var txn = await connection.BeginTransactionAsync(System.Data.IsolationLevel.ReadCommitted))
            {
                var sql = "SELECT COUNT(*) FROM inventory.products";
                var count = await connection.ExecuteScalarAsync<int>(sql, transaction: txn);
                await txn.CommitAsync();

                results.Add(new
                {
                    isolationLevel = "READ COMMITTED",
                    status = "SUCCESS",
                    recordCount = count
                });
            }

            // Test REPEATABLE READ
            using (var txn = await connection.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead))
            {
                var sql = "SELECT COUNT(*) FROM inventory.products";
                var count = await connection.ExecuteScalarAsync<int>(sql, transaction: txn);
                await txn.CommitAsync();

                results.Add(new
                {
                    isolationLevel = "REPEATABLE READ",
                    status = "SUCCESS",
                    recordCount = count
                });
            }

            // Test SERIALIZABLE
            using (var txn = await connection.BeginTransactionAsync(System.Data.IsolationLevel.Serializable))
            {
                var sql = "SELECT COUNT(*) FROM inventory.products";
                var count = await connection.ExecuteScalarAsync<int>(sql, transaction: txn);
                await txn.CommitAsync();

                results.Add(new
                {
                    isolationLevel = "SERIALIZABLE",
                    status = "SUCCESS",
                    recordCount = count
                });
            }

            return Ok(new
            {
                data = results,
                testedFeatures = new[] { 
                    "Group G: Isolation levels",
                    "Group G: Transaction support",
                    "Group C: Transaction COMMIT"
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error testing isolation levels");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// Test row-level locking - Tests Group G (Concurrency & Locking)
    /// </summary>
    [HttpPost("row-locking")]
    public async Task<IActionResult> TestRowLocking([FromQuery] int productId = 1)
    {
        try
        {
            using var connection = new GaussgsqlConnection(_connectionString);
            await connection.OpenAsync();

            using var transaction = await connection.BeginTransactionAsync();

            // Lock row with SELECT FOR UPDATE
            var lockSql = @"SELECT product_id, product_name, unit_price 
                           FROM inventory.products 
                           WHERE product_id = @productId 
                           FOR UPDATE";

            var product = await connection.QueryFirstOrDefaultAsync(lockSql, new { productId }, transaction);

            if (product == null)
            {
                await transaction.RollbackAsync();
                return NotFound(new { message = $"Product {productId} not found" });
            }

            // Simulate some work
            await Task.Delay(100);

            // Update the locked row
            var updateSql = @"UPDATE inventory.products 
                             SET unit_price = unit_price * 1.01 
                             WHERE product_id = @productId
                             RETURNING unit_price";

            var newPrice = await connection.ExecuteScalarAsync<decimal>(updateSql, new { productId }, transaction);

            await transaction.CommitAsync();

            return Ok(new
            {
                productId,
                oldPrice = product.unit_price,
                newPrice,
                message = "Row locked and updated successfully",
                testedFeatures = new[] { 
                    "Group G: FOR UPDATE queries",
                    "Group G: Row-level locking",
                    "Group G: Pessimistic concurrency"
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error testing row locking");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// Test optimistic concurrency - Tests Group G (Concurrency & Locking)
    /// </summary>
    [HttpPost("optimistic-concurrency")]
    public async Task<IActionResult> TestOptimisticConcurrency([FromQuery] int productId = 1)
    {
        try
        {
            using var connection = new GaussgsqlConnection(_connectionString);
            await connection.OpenAsync();

            // Read current version
            var selectSql = "SELECT product_id, product_name, unit_price, updated_at FROM inventory.products WHERE product_id = @productId";
            var product = await connection.QueryFirstOrDefaultAsync(selectSql, new { productId });

            if (product == null)
                return NotFound(new { message = $"Product {productId} not found" });

            var originalVersion = product.updated_at;

            // Update with version check
            var updateSql = @"UPDATE inventory.products 
                             SET unit_price = unit_price * 1.05, 
                                 updated_at = CURRENT_TIMESTAMP 
                             WHERE product_id = @productId 
                               AND updated_at = @originalVersion
                             RETURNING unit_price, updated_at";

            var result = await connection.QueryFirstOrDefaultAsync(updateSql, new { productId, originalVersion });

            if (result == null)
            {
                return Conflict(new
                {
                    message = "Concurrency conflict detected - record was modified by another user",
                    testedFeature = "Group G: Optimistic concurrency control"
                });
            }

            return Ok(new
            {
                productId,
                oldPrice = product.unit_price,
                newPrice = result.unit_price,
                oldVersion = originalVersion,
                newVersion = result.updated_at,
                message = "Update successful with version check",
                testedFeatures = new[] { 
                    "Group G: Rowversion mapping",
                    "Group G: Optimistic concurrency control"
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error testing optimistic concurrency");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    private static string GetConnectionString()
    {
        var host = Env.GetString("DB_HOST");
        var port = Env.GetString("DB_PORT", "5432");
        var database = Env.GetString("DB_NAME");
        var username = Env.GetString("DB_USERNAME");
        var password = Env.GetString("DB_PASSWORD");
        var sslMode = Env.GetString("DB_SSL_MODE", "Require");
        var trustServerCert = Env.GetString("DB_TRUST_SERVER_CERTIFICATE", "true");

        return $"host={host};port={port};database={database};username={username};password={password};sslmode={sslMode};Trust Server Certificate={trustServerCert}";
    }
}
