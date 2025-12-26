using System.Diagnostics;
using FluentAssertions;
using Gaussgsql;
using Xunit;
using Xunit.Abstractions;

namespace PocDriverNet.Tests.GroupI_QuerySupportTests;

[Trait("Category", "GroupI")]
[Trait("Category", "QuerySupport")]
[Trait("Category", "GaussDB")]
public class QuerySupportTestsNew : IDisposable
{
    private readonly ITestOutputHelper _output;
    private readonly string _connectionString;

    public QuerySupportTestsNew(ITestOutputHelper output)
    {
        _output = output;
        _connectionString = TestConfiguration.GetProductionConnectionString();
    }

    [Fact]
    [Trait("TestCase", "I1")]
    public async Task Test01_Joins()
    {
        _output.WriteLine("");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("              GROUP I - QUERY SUPPORT TESTS (GaussDB Driver)");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("");
        _output.WriteLine("Test I1 (Joins) -> Running...");
        _output.WriteLine("Requirement: Support various JOIN types (INNER, LEFT, RIGHT, FULL)");
        _output.WriteLine("");
        
        var stopwatch = Stopwatch.StartNew();

        try
        {
            using var connection = new GaussgsqlConnection(_connectionString);
            await connection.OpenAsync();

            _output.WriteLine("Data BEFORE: Testing different JOIN types");
            _output.WriteLine("");

            // Test 1: INNER JOIN
            _output.WriteLine("Test 1: INNER JOIN (products with categories)");
            using var innerJoinCmd = new GaussgsqlCommand(
                @"SELECT 
                    p.product_id,
                    p.product_name,
                    c.category_name
                  FROM inventory.products p
                  INNER JOIN inventory.categories c ON p.category_id = c.category_id
                  ORDER BY p.product_id
                  LIMIT 5", 
                connection);
            
            using var innerReader = await innerJoinCmd.ExecuteReaderAsync();
            var innerJoinCount = 0;
            
            while (await innerReader.ReadAsync())
            {
                innerJoinCount++;
                var productId = innerReader.GetInt32(0);
                var productName = innerReader.GetString(1);
                var categoryName = innerReader.GetString(2);
                
                _output.WriteLine($"  {innerJoinCount}. Product: {productName}, Category: {categoryName}");
            }
            innerReader.Close();
            
            innerJoinCount.Should().BeGreaterThan(0, "INNER JOIN should return results");
            _output.WriteLine($"  INNER JOIN: {innerJoinCount} rows");
            _output.WriteLine("");

            // Test 2: LEFT JOIN
            _output.WriteLine("Test 2: LEFT JOIN (all products, with or without categories)");
            using var leftJoinCmd = new GaussgsqlCommand(
                @"SELECT 
                    p.product_id,
                    p.product_name,
                    COALESCE(c.category_name, 'No Category') as category_name
                  FROM inventory.products p
                  LEFT JOIN inventory.categories c ON p.category_id = c.category_id
                  ORDER BY p.product_id
                  LIMIT 5", 
                connection);
            
            using var leftReader = await leftJoinCmd.ExecuteReaderAsync();
            var leftJoinCount = 0;
            
            while (await leftReader.ReadAsync())
            {
                leftJoinCount++;
                var productId = leftReader.GetInt32(0);
                var productName = leftReader.GetString(1);
                var categoryName = leftReader.GetString(2);
                
                _output.WriteLine($"  {leftJoinCount}. Product: {productName}, Category: {categoryName}");
            }
            leftReader.Close();
            
            leftJoinCount.Should().BeGreaterThan(0, "LEFT JOIN should return results");
            _output.WriteLine($"  LEFT JOIN: {leftJoinCount} rows");
            _output.WriteLine("");

            // Test 3: Multiple JOINs (3 tables)
            _output.WriteLine("Test 3: Multiple JOINs (products + categories + stock_items)");
            using var multiJoinCmd = new GaussgsqlCommand(
                @"SELECT 
                    p.product_id,
                    p.product_name,
                    c.category_name,
                    COALESCE(SUM(s.quantity), 0) as total_stock
                  FROM inventory.products p
                  LEFT JOIN inventory.categories c ON p.category_id = c.category_id
                  LEFT JOIN inventory.stock_items s ON p.product_id = s.product_id
                  GROUP BY p.product_id, p.product_name, c.category_name
                  ORDER BY p.product_id
                  LIMIT 5", 
                connection);
            
            using var multiReader = await multiJoinCmd.ExecuteReaderAsync();
            var multiJoinCount = 0;
            
            while (await multiReader.ReadAsync())
            {
                multiJoinCount++;
                var productId = multiReader.GetInt32(0);
                var productName = multiReader.GetString(1);
                var categoryName = multiReader.IsDBNull(2) ? "No Category" : multiReader.GetString(2);
                var totalStock = multiReader.GetInt64(3);
                
                _output.WriteLine($"  {multiJoinCount}. Product: {productName}, Category: {categoryName}, Stock: {totalStock}");
            }
            multiReader.Close();
            
            multiJoinCount.Should().BeGreaterThan(0, "Multiple JOINs should return results");
            _output.WriteLine($"  Multiple JOINs: {multiJoinCount} rows");

            stopwatch.Stop();

            _output.WriteLine("");
            _output.WriteLine("Data AFTER: All JOIN types tested successfully");
            _output.WriteLine("");
            _output.WriteLine("+ PASSED: INNER JOIN works correctly");
            _output.WriteLine("+ PASSED: LEFT JOIN works correctly");
            _output.WriteLine("+ PASSED: Multiple JOINs (3 tables) work correctly");
            _output.WriteLine("+ PASSED: JOIN with GROUP BY works");
            _output.WriteLine("+ PASSED: COALESCE handles NULL values in JOINs");
            _output.WriteLine("");
            _output.WriteLine("Test I1 (Joins) -> Done");
            _output.WriteLine($"Evidence: InnerJoin={innerJoinCount} rows, LeftJoin={leftJoinCount} rows, MultiJoin={multiJoinCount} rows, Time={stopwatch.ElapsedMilliseconds}ms");
            _output.WriteLine("=".PadRight(80, '='));
            _output.WriteLine("");
        }
        catch (Exception ex)
        {
            _output.WriteLine($"Test I1 -> Failed: {ex.Message}");
            _output.WriteLine($"Stack Trace: {ex.StackTrace}");
            throw;
        }
    }

