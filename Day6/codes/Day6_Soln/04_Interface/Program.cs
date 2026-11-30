using System.Threading.Channels;

namespace _04_Interface
{
    interface ILogger
    {
        void Log(string message); //abstract method 

        void LogError(string message) //default method 
        {
            Console.WriteLine("ERROR  : " + message);
        }
        void LogWarning(string message)//default method 
        {
            Console.WriteLine("WARNING : " + message);
        }
    }
    class ConsoleLogger : ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine("Console : Log :" + message);
        }
        public void LogError(string message)
        {
            Console.WriteLine("Console : ERROR  : " + message);
        }
    }
    interface IA
    {
        void fun() => Console.WriteLine("IA.fun() called");   
    }
    interface IB : IA
    {
        void IA.fun() => Console.WriteLine("IB.fun() called");
    }
    interface IC : IA 
    {
        void IA.fun() => Console.WriteLine("IC.fun() called"); 
    }
    class DerivedClass : IB , IC
    {
        void IA.fun() => Console.WriteLine("IA.fun() called"); // we can call this method on IA ref 

        //public void fun( ) => Console.WriteLine("Derived fun() called");// we can call this method on Dervied ref 
    }
    internal class Program
    {
        static void Main1(string[] args)
        {
            // we can call unimplemented default method of interface
            // only on interface reference 
            ILogger obj1 = new ConsoleLogger();
            //obj1.Log("one");
            //obj1.LogError("two");
            //obj1.LogWarning("three"); 
            ConsoleLogger consoleLogger = new ConsoleLogger();
            consoleLogger.Log("one"); //ConsoleLogger => Log()
            consoleLogger.LogError("two");   //ConsoleLogger => LogError()
            //consoleLogger.LogWarning("three"); //we cannot call unimplemented default 
            // method on class reference ( we need to have the reference of interface) 
        }

        static void Main(string[] args)
        {
            IA obj1 = new DerivedClass();
            obj1.fun(); 
            DerivedClass obj = new DerivedClass();
            //obj.fun(); 
        }
    }
}
