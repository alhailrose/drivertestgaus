using Microsoft.EntityFrameworkCore;
using PocDriverNet.Core.Entities;

namespace PocDriverNet.Infrastructure.Data;

/// <summary>
/// DbContext for GaussDB using Gaussgsql.EntityFrameworkCore.PostgreSQL
/// </summary>
public class GaussDbContext : DbContext
{
    public GaussDbContext(DbContextOptions<GaussDbContext> options) : base(options)
    {
        // Set required AppContext switches for Gaussgsql
        AppContext.SetSwitch("Gaussgsql.EnableLegacyTimestampBehavior", true);
        AppContext.SetSwitch("Gaussgsql.DisableDateTimeInfinityConversions", true);
    }

    // DbSets
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<StockItem> StockItems => Set<StockItem>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<SalesOrder> SalesOrders => Set<SalesOrder>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Employee> Employees => Set<Employee>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Product entity configuration (inventory.products)
        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("products", "inventory");
            
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("product_id");
            
            entity.Property(e => e.ProductCode)
                .HasColumnName("product_code")
                .HasMaxLength(50)
                .IsRequired();
            
            entity.Property(e => e.Name)
                .HasColumnName("product_name")
                .HasMaxLength(200)
                .IsRequired();
            
            entity.Property(e => e.Description)
                .HasColumnName("description");
            
            entity.Property(e => e.CategoryId)
                .HasColumnName("category_id");
            
            entity.Property(e => e.Price)
                .HasColumnName("unit_price")
                .HasColumnType("decimal(10,2)")
                .IsRequired();
            
            entity.Property(e => e.CostPrice)
                .HasColumnName("cost_price")
                .HasColumnType("decimal(10,2)")
                .IsRequired();
            
            entity.Property(e => e.WeightKg)
                .HasColumnName("weight_kg")
                .HasColumnType("decimal(8,3)");
            
            entity.Property(e => e.Dimensions)
                .HasColumnName("dimensions");
            
            entity.Property(e => e.ReorderLevel)
                .HasColumnName("reorder_level")
                .HasDefaultValue(10);
            
            entity.Property(e => e.TargetStock)
                .HasColumnName("target_stock")
                .HasDefaultValue(100);
            
            entity.Property(e => e.IsDiscontinued)
                .HasColumnName("is_discontinued")
                .HasDefaultValue(false);
            
            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
            
            entity.Property(e => e.UpdatedAt)
                .HasColumnName("updated_at")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
            
            // Indexes
            entity.HasIndex(e => e.ProductCode).IsUnique();
            entity.HasIndex(e => e.CategoryId);
            entity.HasIndex(e => e.Price);
            
