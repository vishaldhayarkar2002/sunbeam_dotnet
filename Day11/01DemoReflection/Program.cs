using System.Reflection;

namespace _01DemoReflection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Enter any DLL / EXE built on .NET Core 8.0");
            //var path = Console.ReadLine();
            var path = @"D:\SunbeamPGCPAC\PGCPAC\MathLib\bin\Debug\net8.0\MathLib.dll";

            Assembly assembly = Assembly.LoadFrom(path);

            Type[] types = assembly.GetTypes();

            foreach (Type type in types)
            {
                Console.WriteLine(type.FullName);

                var attributes = type.GetCustomAttributes();

                bool isSerializable = false;

                foreach (var attribute in attributes)
                {
                    if (attribute is SerializableAttribute)
                    {
                        isSerializable = true;
                        break;
                    }
                }

                if (isSerializable)
                {
                    Console.WriteLine("{0} is marked as serializzable!", type.Name);
                }
                    else
                {
                    Console.WriteLine("{0} is NOT marked as serializzable!", type.Name);
                }

                object obj = assembly.CreateInstance(type.FullName);


                MethodInfo []allMethods =  type.GetMethods();

                foreach (MethodInfo method in allMethods)
                {
                    Console.Write(" -- "  + method.ReturnType);
                    Console.Write( " " +  method.Name);

                    ParameterInfo[] allParams = method.GetParameters();
                    Console.Write( " ( ");
                    foreach (ParameterInfo param in allParams)
                    {
                        Console.Write(" " + param.ParameterType + " " + param.Name);
                    }
                    Console.Write(" ) ");
                    Console.WriteLine();
                }
                Console.WriteLine("------------------------");

                foreach (var method in allMethods)
                {
                    Console.WriteLine("Calling method {0}", method.Name);
                    Console.WriteLine();
                    ParameterInfo []allparams =  method.GetParameters();
                  object[] allParamValues = 
                        new object[allparams.Length];

                  for (int i =0; i<allparams.Length; i++)
                    {
                        ParameterInfo para = allparams[i];

                        Console.WriteLine("Enter the value for parameter {0} of type {1}", para.Name, para.ParameterType);
                        
                        allParamValues[i] =Convert.ChangeType(Console.ReadLine(), para.ParameterType);
                    }

                  object output =  type.InvokeMember(method.Name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.InvokeMethod, null, obj, allParamValues);

                    Console.WriteLine("outout is {0}", output);

                    Console.ReadLine();

                }
            }

            Console.ReadLine();
        }
    }
}
