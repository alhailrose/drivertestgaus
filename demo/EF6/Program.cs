
using Gaussgsql;
using Newtonsoft.Json;

namespace GaussEFConsoleApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            AppContext.SetSwitch("Gaussgsql.EnableLegacyTimestampBehavior", true);
            AppContext.SetSwitch("Gaussgsql.DisableDateTimeInfinityConversions", true);

            try
            {
                using (var db = new AppDbContext())              //#A
                {
                    var employees = db.Employees;
                    foreach (var employee in employees)
                    {
                        Console.WriteLine(JsonConvert.SerializeObject(employee));
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("读取错误：" + ex.Message);
                Thread.Sleep(1000 * 3);
            }
        }
    }
}
