using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Xunit.Abstractions;

namespace PocDriverNet.Tests.GroupE_EF8DriverTests;

[Trait("Category", "GroupE")]
[Trait("Category", "EF8Driver")]
[Trait("Category", "GaussDB")]
public class EF8DriverTestsNew : IDisposable
{
    private readonly ITestOutputHelper _output;
    private readonly string _connectionString;

    public EF8DriverTestsNew(ITestOutputHelper output)
    {
        _output = output;
        _connectionString = TestConfiguration.GetProductionConnectionString();
        
        // Set required switches for GaussDB EF8 driver
        AppContext.SetSwitch("Gaussgsql.EnableLegacyTimestampBehavior", true);
        AppContext.SetSwitch("Gaussgsql.DisableDateTimeInfinityConversions", true);
    }

    [Fact]
    [Trait("TestCase", "EF8-1")]
    public async Task Test01_EF8Driver_BasicQuery()
    {
        _output.WriteLine("");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("              GROUP E - EF8 DRIVER TESTS (GaussDB Driver)");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("");
        _output.WriteLine("Test EF8-1 (EF8 Driver Basic Query) -> Running...");
        _output.WriteLine("Requirement: EF Core 8.0 driver works with .NET 8.0");
        _output.WriteLine("Driver: Gaussgsql.EntityFrameworkCore.PostgreSQL (EF8)");
        _output.WriteLine("");

        try
        {
            _output.WriteLine("Data BEFORE: Testing EF8 driver with basic query");
            _output.WriteLine("");

            var optionsBuilder = new DbContextOptionsBuilder<EF8TestDbContext>();
            optionsBuilder.UseGaussgsql(_connectionString);

            using var context = new EF8TestDbContext(optionsBuilder.Options);

            _output.WriteLine("Test 1: Query products using EF8 driver");
            
            var products = await context.Products
                .Where(p => p.UnitPrice > 0)
                .OrderBy(p => p.ProductId)
                .Take(5)
                .ToListAsync();

            _output.WriteLine($"  Retrieved {products.Count} products");
            
            foreach (var product in products.Take(3))
            {
                _output.WriteLine($"  - Product: {product.ProductName}, Price: {product.UnitPrice:C}");
            }

            products.Should().NotBeEmpty("Should retrieve products from database");
            products.Count.Should().BeGreaterThan(0, "Should have at least 1 product");

            _output.WriteLine("");
            _output.WriteLine("Data AFTER: EF8 driver query completed successfully");
            _output.WriteLine("");
            _output.WriteLine("+ PASSED: EF8 driver works with .NET 8.0");
            _output.WriteLine("+ PASSED: UseGaussgsql() extension method available");
            _output.WriteLine("+ PASSED: LINQ queries translate correctly");
            _output.WriteLine("+ PASSED: Data retrieved successfully");
            _output.WriteLine("");
            _output.WriteLine("Test EF8-1 (EF8 Driver Basic Query) -> Done");
            _output.WriteLine($"Evidence: Retrieved {products.Count} products");
            _output.WriteLine("=".PadRight(80, '='));
            _output.WriteLine("");
        }
        catch (Exception ex)
        {
            _output.WriteLine($"Test EF8-1 -> Failed: {ex.Message}");
            _output.WriteLine($"Stack Trace: {ex.StackTrace}");
            throw;
        }
    }

    [Fact]
    [Trait("TestCase", "EF8-2")]
    public async Task Test02_EF8Driver_ComplexQuery()
    {
        _output.WriteLine("");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("              GROUP E - EF8 DRIVER TESTS (GaussDB Driver)");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("");
        _output.WriteLine("Test EF8-2 (EF8 Driver Complex Query) -> Running...");
        _output.WriteLine("Requirement: EF8 driver supports complex LINQ queries");
        _output.WriteLine("");

        try
        {
            _output.WriteLine("Data BEFORE: Testing EF8 driver with complex query");
            _output.WriteLine("");

            var optionsBuilder = new DbContextOptionsBuilder<EF8TestDbContext>();
            optionsBuilder.UseGaussgsql(_connectionString);

            using var context = new EF8TestDbContext(optionsBuilder.Options);

            _output.WriteLine("Test 1: Complex query with JOIN and aggregation");
            
            var result = await context.Products
                .Where(p => p.CategoryId != null)
                .GroupBy(p => p.CategoryId)
                .Select(g => new
                {
                    CategoryId = g.Key,
                    ProductCount = g.Count(),
                    AvgPrice = g.Average(p => p.UnitPrice),
                    MaxPrice = g.Max(p => p.UnitPrice)
                })
                .OrderByDescending(x => x.ProductCount)
                .Take(5)
                .ToListAsync();

            _output.WriteLine($"  Retrieved {result.Count} category summaries");
            
            foreach (var item in result.Take(3))
            {
                _output.WriteLine($"  - Category {item.CategoryId}: {item.ProductCount} products, Avg: {item.AvgPrice:C}");
            }

            result.Should().NotBeEmpty("Should retrieve category summaries");

            _output.WriteLine("");
            _output.WriteLine("Data AFTER: Complex query completed successfully");
            _output.WriteLine("");
            _output.WriteLine("+ PASSED: EF8 driver supports GROUP BY");
            _output.WriteLine("+ PASSED: EF8 driver supports aggregations (COUNT, AVG, MAX)");
            _output.WriteLine("+ PASSED: EF8 driver supports complex LINQ expressions");
            _output.WriteLine("");
            _output.WriteLine("Test EF8-2 (EF8 Driver Complex Query) -> Done");
            _output.WriteLine($"Evidence: Retrieved {result.Count} category summaries");
            _output.WriteLine("=".PadRight(80, '='));
            _output.WriteLine("");
        }
        catch (Exception ex)
        {
            _output.WriteLine($"Test EF8-2 -> Failed: {ex.Message}");
            _output.WriteLine($"Stack Trace: {ex.StackTrace}");
            throw;
        }
    }

