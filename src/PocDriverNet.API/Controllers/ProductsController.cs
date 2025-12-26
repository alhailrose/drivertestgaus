using Microsoft.AspNetCore.Mvc;
using Gaussgsql;
using Dapper;
using DotNetEnv;
using System.Data;

namespace PocDriverNet.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ILogger<ProductsController> _logger;
    private readonly string _connectionString;

    public ProductsController(ILogger<ProductsController> logger)
    {
        _logger = logger;
        _connectionString = GetConnectionString();
    }

    /// <summary>
    /// Get all products with pagination - Tests Group B (CRUD), Group I (Query Support)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetProducts(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? sortBy = "product_name",
        [FromQuery] string? order = "asc")
    {
        try
        {
            using var connection = new GaussgsqlConnection(_connectionString);
            await connection.OpenAsync();

            // Count total
            var countSql = "SELECT COUNT(*) FROM inventory.products";
            var totalCount = await connection.ExecuteScalarAsync<int>(countSql);

            // Get paginated data
            var offset = (page - 1) * pageSize;
            var sql = $@"
                SELECT product_id, product_code, product_name, description, 
                       unit_price, cost_price, category_id
                FROM inventory.products
                ORDER BY {sortBy} {order}
                LIMIT @pageSize OFFSET @offset";

            var products = await connection.QueryAsync(sql, new { pageSize, offset });

            return Ok(new
            {
                data = products,
                page,
                pageSize,
                totalCount,
                totalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                testedFeatures = new[] { "Group B: SELECT", "Group I: Pagination", "Group L: LIMIT/OFFSET" }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting products");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// Get product by ID - Tests Group B (CRUD), Group D (Data Types)
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetProduct(int id)
    {
        try
        {
            using var connection = new GaussgsqlConnection(_connectionString);
            await connection.OpenAsync();

            var sql = @"
                SELECT p.product_id, p.product_code, p.product_name, p.description,
                       p.unit_price, p.cost_price, p.category_id, p.weight_kg,
                       p.is_discontinued, p.created_at, p.updated_at,
                       c.category_name
                FROM inventory.products p
                LEFT JOIN inventory.categories c ON p.category_id = c.category_id
                WHERE p.product_id = @id";

            var product = await connection.QueryFirstOrDefaultAsync(sql, new { id });

            if (product == null)
                return NotFound(new { message = $"Product {id} not found" });

            return Ok(new
            {
                data = product,
                testedFeatures = new[] { 
                    "Group B: Parameterized SELECT", 
                    "Group D: All primitive types",
                    "Group D: Date/time types",
                    "Group D: NULL handling",
                    "Group I: JOIN queries"
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting product {Id}", id);
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// Create product - Tests Group B (INSERT), Group L (RETURNING clause)
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> CreateProduct([FromBody] CreateProductRequest request)
    {
        try
        {
            using var connection = new GaussgsqlConnection(_connectionString);
            await connection.OpenAsync();

            var sql = @"
                INSERT INTO inventory.products 
                (product_code, product_name, description, category_id, unit_price, cost_price)
                VALUES (@productCode, @productName, @description, @categoryId, @unitPrice, @costPrice)
                RETURNING product_id, product_code, product_name, unit_price, created_at";

            var product = await connection.QueryFirstAsync(sql, request);

            return CreatedAtAction(
                nameof(GetProduct),
                new { id = product.product_id },
                new
                {
                    data = product,
                    testedFeatures = new[] { 
                        "Group B: INSERT with identity", 
                        "Group L: RETURNING clause",
                        "Group D: Data types"
                    }
                });
        }
        catch (GaussgsqlException ex) when (ex.Message.Contains("duplicate key"))
        {
            // Group N: Duplicate key error
            return Conflict(new { 
                error = "Product code already exists",
                testedFeature = "Group N: Duplicate key error handling"
            });
        }
        catch (GaussgsqlException ex) when (ex.Message.Contains("foreign key"))
        {
            // Group N: FK violation
            return BadRequest(new { 
                error = "Invalid category_id",
                testedFeature = "Group N: Foreign key violation handling"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating product");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// Update product - Tests Group B (UPDATE), Group C (Transaction)
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProduct(int id, [FromBody] UpdateProductRequest request)
    {
        try
        {
            using var connection = new GaussgsqlConnection(_connectionString);
            await connection.OpenAsync();

            // Use transaction - Group C
            using var transaction = await connection.BeginTransactionAsync();

            try
            {
                var sql = @"
                    UPDATE inventory.products
                    SET product_name = @productName,
                        description = @description,
                        unit_price = @unitPrice,
                        cost_price = @costPrice,
                        updated_at = CURRENT_TIMESTAMP
                    WHERE product_id = @id
                    RETURNING product_id, product_code, product_name, unit_price, updated_at";

                var product = await connection.QueryFirstOrDefaultAsync(
                    sql, 
                    new { id, request.productName, request.description, request.unitPrice, request.costPrice },
                    transaction);

                if (product == null)
                {
                    await transaction.RollbackAsync();
                    return NotFound(new { message = $"Product {id} not found" });
                }

                await transaction.CommitAsync();

                return Ok(new
                {
                    data = product,
                    testedFeatures = new[] { 
                        "Group B: UPDATE",
                        "Group C: Transaction COMMIT",
                        "Group L: RETURNING clause"
                    }
                });
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating product {Id}", id);
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// Delete product - Tests Group B (DELETE)
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        try
        {
            using var connection = new GaussgsqlConnection(_connectionString);
            await connection.OpenAsync();

            var sql = "DELETE FROM inventory.products WHERE product_id = @id";
            var rowsAffected = await connection.ExecuteAsync(sql, new { id });

            if (rowsAffected == 0)
                return NotFound(new { message = $"Product {id} not found" });

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting product {Id}", id);
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// Search products - Tests Group I (Query Support), Group F (Functions)
    /// </summary>
    [HttpGet("search")]
    public async Task<IActionResult> SearchProducts(
        [FromQuery] string? q,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] int? categoryId)
    {
        try
        {
            using var connection = new GaussgsqlConnection(_connectionString);
            await connection.OpenAsync();

            var conditions = new List<string>();
            var parameters = new DynamicParameters();

            if (!string.IsNullOrEmpty(q))
            {
                conditions.Add("(product_name ILIKE @search OR product_code ILIKE @search)");
                parameters.Add("search", $"%{q}%");
            }

            if (minPrice.HasValue)
            {
                conditions.Add("unit_price >= @minPrice");
                parameters.Add("minPrice", minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                conditions.Add("unit_price <= @maxPrice");
                parameters.Add("maxPrice", maxPrice.Value);
            }

            if (categoryId.HasValue)
            {
                conditions.Add("category_id = @categoryId");
                parameters.Add("categoryId", categoryId.Value);
            }

            var whereClause = conditions.Any() ? "WHERE " + string.Join(" AND ", conditions) : "";

            var sql = $@"
                SELECT product_id, product_code, product_name, unit_price, category_id
                FROM inventory.products
                {whereClause}
                ORDER BY product_name
                LIMIT 50";

            var products = await connection.QueryAsync(sql, parameters);

            return Ok(new
            {
                data = products,
                count = products.Count(),
                testedFeatures = new[] { 
                    "Group I: Complex WHERE clauses",
                    "Group F: String functions (ILIKE)",
                    "Group B: Parameterized queries"
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching products");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// Get product statistics - Tests Group I (Aggregates), Group F (Functions)
    /// </summary>
    [HttpGet("statistics")]
    public async Task<IActionResult> GetStatistics()
    {
        try
        {
            using var connection = new GaussgsqlConnection(_connectionString);
            await connection.OpenAsync();

            var sql = @"
                SELECT 
                    COUNT(*) as total_products,
                    AVG(unit_price) as average_price,
                    MIN(unit_price) as min_price,
                    MAX(unit_price) as max_price,
                    SUM(unit_price) as total_value
                FROM inventory.products";

            var stats = await connection.QueryFirstAsync(sql);

            // Get by category
            var categorySql = @"
                SELECT 
                    c.category_name,
                    COUNT(p.product_id) as product_count,
                    AVG(p.unit_price) as avg_price
                FROM inventory.categories c
                LEFT JOIN inventory.products p ON c.category_id = p.category_id
                GROUP BY c.category_id, c.category_name
                HAVING COUNT(p.product_id) > 0
                ORDER BY product_count DESC";

            var byCategory = await connection.QueryAsync(categorySql);

            return Ok(new
            {
                overall = stats,
                byCategory,
                testedFeatures = new[] { 
                    "Group I: Aggregate functions (COUNT, AVG, MIN, MAX, SUM)",
                    "Group I: GROUP BY and HAVING",
                    "Group I: JOIN queries",
                    "Group F: Aggregate functions"
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting statistics");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// Bulk insert products - Tests Group H (Bulk Operations)
    /// </summary>
    [HttpPost("bulk")]
    public async Task<IActionResult> BulkInsert([FromBody] BulkProductRequest request)
    {
        try
        {
            using var connection = new GaussgsqlConnection(_connectionString);
            await connection.OpenAsync();

            var startTime = DateTime.UtcNow;

            // Build multi-row INSERT
            var values = new List<string>();
            var parameters = new DynamicParameters();

            for (int i = 0; i < request.products.Count; i++)
            {
                var product = request.products[i];
                values.Add($"(@code{i}, @name{i}, @price{i}, @cost{i}, @category{i})");
                parameters.Add($"code{i}", product.productCode);
                parameters.Add($"name{i}", product.productName);
                parameters.Add($"price{i}", product.unitPrice);
                parameters.Add($"cost{i}", product.costPrice);
                parameters.Add($"category{i}", product.categoryId);
            }

            var sql = $@"
                INSERT INTO inventory.products 
                (product_code, product_name, unit_price, cost_price, category_id)
                VALUES {string.Join(", ", values)}";

            var rowsAffected = await connection.ExecuteAsync(sql, parameters);

            var duration = (DateTime.UtcNow - startTime).TotalMilliseconds;

            return Ok(new
            {
                inserted = rowsAffected,
                failed = 0,
                duration = $"{duration}ms",
                throughput = $"{rowsAffected / (duration / 1000):F2} records/second",
                testedFeatures = new[] { 
                    "Group H: Bulk insert",
                    "Group H: Performance test"
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error bulk inserting products");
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

// DTOs
public record CreateProductRequest(
    string productCode,
    string productName,
    string? description,
    int? categoryId,
    decimal unitPrice,
    decimal costPrice
);

public record UpdateProductRequest(
    string productName,
    string? description,
    decimal unitPrice,
    decimal costPrice
);

public record BulkProductRequest(
    List<CreateProductRequest> products
);
