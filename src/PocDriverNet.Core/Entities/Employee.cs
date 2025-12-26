namespace PocDriverNet.Core.Entities;

/// <summary>
/// Employee entity - maps to hr.employees
/// </summary>
public class Employee
{
    public int Id { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public DateTime HireDate { get; set; }
    public string? Department { get; set; }
    public string? Position { get; set; }
    public int? ManagerId { get; set; }
    public decimal? Salary { get; set; }
    public bool IsActive { get; set; } = true;
    public string? Address { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    // Navigation properties
    public virtual Employee? Manager { get; set; }
    public virtual ICollection<Employee> Subordinates { get; set; } = new List<Employee>();
    public virtual ICollection<Warehouse> ManagedWarehouses { get; set; } = new List<Warehouse>();
}
