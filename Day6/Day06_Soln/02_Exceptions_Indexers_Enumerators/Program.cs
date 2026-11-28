using Microsoft.VisualBasic;
using System.Collections;

namespace _02_Exceptions_Indexers_Enumerators
{
    // User defined Stack implementation + Expression-bodied methods/properties + Indexers
    public class MyStack
    {
        private int[] _arr;
        private int _top = -1;
        public MyStack(int capacity) => _arr = new int[capacity];
        public int Capacity => _arr.Length;
        public int Count => _top + 1;
        public void Push(int value) => _arr[++_top] = value;
        public int Pop() => _arr[_top--];
        public int Peek() => _arr[_top];
        public int this[int index]
        {
            get
            {
                if (index < 0 || index > _top)
                    throw new InvalidIndexException(index);
                return _arr[index];
            }
            set
            {
                if (index < 0 || index > _top)
                    throw new InvalidIndexException(index);
                _arr[index] = value;
            }
        }
        public IEnumerator GetEnumerator()
        {
            for (int i = 0; i <= _top; i++)
                yield return _arr[i];
        }
    }
    // User defined Exceptions
    public class InvalidIndexException : ApplicationException
    {
        private int _index;
        public InvalidIndexException(int index)
            :base($"Invalid Index: {index}")
        {
            this._index = index;
        }
        public int Index => _index;
    }
    // Enumerator
    internal class Program
    {
        static void Main(string[] args)
        {
            MyStack s = new MyStack(5);
            s.Push(1);
            s.Push(2);
            s.Push(3);
            s.Push(4);
            s.Push(5);
            Console.WriteLine("Popped Element: " + s.Pop());
            int index = 2;
            s[index] = 30; // call indexer setter
                            // s.set_this(index, value=30);
            Console.WriteLine($"Stack Elem at Index {index} = " + s[index]); // call indexer getter
                                                                             // s.get_this(index);
            
            // display all elements in stack
            //for(int i = 0; i < s.Count; i++)
            //    Console.WriteLine("Stack Elem: " + s[i]);
            
            foreach(int ele in s)
                Console.WriteLine("Stack Elem: " + ele);
            try
            {
                // open any resource
                int num = s[2]; //s[6];
                Console.WriteLine("\nStack Elem: " + num);
            }
            catch(InvalidIndexException ex)
            {
                //Console.WriteLine(ex.ToString());
                Console.WriteLine("ERROR: " + ex.Message);
                Console.WriteLine("Wrong Index: " + ex.Index); // our property
                Console.WriteLine("Stack Trace: " + ex.StackTrace);
            }
            catch(Exception ex)
            {
                //ex.InnerException // to access chained exception
                Console.WriteLine("Generic Catch Block: " + ex.Message);
            }
            finally
            {
                Console.WriteLine("Finally...");
                // close the resource
            }
        }

        class MyClass
        {
            /*
            public IEnumerator GetEnumerator()
            {
                yield return 11;
                yield return 22;
                yield return 33;
                yield return 44;
                yield return 55;
            }
            */
            public IEnumerator GetEnumerator()
            {
                int a = 0, b = 1, c;
                for (int i = 1; i <= 10; i++)
                {
                    yield return a;
                    c = a + b;
                    a = b;
                    b = c;
                }
            }
        }
        static void Main2(string[] args)
        {
            MyClass obj = new MyClass();
            foreach(int num in obj)
                Console.WriteLine(num);
        }
    }
}
