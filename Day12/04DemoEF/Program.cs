using _04DemoEF.Models;

namespace _04DemoEF
{
    internal class Program
    {
        static void Main(string[] args)
        {
            KentContext db = new KentContext();
            db.Customers.ToList().ForEach(c => Console.WriteLine($"{c.CustomerId} - {c.CustomerName} - {c.Email}"));

            Console.ReadLine();
        }
    }
}
