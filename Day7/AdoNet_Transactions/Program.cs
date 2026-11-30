using Microsoft.Data.SqlClient;

namespace _03_AdoNet_Transactions
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double amount = 2000.0;
            int fromAcc = 1, toAcc = 20;
            const string CON_STR = @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=CpAcDb;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";
            using (SqlConnection con = new SqlConnection(CON_STR))
            {
                con.Open();
                using(SqlTransaction tx = con.BeginTransaction())
                {
                    try
                    {
                        string sql1 = "UPDATE Account SET Balance = Balance - @PAmount WHERE Id=@PId";
                        using(SqlCommand cmd1 = new SqlCommand(sql1, con))
                        {
                            cmd1.Transaction = tx;
                            cmd1.Parameters.AddWithValue("PAmount", amount);
                            cmd1.Parameters.AddWithValue("PId", fromAcc);
                            int count1 = cmd1.ExecuteNonQuery();
                            if (count1 != 1)
                                throw new Exception("Debit Error");
                        }
                        string sql2 = "UPDATE Account SET Balance = Balance + @PAmount WHERE Id=@PId";
                        using (SqlCommand cmd2 = new SqlCommand(sql2, con))
                        {
                            cmd2.Transaction = tx;
                            cmd2.Parameters.AddWithValue("PAmount", amount);
                            cmd2.Parameters.AddWithValue("PId", toAcc);
                            int count2 = cmd2.ExecuteNonQuery();
                            if (count2 != 1)
                                throw new Exception("Credit Error");
                        }
                        tx.Commit();
                        Console.WriteLine("Funds Transferred!");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error: " + ex.Message);
                        tx.Rollback();
                    }
                } // tx.Dispose();
            } // con.Dispose();
        }
    }
}
