using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters.Binary;

namespace _02DemoSerialization
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Emp emp = new Emp() { No = 1, Name = "ABCD" };
            BinaryFormatter binaryFormatter = new BinaryFormatter();
            binaryFormatter.Serialize(new FileStream("D:\\SunbeamPGCPAC\\PGCPAC\\data.txt", FileMode.Create), emp);
            Console.WriteLine();

        }
    }

    [Serializable]
    [ComAliasName("Emp")]
    public class Emp
    {
        private int _No;
        private string _Name;

        [NonSerialized]
        private string _Password = "1234";

        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }

        public int No
        {
            get { return _No; }
            set { _No = value; }
        }

    }
}
