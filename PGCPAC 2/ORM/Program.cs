using AttributesLib;
using System.Reflection;

namespace ORM
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter POCO Library Path");
            string pocoPath = Console.ReadLine();

            Assembly assembly = Assembly.LoadFrom(pocoPath);
            Type[] allTypes = assembly.GetTypes();

            foreach (Type type in allTypes)
            {
                IEnumerable<Attribute> allAttribs = type.GetCustomAttributes();

                string query = "";

                foreach (Attribute attrib in allAttribs)
                {
                    if (attrib is Table)
                    {
                        Table table = (Table)attrib;
                        query = query + 
                                "create table " + table.Name + " ( ";
                        //Console.WriteLine(query);
                    }
                }


                PropertyInfo[] allProps = type.GetProperties();
            
                foreach (PropertyInfo prop in allProps)
                {
                IEnumerable<Attribute> allPropAttribs = prop.GetCustomAttributes();

                    foreach (Attribute attrib in allPropAttribs)
                    {
                        if (attrib is Column)
                        {
                            Column column = (Column)attrib;
                            query = query + 
                                     column.ColumnName + " " + column.ColumnType + "," ;
                            //Console.WriteLine(query);
                        }
                    }
                }

                query = query.TrimEnd(',');
                query = query + " )";
                Console.WriteLine(query);
            }

            Console.ReadLine();
        }
    }
}