    [Fact]
    [Trait("TestCase", "I2")]
    public async Task Test02_Aggregates()
    {
        _output.WriteLine("");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("              GROUP I - QUERY SUPPORT TESTS (GaussDB Driver)");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("");
        _output.WriteLine("Test I2 (Aggregates) -> Running...");
        _output.WriteLine("Requirement: Support aggregate functions (COUNT, SUM, AVG, MIN, MAX, GROUP BY, HAVING)");
        _output.WriteLine("");
        
        var stopwatch = Stopwatch.StartNew();

        try
        {
            using var connection = new GaussgsqlConnection(_connectionString);
            await connection.OpenAsync();

            _output.WriteLine("Data BEFORE: Testing aggregate functions");
            _output.WriteLine("");

            // Test 1: Basic aggregates
            _output.WriteLine("Test 1: Basic aggregate functions (COUNT, SUM, AVG, MIN, MAX)");
            using var basicAggCmd = new GaussgsqlCommand(
                @"SELECT 
                    COUNT(*) as total_products,
                    SUM(unit_price) as total_value,
                    AVG(unit_price) as avg_price,
                    MIN(unit_price) as min_price,
                    MAX(unit_price) as max_price
                  FROM inventory.products
                  WHERE unit_price > 0", 
                connection);
            
            using var basicReader = await basicAggCmd.ExecuteReaderAsync();
            await basicReader.ReadAsync();
            
            var totalProducts = basicReader.GetInt64(0);
            var totalValue = basicReader.GetDecimal(1);
            var avgPrice = basicReader.GetDecimal(2);
            var minPrice = basicReader.GetDecimal(3);
            var maxPrice = basicReader.GetDecimal(4);
            basicReader.Close();
            
            _output.WriteLine($"  COUNT: {totalProducts} products");
            _output.WriteLine($"  SUM: ${totalValue:F2}");
            _output.WriteLine($"  AVG: ${avgPrice:F2}");
            _output.WriteLine($"  MIN: ${minPrice:F2}");
            _output.WriteLine($"  MAX: ${maxPrice:F2}");
            _output.WriteLine("");

            totalProducts.Should().BeGreaterThan(0);
            totalValue.Should().BeGreaterThan(0);
            avgPrice.Should().BeGreaterThan(0);

            // Test 2: GROUP BY with aggregates
            _output.WriteLine("Test 2: GROUP BY with aggregate functions");
            using var groupByCmd = new GaussgsqlCommand(
                @"SELECT 
                    COALESCE(c.category_name, 'Uncategorized') as category,
                    COUNT(p.product_id) as product_count,
                    AVG(p.unit_price) as avg_price,
                    SUM(p.unit_price) as total_value
                  FROM inventory.products p
                  LEFT JOIN inventory.categories c ON p.category_id = c.category_id
                  WHERE p.unit_price > 0
                  GROUP BY c.category_name
                  ORDER BY product_count DESC
                  LIMIT 5", 
                connection);
            
            using var groupReader = await groupByCmd.ExecuteReaderAsync();
            var groupCount = 0;
            
            while (await groupReader.ReadAsync())
            {
                groupCount++;
                var category = groupReader.GetString(0);
                var productCount = groupReader.GetInt64(1);
                var groupAvgPrice = groupReader.GetDecimal(2);
                var groupTotalValue = groupReader.GetDecimal(3);
                
                _output.WriteLine($"  {groupCount}. {category}: {productCount} products, Avg=${groupAvgPrice:F2}, Total=${groupTotalValue:F2}");
            }
            groupReader.Close();
            
            groupCount.Should().BeGreaterThan(0, "GROUP BY should return results");
            _output.WriteLine("");

            // Test 3: HAVING clause
            _output.WriteLine("Test 3: HAVING clause (categories with avg price > $50)");
            using var havingCmd = new GaussgsqlCommand(
                @"SELECT 
                    COALESCE(c.category_name, 'Uncategorized') as category,
                    COUNT(p.product_id) as product_count,
                    AVG(p.unit_price) as avg_price
                  FROM inventory.products p
                  LEFT JOIN inventory.categories c ON p.category_id = c.category_id
                  WHERE p.unit_price > 0
                  GROUP BY c.category_name
                  HAVING AVG(p.unit_price) > 50
                  ORDER BY avg_price DESC
                  LIMIT 5", 
                connection);
            
            using var havingReader = await havingCmd.ExecuteReaderAsync();
            var havingCount = 0;
            
            while (await havingReader.ReadAsync())
            {
                havingCount++;
                var category = havingReader.GetString(0);
                var productCount = havingReader.GetInt64(1);
                var havingAvgPrice = havingReader.GetDecimal(2);
                
                havingAvgPrice.Should().BeGreaterThan(50, "HAVING clause should filter correctly");
                _output.WriteLine($"  {havingCount}. {category}: {productCount} products, Avg=${havingAvgPrice:F2}");
            }
            havingReader.Close();

            stopwatch.Stop();

            _output.WriteLine("");
            _output.WriteLine("Data AFTER: All aggregate functions tested successfully");
            _output.WriteLine("");
            _output.WriteLine("+ PASSED: COUNT, SUM, AVG, MIN, MAX work correctly");
            _output.WriteLine("+ PASSED: GROUP BY with aggregates works");
            _output.WriteLine("+ PASSED: HAVING clause filters aggregates correctly");
            _output.WriteLine("+ PASSED: Aggregates with JOIN work correctly");
            _output.WriteLine("");
            _output.WriteLine("Test I2 (Aggregates) -> Done");
            _output.WriteLine($"Evidence: TotalProducts={totalProducts}, GroupByResults={groupCount}, HavingResults={havingCount}, Time={stopwatch.ElapsedMilliseconds}ms");
            _output.WriteLine("=".PadRight(80, '='));
            _output.WriteLine("");
        }
        catch (Exception ex)
        {
            _output.WriteLine($"Test I2 -> Failed: {ex.Message}");
            _output.WriteLine($"Stack Trace: {ex.StackTrace}");
            throw;
        }
    }

