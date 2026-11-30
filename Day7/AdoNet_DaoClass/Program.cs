namespace _02_AdoNet_DaoClass
{
    internal class Program
    {
        static void Main(string[] args)
        {
            EmployeeDao dao = new EmployeeDao();

            #region Find Emp By Id
            int empId = 20;
            Employee? emp = dao.FindById(empId);
            if(emp != null)
                Console.WriteLine("Found: " + emp);
            else
                Console.WriteLine("Emp Not Found.");
            Console.WriteLine();
            #endregion

            #region Display All Emps
            List<Employee> empList = dao.FindAll();
            empList.ForEach(e => Console.WriteLine(e));
            #endregion
        
            // Assignment: Menu Driven Program to perform CRUD operations on Employee Table using EmpDao
        }
    }
}
