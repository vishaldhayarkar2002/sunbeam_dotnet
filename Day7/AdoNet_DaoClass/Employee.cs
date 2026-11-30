using System;
using System.Collections.Generic;
using System.Text;

namespace _02_AdoNet_DaoClass
{
    // Entity class -- POCO
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Salary { get; set; }
        public override string ToString()
        {
            return $"Employee: Id={Id}, Name={Name}, Salary={Salary}";
        }
    }
}
