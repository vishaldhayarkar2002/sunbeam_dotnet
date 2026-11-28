namespace _04_Interfaces
{
    interface ILogger
    {
        void Log(string message);
        void LogError(string message)
        {
            Console.WriteLine("ERROR: " + message);
        }
        void LogWarning(string message)
        {
            Console.WriteLine("WARNING: " + message);
        }
    }
    class ConsoleLogger : ILogger
    {
        public void Log(string message) {
            Console.WriteLine("Console -> " + message);
        }
        public void LogError(string message)
        {
            Console.WriteLine("Console -> ERROR: " + message);
        }
    }

    interface IA
    {
        void Fun() => Console.WriteLine("IA.Fun() called");
    }
    interface IB : IA
    {
        void IA.Fun() => Console.WriteLine("IB.Fun() called");
    }
    interface IC : IA
    {
        void IA.Fun() => Console.WriteLine("IC.Fun() called");
    }
    class Derived : IB, IC
    {
        // explicit implementation of IA.Fun() // will be called on IA ref only - not on Derived ref
        //void IA.Fun() => Console.WriteLine("Derived.Fun() called");
        
        // implicit implemnentation of IA.Fun()
        public void Fun() => Console.WriteLine("Derived.Fun() called");
    }
    internal class Program
    {
        static void Main1(string[] args)
        {
            //ILogger logger1 = new ConsoleLogger();
            //logger1.Log("One");             // ConsoleLogger.Log()        // overridden
            //logger1.LogError("Two");        // ConsoleLogger.LogError()   // overridden
            //logger1.LogWarning("Three");    // ILogger.LogWarning()       // not overridden

            ConsoleLogger logger2 = new ConsoleLogger();
            logger2.Log("One");             // ConsoleLogger.Log()        // overridden
            logger2.LogError("Two");        // ConsoleLogger.LogError()   // overridden
            //logger2.LogWarning("Three");  // Compiler Error
            // Using Derived class ref, cannot access default interface method
            // Using Derived class ref, can only access overridden methods
        }
        static void Main(string[] args)
        {
            IA obj = new Derived();
            obj.Fun();
            Derived obj2 = new Derived();
            obj2.Fun();
        }
    }
}
