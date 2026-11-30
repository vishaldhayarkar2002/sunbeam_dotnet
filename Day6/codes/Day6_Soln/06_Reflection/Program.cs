using System.Collections;
using System.Reflection;

namespace _06_Reflection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Three ways to get the metadata of the class
            string s1 = "Sunbeam DAC";
            Type t1 = s1.GetType();
            Console.WriteLine("s1 Type: " + t1.FullName);

            Type t2 = typeof(ArrayList);
            Console.WriteLine("ArrayList Type: " + t2.FullName);

            string str = "System.Collections.Generics.List"; // Console.ReadLine();
            Type t3 = Type.GetType(str);
            Console.WriteLine("UserGiven Type: " + t3?.FullName);
        }
        static void Main2(string[] args)
        {
            // Get info of all classes in the assembly
            string asmPath = @"C:\Users\sunbeam\Desktop\DAC_DOTNET\Day1\MathSoln\MathLib\bin\Debug\MathLib.dll";
            Assembly asm = Assembly.LoadFrom(asmPath);

            foreach (Type type in asm.GetTypes())
            {
                Console.WriteLine("Type Name: " + type.FullName);
                MethodInfo[] methods = type.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
                foreach (MethodInfo method in methods)
                    Console.WriteLine("\t" + method.Name + " -> " + method.ToString());
                FieldInfo[] fields = type.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
                foreach (FieldInfo field in fields)
                    Console.WriteLine("\t" + field.Name + " -> " + field.ToString());
            }
        }
    }
}
