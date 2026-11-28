using System.Dynamic;
using System.Text.Json;

namespace _05_Dynamic
{
    internal class Program
    {
        static void Main1(string[] args)
        {
            // var variables -- static typing -- type is inferred by compiler
            var num = 123; // compiler guess type as "int" (based on init)
                           //num = "ABC"; // error: cannot change num type from int to string
            
            // dynamic variables with different types
            dynamic str = "DAC";
            Console.WriteLine("str = " + str);
            Console.WriteLine("str Lower = " + str.ToLower());
            Console.WriteLine("str type = " + str.GetType()); // String
            str = 12.345;
            Console.WriteLine("Modified str = " + str);
            Console.WriteLine("str type = " + str.GetType()); // Double
            dynamic flag = true; // bool (runtime type)
            dynamic number = 1; // int (runtime type)

            dynamic list = new List<string>(); // List<string> (dynamic type);
            list.Add("ABC");

            // dynamic variables with anonymous object
            dynamic p = new
            {
                Name = "James Bond",
                Age = 65,
                Address = "London"
            };
            Console.WriteLine("p Name: " + p.Name);
            // Console.WriteLine("p Addr: " + p.Addr);
            // RuntimeBinderException: '<>f__AnonymousType0<string,int,string>' does not contain a definition for 'Addr'
        }
        static void Main2(string[] args)
        {
            // dynamic dictionary -- ExpandoObject
            dynamic obj = new ExpandoObject();
            obj.Name = "Bill Joy";
            obj.Age = "76";
            obj.University = "UCB";
            Console.WriteLine("obj => " + obj);
            Console.WriteLine("obj Name => " + obj.Name);
            Console.WriteLine("obj Age => " + obj.Age);
        }
        static void Main(string[] args)
        {
            string url = @"https://nilesh-g.github.io/learn-web/data/novels.json";
            using (var client = new HttpClient())
            {
                string text = client.GetStringAsync(url).Result;
                dynamic books = JsonSerializer.Deserialize(text, typeof(ExpandoObject[]));
                foreach(dynamic b in books)
                    Console.WriteLine(b.srno + ", " + b.title + ", " + b.price);
            }
        }
    }
}
