using Microsoft.Data.SqlClient;

namespace _01_AdoNet_ConnectedArch
{
    // ConnectionString -- To which Db Server to Connect? -- Key-Value Pair
    //  For Local Db Connection
    //      Data Source=Db Server Instance --> (LocalDB)\MSSQLLocalDB
    //      Initial Catalog=Db/Schema Name --> e.g. CpAcDb
    //      Integrated Secutity=True       i.e. Windows Auth
    //  For Remote Db Connection
    //      Server=Db Server IP/Name       --> e.g. 192.168.1.5
    //      User=Db User Name              --> e.g. sa
    //      Password=Db User Password      --> e.g. *****
    //      Integrated Secutity=False       i.e. No Windows Auth
    //      Initial Catalog=Db/Schema Name --> e.g. CpAcDb

    internal class Program
    {
        public static void Main1(string[] args)
        {   // SELECT operation
            const string CON_STR = @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=CpAcDb;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";
            const string sql = "SELECT * FROM Employee";
            using(SqlConnection con = new SqlConnection(CON_STR))
            {
                con.Open();
                using(SqlCommand cmd = new SqlCommand(sql, con))
                {
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        while(rd.Read()) // fetch next row from db
                            Console.WriteLine($"{rd["Id"]}, {rd["Name"]}, {rd["Salary"]}");
                    } // rd.Dispose();
                } // cmd.Dispose();
            } // con.Dispose();
        }
        public static void Main2(string[] args)
        {
            const string CON_STR = @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=CpAcDb;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";
            const string sql = "SELECT COUNT(*) FROM Employee";
            // OR // SELECT Salary FROM Employee WHERE Id=?
            using (SqlConnection con = new SqlConnection(CON_STR))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    int count = (int)cmd.ExecuteScalar();
                    Console.WriteLine("Employee Count: " + count);
                } // cmd.Dispose();
            } // con.Dispose();
        }
        public static void Main3(string[] args)
        {
            const string CON_STR = @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=CpAcDb;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";
            Console.Write("Enter Emp Id to be Deleted: ");
            string empId = Console.ReadLine();
            // this code is prone to SQL injection attack
            //  to prevent use sql query parameters.
            string sql = $"DELETE FROM Employee WHERE Id={empId}";
            Console.WriteLine("SQL => " + sql);
            using (SqlConnection con = new SqlConnection(CON_STR))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    int count = cmd.ExecuteNonQuery();
                    Console.WriteLine("Rows Affected: " + count);
                } // cmd.Dispose();
            } // con.Dispose();
        }
        public static void Main4(string[] args)
        {
            const string CON_STR = @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=CpAcDb;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";
            Console.Write("Enter Emp Id to be Deleted: ");
            string empId = Console.ReadLine();
            string sql = $"DELETE FROM Employee WHERE Id=@EmpId";
            using (SqlConnection con = new SqlConnection(CON_STR))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("EmpId", empId); // set param before executing query
                    int count = cmd.ExecuteNonQuery();
                    Console.WriteLine("Rows Affected: " + count);
                } // cmd.Dispose();
            } // con.Dispose();
        }
        public static void Main5(string[] args)
        {
            const string CON_STR = @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=CpAcDb;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";
            Console.Write("Enter Emp Name: ");
            string name = Console.ReadLine();
            Console.Write("Enter Emp Salary: ");
            string salary = Console.ReadLine();
            string sql = $"INSERT INTO Employee(Name,Salary) VALUES(@PName,@PSalary)";
            using (SqlConnection con = new SqlConnection(CON_STR))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("PName", name); // set param before executing query
                    cmd.Parameters.AddWithValue("PSalary", salary); // set param before executing query
                    int count = cmd.ExecuteNonQuery();
                    Console.WriteLine("Rows Affected: " + count);
                } // cmd.Dispose();
            } // con.Dispose();
        }
        public static void Main(string[] args)
        {
            const string CON_STR = @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=CpAcDb;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";
            Console.Write("Enter Emp Id to Update: ");
            string id = Console.ReadLine();
            Console.Write("Enter Emp Name: ");
            string name = Console.ReadLine();
            Console.Write("Enter Emp Salary: ");
            string salary = Console.ReadLine();
            string sql = $"UPDATE Employee SET Name=@PName, Salary=@PSalary WHERE Id=@PId";
            using (SqlConnection con = new SqlConnection(CON_STR))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("PName", name); // set param before executing query
                    cmd.Parameters.AddWithValue("PSalary", salary); // set param before executing query
                    cmd.Parameters.AddWithValue("PId", id); // set param before executing query
                    int count = cmd.ExecuteNonQuery();
                    Console.WriteLine("Rows Affected: " + count);
                } // cmd.Dispose();
            } // con.Dispose();
        }
    }
}
