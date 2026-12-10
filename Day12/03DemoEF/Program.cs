using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Diagnostics;
using System.Linq.Expressions;

namespace _03DemoEF
{
    //public delegate bool MyDelegate(int number);
    internal class Program
    {
        static void Main(string[] args)
        {
            #region EF First Demo 
            //SBDBContext db = new SBDBContext();

            //db.emps.Add(new Emp { Name = "John Doe", Address = "123 Main St" });
            //db.SaveChanges();

            //foreach (var item in db.emps.ToList())
            //{
            //    Console.WriteLine(item.No + " - " + item.Name +  " - " + item.Address);
            //}
            #endregion

            #region EF Second Demo
            //SBDBContext db = new SBDBContext();
            //foreach (var item in db.Trainers.Include(t => t.Subjects).ToList())
            //{
            //    Console.WriteLine(item.TrainerID + " - " + item.TrainerName);
            //    foreach (var sub in item.Subjects)
            //    {
            //        Console.WriteLine(" -- " + sub.SubjectID + " - " + sub.SubjectName);
            //    }
            //}
            #endregion

            #region Understand LINQ Differed / Lazy Execution
            List<Emp> emps = new List<Emp>()
            {
                new Emp(){ Name = "Alice", Address = "123 Main St" },
                new Emp(){ Name = "Bob", Address = "456 Elm St" },
                new Emp(){ Name = "Charlie", Address = "789 Oak St" },
                new Emp(){ Name = "David", Address = "101 Pine St" },
                new Emp(){ Name = "Eve", Address = "202 Maple St" }
            };
            //foreach (Emp emp in emps)
            //{
            //    if (emp.Address.ToLower().Contains("e"))
            //    {
            //        Console.WriteLine(emp.Name);
            //    }
            //}

            //var filteredEmps = from emp in emps
            //                   where emp.Address.ToLower().Contains("e")
            //                   select emp;

            //emps.Add(new Emp() { Name = "Frank", Address = "303 Cedar St" });

            //foreach (Emp emp in filteredEmps)
            //{
            //    Console.WriteLine(emp.Name);
            //}


            //var filteredEmps = (from emp in emps
            //                   where emp.Address.ToLower().Contains("e")
            //                   select emp).ToList();

            //emps.Add(new Emp() { Name = "Frank", Address = "303 Cedar St" });

            //foreach (Emp emp in filteredEmps)
            //{
            //    Console.WriteLine(emp.Name);
            //}


            #endregion

            #region Why One Should use FUNC / Lambada Expression based Where / Select like functions?

            #region Direct Call

            //Stopwatch stopwatch = new Stopwatch();
            //stopwatch.Start();
            //bool result  = Check(20);
            //stopwatch.Stop();
            #endregion

            #region MyDelegate

            //MyDelegate pointer = new MyDelegate(Check);
            //Stopwatch stopwatch = new Stopwatch();
            //stopwatch.Start();
            //bool result = pointer(20);
            //stopwatch.Stop();

            #endregion

            #region FUNC
            //Func<int, bool> pointer = new Func<int, bool> (Check);
            //Stopwatch stopwatch = new Stopwatch();
            //stopwatch.Start();
            //bool result = pointer(20);
            //stopwatch.Stop();
            #endregion

            #region Func + Lambada

            //Func<int, bool> pointer = (i) =>
            //                                {
            //                                    return i > 10;
            //                                };
            #endregion


            #region Expressin Tree 
            //Create 
            Expression<Func<int, bool>> tree = (i) => i > 10;

            //Compile
            Func<int, bool> pointer = tree.Compile();

            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            bool result = pointer(20); //Execute
            stopwatch.Stop();


            Console.WriteLine("Elapsed Ticks  = {0}", stopwatch.ElapsedTicks);


            Console.WriteLine(result);
            #endregion
            #endregion

            Console.ReadLine();

        }

      
        //public static bool Check(int i)
        //{
        //    return i > 10;
        //}

        //public static bool Check(int i)
        //{
        //    return i > 10;
        //}

    }
}