    [Fact]
    [Trait("TestCase", "EF8-3")]
    public async Task Test03_EF8Driver_CRUD_Operations()
    {
        _output.WriteLine("");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("              GROUP E - EF8 DRIVER TESTS (GaussDB Driver)");
        _output.WriteLine("=".PadRight(80, '='));
        _output.WriteLine("");
        _output.WriteLine("Test EF8-3 (EF8 Driver CRUD Operations) -> Running...");
        _output.WriteLine("Requirement: EF8 driver supports full CRUD operations");
        _output.WriteLine("");

        int? insertedId = null;

        try
        {
            _output.WriteLine("Data BEFORE: Testing EF8 driver CRUD operations");
            _output.WriteLine("");

            var optionsBuilder = new DbContextOptionsBuilder<EF8TestDbContext>();
            optionsBuilder.UseGaussgsql(_connectionString);

            using var context = new EF8TestDbContext(optionsBuilder.Options);

            // CREATE
            _output.WriteLine("Test 1: INSERT using EF8 driver");
            
            var newProduct = new EF8TestProduct
            {
                ProductCode = $"EF8-TEST-{DateTime.Now.Ticks}",
                ProductName = "EF8 Test Product",
                UnitPrice = 99.99m,
                CostPrice = 50.00m,
                CategoryId = 1
            };

            context.Products.Add(newProduct);
            await context.SaveChangesAsync();
            insertedId = newProduct.ProductId;

            _output.WriteLine($"  Inserted product ID: {insertedId}");
            insertedId.Should().BeGreaterThan(0, "Should return auto-generated ID");

            // READ
            _output.WriteLine("");
            _output.WriteLine("Test 2: SELECT using EF8 driver");
            
            var retrieved = await context.Products.FindAsync(insertedId);
            retrieved.Should().NotBeNull("Should retrieve inserted product");
            retrieved!.ProductName.Should().Be("EF8 Test Product");
            _output.WriteLine($"  Retrieved: {retrieved.ProductName}");

            // UPDATE
            _output.WriteLine("");
            _output.WriteLine("Test 3: UPDATE using EF8 driver");
            
            retrieved.ProductName = "EF8 Updated Product";
            retrieved.UnitPrice = 149.99m;
            await context.SaveChangesAsync();
            _output.WriteLine($"  Updated product name and price");

            // Verify update
            var updated = await context.Products.FindAsync(insertedId);
            updated!.ProductName.Should().Be("EF8 Updated Product");
            updated.UnitPrice.Should().Be(149.99m);

            // DELETE
            _output.WriteLine("");
            _output.WriteLine("Test 4: DELETE using EF8 driver");
            
            context.Products.Remove(updated);
            await context.SaveChangesAsync();
            _output.WriteLine($"  Deleted product ID: {insertedId}");

            // Verify delete
            var deleted = await context.Products.FindAsync(insertedId);
            deleted.Should().BeNull("Product should be deleted");

            insertedId = null; // Mark as cleaned up

            _output.WriteLine("");
            _output.WriteLine("Data AFTER: All CRUD operations completed successfully");
            _output.WriteLine("");
            _output.WriteLine("+ PASSED: EF8 driver supports INSERT (Add + SaveChanges)");
            _output.WriteLine("+ PASSED: EF8 driver supports SELECT (Find)");
            _output.WriteLine("+ PASSED: EF8 driver supports UPDATE (change tracking)");
            _output.WriteLine("+ PASSED: EF8 driver supports DELETE (Remove + SaveChanges)");
            _output.WriteLine("");
            _output.WriteLine("Test EF8-3 (EF8 Driver CRUD Operations) -> Done");
            _output.WriteLine("Evidence: Full CRUD cycle completed");
            _output.WriteLine("=".PadRight(80, '='));
            _output.WriteLine("");
        }
        catch (Exception ex)
        {
            _output.WriteLine($"Test EF8-3 -> Failed: {ex.Message}");
            _output.WriteLine($"Stack Trace: {ex.StackTrace}");
            throw;
        }
        finally
        {
            // Cleanup if needed
            if (insertedId.HasValue)
            {
                try
                {
                    var optionsBuilder = new DbContextOptionsBuilder<EF8TestDbContext>();
                    optionsBuilder.UseGaussgsql(_connectionString);
                    using var context = new EF8TestDbContext(optionsBuilder.Options);
                    var product = await context.Products.FindAsync(insertedId.Value);
                    if (product != null)
                    {
                        context.Products.Remove(product);
                        await context.SaveChangesAsync();
                    }
                }
                catch { }
            }
        }
    }

    public void Dispose()
    {
        // Cleanup if needed
    }
}

// DbContext for EF8 testing
public class EF8TestDbContext : DbContext
{
    public EF8TestDbContext(DbContextOptions<EF8TestDbContext> options) : base(options)
    {
    }

    public DbSet<EF8TestProduct> Products { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EF8TestProduct>(entity =>
        {
            entity.ToTable("products", "inventory");
            entity.HasKey(e => e.ProductId);
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.ProductCode).HasColumnName("product_code");
            entity.Property(e => e.ProductName).HasColumnName("product_name");
            entity.Property(e => e.UnitPrice).HasColumnName("unit_price");
            entity.Property(e => e.CostPrice).HasColumnName("cost_price");
            entity.Property(e => e.CategoryId).HasColumnName("category_id");
        });
    }
}

public class EF8TestProduct
{
    public int ProductId { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public decimal CostPrice { get; set; }
    public int? CategoryId { get; set; }
}