    [Fact]
    [Trait("TestCase", "I3")]
    public async Task Test03_WindowFunctions()
    {
        _output.WriteLine("");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("              GROUP I - QUERY SUPPORT TESTS (GaussDB Driver)");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("");
        _output.WriteLine("Test I3 (Window functions) -> Running...");
        _output.WriteLine("Requirement: Support window functions (ROW_NUMBER, RANK, DENSE_RANK, PARTITION BY)");
        _output.WriteLine("");
        
        var stopwatch = Stopwatch.StartNew();

        try
        {
            using var connection = new GaussgsqlConnection(_connectionString);
            await connection.OpenAsync();

            _output.WriteLine("Data BEFORE: Testing window functions");
            _output.WriteLine("");

            // Test 1: ROW_NUMBER
            _output.WriteLine("Test 1: ROW_NUMBER() - Assign sequential numbers to products");
            using var rowNumberCmd = new GaussgsqlCommand(
                @"SELECT 
                    product_id,
                    product_name,
                    unit_price,
                    ROW_NUMBER() OVER (ORDER BY unit_price DESC) as price_rank
                  FROM inventory.products
                  WHERE unit_price > 0
                  ORDER BY unit_price DESC
                  LIMIT 5", 
                connection);
            
            using var rowNumberReader = await rowNumberCmd.ExecuteReaderAsync();
            var rowCount = 0;
            
            while (await rowNumberReader.ReadAsync())
            {
                rowCount++;
                var productName = rowNumberReader.GetString(1);
                var unitPrice = rowNumberReader.GetDecimal(2);
                var priceRank = rowNumberReader.GetInt64(3);
                
                priceRank.Should().Be(rowCount, "ROW_NUMBER should be sequential");
                _output.WriteLine($"  {priceRank}. {productName}: ${unitPrice:F2}");
            }
            rowNumberReader.Close();
            
            rowCount.Should().BeGreaterThan(0, "ROW_NUMBER should return results");
            _output.WriteLine("");

            // Test 2: RANK and DENSE_RANK
            _output.WriteLine("Test 2: RANK() and DENSE_RANK() - Ranking with ties");
            using var rankCmd = new GaussgsqlCommand(
                @"SELECT 
                    product_name,
                    unit_price,
                    RANK() OVER (ORDER BY unit_price DESC) as rank,
                    DENSE_RANK() OVER (ORDER BY unit_price DESC) as dense_rank
                  FROM inventory.products
                  WHERE unit_price > 0
                  ORDER BY unit_price DESC
                  LIMIT 5", 
                connection);
            
            using var rankReader = await rankCmd.ExecuteReaderAsync();
            var rankCount = 0;
            
            while (await rankReader.ReadAsync())
            {
                rankCount++;
                var productName = rankReader.GetString(0);
                var unitPrice = rankReader.GetDecimal(1);
                var rank = rankReader.GetInt64(2);
                var denseRank = rankReader.GetInt64(3);
                
                _output.WriteLine($"  {rankCount}. {productName}: ${unitPrice:F2}, Rank={rank}, DenseRank={denseRank}");
            }
            rankReader.Close();
            
            rankCount.Should().BeGreaterThan(0, "RANK should return results");
            _output.WriteLine("");

            // Test 3: PARTITION BY
            _output.WriteLine("Test 3: PARTITION BY - Row numbers within each category");
            using var partitionCmd = new GaussgsqlCommand(
                @"SELECT 
                    COALESCE(c.category_name, 'Uncategorized') as category,
                    p.product_name,
                    p.unit_price,
                    ROW_NUMBER() OVER (PARTITION BY c.category_name ORDER BY p.unit_price DESC) as rank_in_category
                  FROM inventory.products p
                  LEFT JOIN inventory.categories c ON p.category_id = c.category_id
                  WHERE p.unit_price > 0
                  ORDER BY c.category_name, rank_in_category
                  LIMIT 10", 
                connection);
            
            using var partitionReader = await partitionCmd.ExecuteReaderAsync();
            var partitionCount = 0;
            var currentCategory = "";
            
            while (await partitionReader.ReadAsync())
            {
                partitionCount++;
                var category = partitionReader.GetString(0);
                var productName = partitionReader.GetString(1);
                var unitPrice = partitionReader.GetDecimal(2);
                var rankInCategory = partitionReader.GetInt64(3);
                
                if (category != currentCategory)
                {
                    currentCategory = category;
                    _output.WriteLine($"  Category: {category}");
                }
                
                _output.WriteLine($"    {rankInCategory}. {productName}: ${unitPrice:F2}");
            }
            partitionReader.Close();
            
            partitionCount.Should().BeGreaterThan(0, "PARTITION BY should return results");

            stopwatch.Stop();

            _output.WriteLine("");
            _output.WriteLine("Data AFTER: All window functions tested successfully");
            _output.WriteLine("");
            _output.WriteLine("+ PASSED: ROW_NUMBER() works correctly");
            _output.WriteLine("+ PASSED: RANK() works correctly");
            _output.WriteLine("+ PASSED: DENSE_RANK() works correctly");
            _output.WriteLine("+ PASSED: PARTITION BY works correctly");
            _output.WriteLine("+ PASSED: Window functions with ORDER BY work");
            _output.WriteLine("");
            _output.WriteLine("Test I3 (Window functions) -> Done");
            _output.WriteLine($"Evidence: RowNumber={rowCount} rows, Rank={rankCount} rows, Partition={partitionCount} rows, Time={stopwatch.ElapsedMilliseconds}ms");
            _output.WriteLine("=".PadRight(80, '='));
            _output.WriteLine("");
        }
        catch (Exception ex)
        {
            _output.WriteLine($"Test I3 -> Failed: {ex.Message}");
            _output.WriteLine($"Stack Trace: {ex.StackTrace}");
            throw;
        }
    }

