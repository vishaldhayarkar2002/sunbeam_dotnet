namespace _03_GC_ResourceMgmt
{
    // class MyClass - Finalize() + IDisposable + using block
    public class MyClass : IDisposable
    {
        public MyClass()
        {
            // open file
            Console.WriteLine("MyClass() called.");
        }
        public void Dispose()
        {
            Console.WriteLine("MyClass Dispose called.");
        }
        ~MyClass() // internally become Finalize() method
        {
            // close file
            Console.WriteLine("MyClass Destructor called.");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            MyClass obj1 = new MyClass();
            obj1.Dispose();
            //delete obj1; // not allowed in Java/C#
            obj1 = null; // obj is not referred by any reference.
                         // such unreferenced objects are auto garbage collected.

            GC.Collect(); // request GC
                // Internally GC is a thread -- that release mem of unreferenced objects
                // GC.Collect() -- increase priority of GC thread.
            GC.WaitForPendingFinalizers();
                // If objects are marked for destruction and destructor/Finalize() is
                //  implemented, then wait for execution of all pending Finalize() methods.
            Console.WriteLine("Bye!");
        }
        static void Main2(string[] args)
        {
            // Dispose() with try-catch-finally
            try
            {
                using (MyClass obj2 = new MyClass())
                {
                    // use the obj2 object
                } // obj2.Dispose() is auto-called.
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }
        }
        static void Main3(string[] args)
        {
            // using block
        }
    }
}
