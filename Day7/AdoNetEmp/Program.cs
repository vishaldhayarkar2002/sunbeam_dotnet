using Microsoft.Data.SqlClient;

namespace _08_AdoNetEmp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // create connection
            const string CONSTR = @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=CpAcDb;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";
            using (SqlConnection con = new SqlConnection(CONSTR))
            {
                con.Open();
                // create command
                string sql = "SELECT * FROM Employee";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    // execute query and get reader
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        // process reader
                        while(rd.Read())
                        {
                            int id = (int)rd["Id"]; // rd.GetInt32(0);
                            string name = (string)rd["Name"]; //rd.GetString(1);
                            double salary = (double)rd["Salary"]; //rd.GetDouble(2);
                            Console.WriteLine($"{id}, {name}, {salary}");
                        }
                    }
                } // cmd.Dispose();
            } // con.Dispose();
        }
    }
}