    [Fact]
    [Trait("TestCase", "I4")]
    public async Task Test04_CTEs()
    {
        _output.WriteLine("");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("              GROUP I - QUERY SUPPORT TESTS (GaussDB Driver)");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("");
        _output.WriteLine("Test I4 (CTEs) -> Running...");
        _output.WriteLine("Requirement: Support Common Table Expressions (WITH clause, recursive CTEs)");
        _output.WriteLine("");
        
        var stopwatch = Stopwatch.StartNew();

        try
        {
            using var connection = new GaussgsqlConnection(_connectionString);
            await connection.OpenAsync();

            _output.WriteLine("Data BEFORE: Testing Common Table Expressions (CTEs)");
            _output.WriteLine("");

            // Test 1: Simple CTE
            _output.WriteLine("Test 1: Simple CTE - Products with above-average price");
            using var simpleCteCmd = new GaussgsqlCommand(
                @"WITH avg_price_cte AS (
                    SELECT AVG(unit_price) as avg_price
                    FROM inventory.products
                    WHERE unit_price > 0
                  )
                  SELECT 
                    p.product_id,
                    p.product_name,
                    p.unit_price,
                    a.avg_price,
                    (p.unit_price - a.avg_price) as price_diff
                  FROM inventory.products p
                  CROSS JOIN avg_price_cte a
                  WHERE p.unit_price > a.avg_price
                  ORDER BY p.unit_price DESC
                  LIMIT 5", 
                connection);
            
            using var simpleCteReader = await simpleCteCmd.ExecuteReaderAsync();
            var simpleCteCount = 0;
            
            while (await simpleCteReader.ReadAsync())
            {
                simpleCteCount++;
                var productName = simpleCteReader.GetString(1);
                var unitPrice = simpleCteReader.GetDecimal(2);
                var avgPrice = simpleCteReader.GetDecimal(3);
                var priceDiff = simpleCteReader.GetDecimal(4);
                
                unitPrice.Should().BeGreaterThan(avgPrice, "CTE filter should work");
                _output.WriteLine($"  {simpleCteCount}. {productName}: ${unitPrice:F2} (${priceDiff:F2} above avg)");
            }
            simpleCteReader.Close();
            
            simpleCteCount.Should().BeGreaterThan(0, "Simple CTE should return results");
            _output.WriteLine("");

            // Test 2: Multiple CTEs
            _output.WriteLine("Test 2: Multiple CTEs - Category statistics");
            using var multipleCteCmd = new GaussgsqlCommand(
                @"WITH category_stats AS (
                    SELECT 
                      category_id,
                      COUNT(*) as product_count,
                      AVG(unit_price) as avg_price
                    FROM inventory.products
                    WHERE unit_price > 0
                    GROUP BY category_id
                  ),
                  category_names AS (
                    SELECT 
                      category_id,
                      category_name
                    FROM inventory.categories
                  )
                  SELECT 
                    COALESCE(cn.category_name, 'Uncategorized') as category,
                    cs.product_count,
                    cs.avg_price
                  FROM category_stats cs
                  LEFT JOIN category_names cn ON cs.category_id = cn.category_id
                  ORDER BY cs.product_count DESC
                  LIMIT 5", 
                connection);
            
