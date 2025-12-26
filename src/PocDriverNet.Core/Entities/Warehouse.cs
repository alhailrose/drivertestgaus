namespace PocDriverNet.Core.Entities;

/// <summary>
/// Warehouse entity - maps to inventory.warehouses
/// </summary>
public class Warehouse
{
    public int Id { get; set; }
    public string WarehouseCode { get; set; } = string.Empty;
    public string WarehouseName { get; set; } = string.Empty;
    public string? Location { get; set; }
    public string? Address { get; set; }
    public int? CapacitySqft { get; set; }
    public bool IsActive { get; set; } = true;
    public int? ManagerId { get; set; }
    public DateTime CreatedAt { get; set; }
    
    // Navigation properties
    public virtual Employee? Manager { get; set; }
    public virtual ICollection<StockItem> StockItems { get; set; } = new List<StockItem>();
}
