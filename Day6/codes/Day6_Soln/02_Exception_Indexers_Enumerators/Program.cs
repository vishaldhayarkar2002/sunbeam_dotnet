using System.Collections;

namespace _02_Exception_Indexers_Enumerators
{
    public class MyStack
    {
        //Expression Bodied members 
        private int _top = -1;
        private int[] _arr; 

        public MyStack(int capacity) => _arr = new int[capacity];

        public int Capacity() => _arr.Length;

        public int Count() => _top + 1;

        public void Push(int value) => _arr[++_top] = value;

        public int Pop() => _arr[_top--];

        public int Peek() => _arr[_top]; 

        //Indexer 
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
            {
                yield return _arr[i];
            }
        }

    }
    class InvalidIndexException : ApplicationException
    {
        int _index;
        public InvalidIndexException(int index) : base($"Index = {index}") 
        {
            _index = index;
        }
        public int Index => _index; 
    }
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
            //int e = s.Peek();
            //Console.WriteLine("ele : " + e);
            //s[2] = 20;
            //Console.WriteLine("ele : " + s[2]);
            for (int i = 0; i < s.Count(); i++)
            {
                Console.WriteLine(s[i]);
            }
            //foreach (var ele in s)
            //{
            //    Console.WriteLine(ele);
            //}
            try
            {
                //s[2] = 10; 
                s[333] = 200; 
            }
            catch(InvalidIndexException ex)
            {
                Console.WriteLine("Message : " +ex.Message);
                Console.WriteLine("stacktrac : " + ex.StackTrace);
                Console.WriteLine("Index : " + ex.Index);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Generic catch block");
            }
            finally
            {
                Console.WriteLine("Resource closed");
            }
        }
    }
}
