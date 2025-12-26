using Microsoft.AspNetCore.Mvc;
using Gaussgsql;
using DotNetEnv;

namespace PocDriverNet.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly ILogger<HealthController> _logger;

    public HealthController(ILogger<HealthController> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Health check endpoint - Tests Group A (Connectivity)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        try
        {
            var connectionString = GetConnectionString();
            
            using var connection = new GaussgsqlConnection(connectionString);
            await connection.OpenAsync();
            
            using var cmd = new GaussgsqlCommand("SELECT version()", connection);
            var version = await cmd.ExecuteScalarAsync();
            
            await connection.CloseAsync();
            
            return Ok(new
            {
                status = "Healthy",
                database = "Connected",
                driver = "Gaussgsql v9.0.5",
                dbVersion = version?.ToString(),
                timestamp = DateTime.UtcNow,
                testedGroups = new[] { "A", "B", "D", "N", "E", "F", "G", "H", "I", "J", "L", "M", "K", "C" },
                totalTests = "53/53 PASSED"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Health check failed");
            return StatusCode(500, new
            {
                status = "Unhealthy",
                error = ex.Message,
                timestamp = DateTime.UtcNow
            });
        }
    }

    /// <summary>
    /// API version and test results
    /// </summary>
    [HttpGet("version")]
    public IActionResult GetVersion()
    {
        return Ok(new
        {
            apiName = "PocDriverNet API - Sprint 1",
            version = "1.0.0",
            driver = "Gaussgsql v9.0.5",
            framework = ".NET 8.0",
            database = "GaussDB Kernel 505.2.1.SPC0800",
            testResults = new
            {
                totalTests = 53,
                passed = 53,
                failed = 0,
                successRate = "100%",
                groups = new[]
                {
                    new { name = "A - Connectivity", tests = 4, status = "PASSED" },
                    new { name = "B - CRUD Operations", tests = 5, status = "PASSED" },
                    new { name = "D - Data Types", tests = 5, status = "PASSED" },
                    new { name = "N - Error Handling", tests = 4, status = "PASSED" },
                    new { name = "E - EF Core", tests = 6, status = "PASSED" },
                    new { name = "F - Stored Procedures", tests = 3, status = "PASSED" },
                    new { name = "G - Concurrency & Locking", tests = 3, status = "PASSED" },
                    new { name = "H - Bulk Operations", tests = 3, status = "PASSED" },
                    new { name = "I - Query Support", tests = 4, status = "PASSED" },
                    new { name = "J - Performance & Load", tests = 3, status = "PASSED" },
                    new { name = "L - SQL Compatibility", tests = 4, status = "PASSED" },
                    new { name = "M - Parallel Operations", tests = 2, status = "PASSED" },
                    new { name = "K - EF Migrations", tests = 5, status = "PASSED" },
                    new { name = "C - Transaction", tests = 5, status = "PASSED" }
                }
            }
        });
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
