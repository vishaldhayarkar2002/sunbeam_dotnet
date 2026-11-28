using System.Collections;
using System.Reflection;
using System.Xml.Serialization;

namespace _06_Reflection
{
    internal class Program
    {
        static void Main1(string[] args)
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
            string asmPath = @"D:\Nilesh\Aug25\DAC\dotnet\day06\Day06_Soln\MathLib\bin\Debug\net8.0\MathLib.dll";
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
        static void Main(string[] args)
        {
            // Create objects and Invoke method
            string asmPath = @"D:\Nilesh\Aug25\DAC\dotnet\day06\Day06_Soln\MathLib\bin\Debug\net8.0\MathLib.dll";
            Assembly asm = Assembly.LoadFrom(asmPath);
            // get the type
            string type = "MathLib.MyMath";
            Type t = asm.GetType(type);
            // create the object
            object obj = Activator.CreateInstance(t);
            Console.WriteLine("obj = " + obj);
            // find the method in the class
            string method = "Multiply";
            MethodInfo m = t.GetMethod(method, BindingFlags.DeclaredOnly | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
            Console.WriteLine("method = " + m);
            // call the method on the created object
            object result = m.Invoke(obj, new object[] { 22, 7 });
            Console.WriteLine("result = " + result);
        }
        static void Main4(string[] args)
        {
            // Generic code to Invoke method
        }
    }
}
