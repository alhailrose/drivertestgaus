
using Microsoft.EntityFrameworkCore;

namespace GaussEFConsoleApp
{
    public class AppDbContext : DbContext
    {
        //设置连接字符串
        private const string ConnectionString =
            @"host=10.168.206.209;port=30100;username=root;password=Root_246;database=gstest1;";

        //配置连接
        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseGaussgsql(ConnectionString);
        }

        public DbSet<Employee> Employees { get; set; }
    }

}