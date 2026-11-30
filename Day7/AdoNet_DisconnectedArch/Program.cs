using Microsoft.Data.SqlClient;
using System.Data;

namespace _05_AdoNet_DisconnectedArch
{
    internal class Program
    {
        public static void Main1(string[] args)
        {
            const string CON_STR = @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=CpAcDb;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";
            DataSet ds = new DataSet(); // empty dataset
            Console.WriteLine("DataSet Tables Count (Initially): " + ds.Tables.Count);
            using (SqlConnection con = new SqlConnection(CON_STR))
            {
                string sql = "SELECT * FROM Employee";
                using(SqlDataAdapter adapter = new SqlDataAdapter(sql, con))
                {
                    adapter.Fill(ds); 
                    // temp conn open, select query execute, data fetch, stored in dataset, temp conn close
                } // adapater.Dispose();
            } // con.Dispose();

            // Now we can process data offline (db disconnected) from the DataSet.
            Console.WriteLine("DataSet Tables Count: " + ds.Tables.Count);
            DataTable table = ds.Tables[0];
            Console.WriteLine("DataTable Columns Count: " + table.Columns.Count);
            Console.WriteLine("DataTable Rows Count: " + table.Rows.Count);
            foreach(DataRow row in table.Rows)
                Console.WriteLine($"ROW => {row["Id"]}, {row["Name"]}, {row["Salary"]}");
        }

        static void Main(string[] args)
        {
            const string CON_STR = @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=CpAcDb;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";
            DataSet ds = new DataSet(); // empty dataset
            Console.WriteLine("DataSet Tables Count (Initially): " + ds.Tables.Count);
            using (SqlConnection con = new SqlConnection(CON_STR))
            {
                string sql = "SELECT Id, Name, Salary FROM Employee";
                using (SqlDataAdapter adapter = new SqlDataAdapter(sql, con))
                {
                    Console.WriteLine("Connection State : " + con.State); // Closed
                    adapter.Fill(ds, "Employee"); // con was Open during Fill() temp.
                    Console.WriteLine("Connection State : " + con.State); // Closed

                    // Offline Modify Data in DataSet.
                    DataTable table = ds.Tables["Employee"];
                    Console.WriteLine("Emp table rows: " + table.Rows.Count);

                    using (SqlCommandBuilder cmdBuilder = new SqlCommandBuilder(adapter))
                    {   // cmdBuilder -- builds INSERT, UPDATE, DELETE cmd - based on given SELECT cmd.
                        DataRow newRow = table.NewRow(); // empty row
                        newRow["Name"] = "SPIDERMAN";     // initialize row fields
                        newRow["Salary"] = 95000;       // initialize row fields
                        table.Rows.Add(newRow);         // add row into table - in memory

                        DataRow dtRow = table.Rows[2];    // access 2nd row in table
                        dtRow["Salary"] = 50003;          // update row field - in memory

                        Console.WriteLine("Display Updated Data Table: ");
                        foreach (DataRow row in table.Rows)
                            Console.WriteLine($"ROW => {row["Id"]}, {row["Name"]}, {row["Salary"]}");

                        dtRow = table.Rows[0];
                        dtRow.Delete();                   // delete row from table - in memory

                        // connection state -- Closed
                        int rowsAffected = adapter.Update(ds, "Employee"); // connection opened temp
                        // connection state -- Closed
                        Console.WriteLine("Rows Affected: " + rowsAffected);
                    }
                }
            } 

        }
    }
}
