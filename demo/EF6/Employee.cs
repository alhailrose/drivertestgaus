using System.ComponentModel.DataAnnotations.Schema;

namespace GaussEFConsoleApp
{

    [Table("employees")]
    public class Employee
    {
        [Column("id")]
        public string Id { get; set; }
        [Column("employee_name")]
        public string EmployeeName { get; set; }
        [Column("employee_no")]
        public string EmployeeNo { get; set; }
        [Column("create_date")]
        public DateTime CreateDate { get; set; }
        [Column("description")]
        public string Description { get; set; }
    }
}
