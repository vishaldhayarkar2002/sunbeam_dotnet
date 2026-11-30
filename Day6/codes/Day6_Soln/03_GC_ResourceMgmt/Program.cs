namespace _03_GC_ResourceMgmt
{
    public class MyClass : IDisposable
    {
        public MyClass( )
        {
            Console.WriteLine("MyClass ctor called");
        }

        public void Dispose()
        {
            //close the resource 
            Console.WriteLine("Dispose method called");
        }
        ~MyClass( )
        {
            //close the resource 
            Console.WriteLine("Dtor called");
        }
    }
    internal class Program
    {
        static void Main1(string[] args)
        {
            MyClass obj = new MyClass();
            //obj.Dispose(); 
            obj = null;
            // obj is not referred by any reference.
            // such unreferenced objects are auto garbage collected.
            //GC.Collect();
            // Internally GC is a thread -- that release mem of unreferenced objects
            // GC.Collect() -- increase priority of GC thread.
            GC.WaitForPendingFinalizers();
            // If objects are marked for destruction and destructor/Finalize() is
            //  implemented, then wait for execution of all pending Finalize() methods.
            //( dtor => internally become Finalize() method) 
        }

        static void Main(string[] args)
        {
            try
            {
                using (MyClass obj = new MyClass())
                {

                }
            }
            catch (Exception e)
            {

            }
        }
    }
}
