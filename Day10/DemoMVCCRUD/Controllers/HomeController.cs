using Microsoft.AspNetCore.Mvc;
using DemoMVCCRUD.Models;

namespace DemoMVCCRUD.Controllers
{
    public class HomeController : Controller
    {
        SbdbContext db = new SbdbContext();    
        public IActionResult Index()
        {
            return View(db.Employees.ToList());
        }

        public IActionResult Create()
        {
            return View();
        }

        public IActionResult AfterCreate(Employee employee)
        {
            db.Employees.Add(employee);
            db.SaveChanges();

            return Redirect("/Home/Index");
        }


        public IActionResult Delete(int? id)
        {
            Employee employeeToDeleted = db.Employees.Find(id);
            db.Employees.Remove(employeeToDeleted);
            db.SaveChanges();

            return Redirect("/Home/Index");    
        }


        public IActionResult Edit(int? id)
        {
            Employee employeeToBeEdited =  db.Employees.Find(id);
            return View("Edit", employeeToBeEdited);
        }

        public IActionResult AfterEdit(Employee updatedEmployee)
        {
            Employee employeeToBeUpdated = 
                db.Employees.Find(updatedEmployee.No);
            employeeToBeUpdated.Name = updatedEmployee.Name;
            employeeToBeUpdated.Address = updatedEmployee.Address;

            db.SaveChanges();

            return Redirect("/Home/Index");
        }
    }
}