            // Ignore properties not in database
            entity.Ignore(e => e.StockQuantity);
            entity.Ignore(e => e.IsActive);
            entity.Ignore(e => e.RowVersion);
        });

        // Category entity configuration (inventory.categories)
        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("categories", "inventory");
            
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("category_id");
            
            entity.Property(e => e.ParentCategoryId)
                .HasColumnName("parent_category_id");
            
            entity.Property(e => e.Name)
                .HasColumnName("category_name")
                .HasMaxLength(100)
                .IsRequired();
            
            entity.Property(e => e.Description)
                .HasColumnName("description");
            
            entity.Property(e => e.IsActive)
                .HasColumnName("is_active")
                .HasDefaultValue(true);
            
            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
            
            entity.Property(e => e.UpdatedAt)
                .HasColumnName("updated_at")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
            
            entity.HasIndex(e => e.Name).IsUnique();
        });

        // Employee entity configuration (hr.employees)
        modelBuilder.Entity<Employee>(entity =>
        {
            entity.ToTable("employees", "hr");
            
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("employee_id");
            
            entity.Property(e => e.EmployeeCode)
                .HasColumnName("employee_code")
                .HasMaxLength(50)
                .IsRequired();
            
            entity.Property(e => e.FirstName)
                .HasColumnName("first_name")
                .HasMaxLength(100)
                .IsRequired();
            
            entity.Property(e => e.LastName)
                .HasColumnName("last_name")
                .HasMaxLength(100)
                .IsRequired();
            
            entity.Property(e => e.Email)
                .HasColumnName("email")
                .HasMaxLength(100)
                .IsRequired();
            
            entity.Property(e => e.Phone)
                .HasColumnName("phone")
                .HasMaxLength(50);
            
            entity.Property(e => e.HireDate)
                .HasColumnName("hire_date")
                .IsRequired();
            
            entity.Property(e => e.Department)
                .HasColumnName("department")
                .HasMaxLength(50);
            
            entity.Property(e => e.Position)
                .HasColumnName("position")
                .HasMaxLength(50);
            
            entity.Property(e => e.ManagerId)
                .HasColumnName("manager_id");
            
            entity.Property(e => e.Salary)
                .HasColumnName("salary")
                .HasColumnType("decimal(10,2)");
            
            entity.Property(e => e.IsActive)
                .HasColumnName("is_active")
                .HasDefaultValue(true);
            
            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
            
            entity.Property(e => e.UpdatedAt)
                .HasColumnName("updated_at")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
            
            // Ignore properties not in database
            entity.Ignore(e => e.Address);
            entity.Ignore(e => e.DateOfBirth);
            entity.Ignore(e => e.Manager);
            entity.Ignore(e => e.Subordinates);
            entity.Ignore(e => e.ManagedWarehouses);
            
            entity.HasIndex(e => e.EmployeeCode).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
        });

        // Customer entity configuration (sales.customers)
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("customers", "sales");
            
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("customer_id");
            
            entity.Property(e => e.CustomerCode)
                .HasColumnName("customer_code")
                .HasMaxLength(50)
                .IsRequired();
            
            entity.Property(e => e.Name)
                .HasColumnName("customer_name")
                .HasMaxLength(200)
                .IsRequired();
            
            entity.Property(e => e.CustomerType)
                .HasColumnName("customer_type")
                .HasMaxLength(20);
            
            entity.Property(e => e.Email)
                .HasColumnName("email")
                .HasMaxLength(100);
            
            entity.Property(e => e.Phone)
                .HasColumnName("phone")
                .HasMaxLength(50);
            
            entity.Property(e => e.BillingAddress)
                .HasColumnName("billing_address");
            
            entity.Property(e => e.ShippingAddress)
                .HasColumnName("shipping_address");
            
            entity.Property(e => e.CreditLimit)
                .HasColumnName("credit_limit")
                .HasColumnType("decimal(12,2)")
                .HasDefaultValue(0);
            
            entity.Property(e => e.IsActive)
                .HasColumnName("is_active")
                .HasDefaultValue(true);
            
            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
            
            entity.Property(e => e.UpdatedAt)
                .HasColumnName("updated_at")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
            
            entity.HasIndex(e => e.CustomerCode).IsUnique();
        });

        // OrderItem entity configuration (sales.order_items)
        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.ToTable("order_items", "sales");
            
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("order_item_id");
            
            entity.Property(e => e.OrderId).HasColumnName("order_id").IsRequired();
            entity.Property(e => e.ProductId).HasColumnName("product_id").IsRequired();
            entity.Property(e => e.Quantity).HasColumnName("quantity").IsRequired();
            entity.Property(e => e.UnitPrice).HasColumnName("unit_price")
                .HasColumnType("decimal(10,2)").IsRequired();
            entity.Property(e => e.DiscountPercent).HasColumnName("discount_percent")
                .HasColumnType("decimal(5,2)").HasDefaultValue(0);
            entity.Property(e => e.LineTotal).HasColumnName("line_total")
                .HasColumnType("decimal(12,2)")
                .ValueGeneratedOnAddOrUpdate();
            entity.Property(e => e.AllocatedQuantity).HasColumnName("allocated_quantity")
                .HasDefaultValue(0);
            
            // Indexes for foreign keys
            entity.HasIndex(e => e.OrderId);
            entity.HasIndex(e => e.ProductId);
            
            // Create a composite unique index on (order_id, product_id) to demonstrate composite key concept
            entity.HasIndex(e => new { e.OrderId, e.ProductId })
                .IsUnique()
                .HasDatabaseName("idx_order_items_composite");
        });
    }
}