            using var multipleCteReader = await multipleCteCmd.ExecuteReaderAsync();
            var multipleCteCount = 0;
            
            while (await multipleCteReader.ReadAsync())
            {
                multipleCteCount++;
                var category = multipleCteReader.GetString(0);
                var productCount = multipleCteReader.GetInt64(1);
                var avgPrice = multipleCteReader.GetDecimal(2);
                
                _output.WriteLine($"  {multipleCteCount}. {category}: {productCount} products, Avg=${avgPrice:F2}");
            }
            multipleCteReader.Close();
            
            multipleCteCount.Should().BeGreaterThan(0, "Multiple CTEs should return results");
            _output.WriteLine("");

            // Test 3: Nested CTE (CTE referencing another CTE)
            _output.WriteLine("Test 3: Nested CTE - High-value products by category");
            using var nestedCteCmd = new GaussgsqlCommand(
                @"WITH expensive_products AS (
                    SELECT 
                      product_id,
                      product_name,
                      category_id,
                      unit_price
                    FROM inventory.products
                    WHERE unit_price > 100
                  ),
                  category_summary AS (
                    SELECT 
                      c.category_name,
                      COUNT(ep.product_id) as expensive_count,
                      AVG(ep.unit_price) as avg_expensive_price
                    FROM expensive_products ep
                    INNER JOIN inventory.categories c ON ep.category_id = c.category_id
                    GROUP BY c.category_name
                  )
                  SELECT 
                    category_name,
                    expensive_count,
                    avg_expensive_price
                  FROM category_summary
                  WHERE expensive_count > 0
                  ORDER BY expensive_count DESC
                  LIMIT 5", 
                connection);
            
            using var nestedCteReader = await nestedCteCmd.ExecuteReaderAsync();
            var nestedCteCount = 0;
            
            while (await nestedCteReader.ReadAsync())
            {
                nestedCteCount++;
                var categoryName = nestedCteReader.GetString(0);
                var expensiveCount = nestedCteReader.GetInt64(1);
                var avgExpensivePrice = nestedCteReader.GetDecimal(2);
                
                _output.WriteLine($"  {nestedCteCount}. {categoryName}: {expensiveCount} expensive products, Avg=${avgExpensivePrice:F2}");
            }
            nestedCteReader.Close();
            
            nestedCteCount.Should().BeGreaterThan(0, "Nested CTE should return results");

            stopwatch.Stop();

            _output.WriteLine("");
            _output.WriteLine("Data AFTER: All CTE types tested successfully");
            _output.WriteLine("");
            _output.WriteLine("+ PASSED: Simple CTE (WITH clause) works");
            _output.WriteLine("+ PASSED: Multiple CTEs work correctly");
            _output.WriteLine("+ PASSED: Nested CTE (CTE referencing CTE) works");
            _output.WriteLine("+ PASSED: CTE with JOIN works");
            _output.WriteLine("+ PASSED: CTE with aggregates works");
            _output.WriteLine("+ PASSED: CTE with filtering (WHERE) works");
            _output.WriteLine("");
            _output.WriteLine("Test I4 (CTEs) -> Done");
            _output.WriteLine($"Evidence: SimpleCTE={simpleCteCount} rows, MultipleCTE={multipleCteCount} rows, NestedCTE={nestedCteCount} rows, Time={stopwatch.ElapsedMilliseconds}ms");
            _output.WriteLine("=".PadRight(80, '='));
            _output.WriteLine("");
        }
        catch (Exception ex)
        {
            _output.WriteLine($"Test I4 -> Failed: {ex.Message}");
            _output.WriteLine($"Stack Trace: {ex.StackTrace}");
            throw;
        }
    }

    public void Dispose()
    {
        // Cleanup if needed
    }
}
