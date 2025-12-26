namespace PocDriverNet.Core.Entities;

/// <summary>
/// Product entity for testing CRUD, bulk operations, and concurrency
/// Maps to inventory.products table in new schema
/// </summary>
public class Product
{
    // Primary key - maps to product_id
    public int Id { get; set; }
    
    // Required fields from new schema
    public string ProductCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty; // maps to product_name
    public string? Description { get; set; }
    public decimal Price { get; set; } // maps to unit_price
    public decimal CostPrice { get; set; } // maps to cost_price
    
    // Optional fields
    public int? CategoryId { get; set; }
    public decimal? WeightKg { get; set; }
    public string? Dimensions { get; set; }
    public int ReorderLevel { get; set; } = 10;
    public int TargetStock { get; set; } = 100;
    public bool IsDiscontinued { get; set; } = false;
    
    // Audit fields
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // Legacy fields (for backward compatibility with old tests)
    public int StockQuantity { get; set; } // Not in new schema, but kept for compatibility
    public bool IsActive { get; set; } = true; // Not in new schema, but kept for compatibility
    
    // For concurrency testing (maps to xmin in PostgreSQL)
    public uint RowVersion { get; set; }
    
    // Navigation properties
    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
