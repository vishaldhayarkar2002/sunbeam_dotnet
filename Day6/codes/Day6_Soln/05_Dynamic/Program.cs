using System.Dynamic;

namespace _05_Dynamic
{
    internal class Program
    {
        static void Main1(string[] args)
        {
            // var variables -- static typing -- type is inferred by compiler
            var num1 = 100;
            //num1 = "ABC"; 

            dynamic num2 = "dac";
            //Console.WriteLine("caps : " + num2.ToUpper());
            //Console.WriteLine("caps : " + num2.GetType());

            dynamic num3 = false; // boolean 
            dynamic num4 = 10; // int 
            num4 = "dac"; // OK we can change the type not possible with var 
                          //Console.WriteLine("caps : " + num4.GetType());

            dynamic p = new { Name = "Amit", Roll = 31 };
            //dynamic variables with anonymous object 
            //Console.WriteLine($"Name = {p.Name} , Roll = {p.Roll}");

            dynamic p2 = new[]
            {
                new {  Name = "Amit", Roll = 31 },
                new {  Name = "Amit", Roll = 32},
            }; 
            foreach (dynamic d in p2)
            {
                Console.WriteLine(d);
            }
        }
        static void Main(string[] args)
        {
            //dynamic dictionary
            dynamic p2 = new ExpandoObject();
            p2.Name = "Amit";
            p2.Roll = 31;
            p2.Marks = 100;
            //Console.WriteLine($"Name = {p2.Name} , Roll = {p2.Roll} , Marks = {p2.Marks}");

            dynamic list = new List<int>();
            list.Add(10);
            list.Add(20);
            list.Add("30");
        }
    }
}
