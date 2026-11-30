using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace _02_AdoNet_DaoClass
{
    public class EmployeeDao
    {
        const string CON_STR = @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=CpAcDb;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";
        public int Add(Employee e)
        {
            int count = -1;
            string sql = $"INSERT INTO Employee(Name,Salary) VALUES(@PName,@PSalary)";
            using (SqlConnection con = new SqlConnection(CON_STR))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("PName", e.Name);
                    cmd.Parameters.AddWithValue("PSalary", e.Salary);
                    count = cmd.ExecuteNonQuery();
                } // cmd.Dispose();
            } // con.Dispose();
            return count;
        }
        public int Update(Employee e)
        {
            int count = -1;
            string sql = $"UPDATE Employee SET Name=@PName, Salary=@PSalary WHERE Id=@PId";
            using (SqlConnection con = new SqlConnection(CON_STR))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("PName", e.Name); // set param before executing query
                    cmd.Parameters.AddWithValue("PSalary", e.Salary); // set param before executing query
                    cmd.Parameters.AddWithValue("PId", e.Id); // set param before executing query
                    count = cmd.ExecuteNonQuery();
                    Console.WriteLine("Rows Affected: " + count);
                } // cmd.Dispose();
            } // con.Dispose();
            return count;
        }
        public int DeleteById(int empId)
        {
            int count = -1;
            string sql = $"DELETE FROM Employee WHERE Id=@EmpId";
            using (SqlConnection con = new SqlConnection(CON_STR))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("EmpId", empId); // set param before executing query
                    count = cmd.ExecuteNonQuery();
                    Console.WriteLine("Rows Affected: " + count);
                } // cmd.Dispose();
            } // con.Dispose();
            return count;
        }
        public Employee? FindById(int empId)
        {
            string sql = "SELECT * FROM Employee WHERE Id=@PId";
            using(SqlConnection con = new SqlConnection(CON_STR))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("PId", empId);
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        if (rd.Read())
                        {
                            Employee e = new Employee
                            {
                                Id = (int)rd["Id"],
                                Name = (string)rd["Name"],
                                Salary = (double)rd["Salary"]
                            };
                            return e;
                        }
                    }
                }
            }
            return null;
        }

        public List<Employee> FindAll()
        {
            List<Employee> list = new List<Employee>();
            string sql = "SELECT * FROM Employee";
            using (SqlConnection con = new SqlConnection(CON_STR))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            Employee e = new Employee
                            {
                                Id = (int)rd["Id"],
                                Name = (string)rd["Name"],
                                Salary = (double)rd["Salary"]
                            };
                            list.Add(e);
                        }
                    }
                }
            }
            return list;
        }
    }
}
