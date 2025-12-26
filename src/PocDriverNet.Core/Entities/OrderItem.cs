using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PocDriverNet.Core.Entities;

[Table("order_items", Schema = "sales")]
public class OrderItem
{
    // Primary key
    [Key]
    [Column("order_item_id")]
    public int Id { get; set; }

    [Required]
    [Column("order_id")]
    public int OrderId { get; set; }

    [Required]
    [Column("product_id")]
    public int ProductId { get; set; }

    [Column("quantity")]
    public int Quantity { get; set; }

    [Column("unit_price")]
    public decimal UnitPrice { get; set; }

    [Column("discount_percent")]
    public decimal DiscountPercent { get; set; }

    [Column("line_total")]
    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public decimal LineTotal { get; set; }

    [Column("allocated_quantity")]
    public int AllocatedQuantity { get; set; }

    // Navigation properties
    [ForeignKey("OrderId")]
    public virtual SalesOrder? Order { get; set; }

    [ForeignKey("ProductId")]
    public virtual Product? Product { get; set; }
}
