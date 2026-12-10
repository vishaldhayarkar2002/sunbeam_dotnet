using Microsoft.AspNetCore.Mvc;
using DemoMVCCRUD.Models;
using Microsoft.AspNetCore.Mvc.Filters;
using DemoMVCCRUD.Filters;
using DemoMVCCRUD.ModelBinders;

namespace DemoMVCCRUD.Controllers
{

    [SBAuthFilter]
    [SBFilter]
    public class HomeController : BaseController
    {
        SbdbContext db = new SbdbContext();

        public IActionResult Index()
        {
            //ViewBag.MasterPage = "SecondMaster";
            ViewBag.Title = "Welcome Home";
            return View(db.Employees.ToList());
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Title = "Create New Employee";
            return View();
        }

        [HttpPost]
        public IActionResult Create([ModelBinder(typeof(SBModelBinder))] Employee employee)
        {
            if (ModelState.IsValid)
            {

                db.Employees.Add(employee);
                db.SaveChanges();

                return Redirect("/Home/Index");
            }
            else
            {
                return View("Create", employee);
            }
        }

        //public IActionResult AfterCreate(Employee employee)
        //{
        //    db.Employees.Add(employee);
        //    db.SaveChanges();

        //    return Redirect("/Home/Index");
        //}


        public IActionResult Delete(int? id)
        {
            Employee employeeToDeleted = db.Employees.Find(id);
            db.Employees.Remove(employeeToDeleted);
            db.SaveChanges();

            return Redirect("/Home/Index");    
        }


        [HttpGet]
        public IActionResult Edit(int? id)
        {
            Employee employeeToBeEdited =  db.Employees.Find(id);
            ViewBag.Title = "Edit Employee Here";
            return View("Edit", employeeToBeEdited);
        }

        [HttpPost]
        public IActionResult Edit(Employee updatedEmployee)
        {
            Employee employeeToBeUpdated =
                db.Employees.Find(updatedEmployee.No);
            employeeToBeUpdated.Name = updatedEmployee.Name;
            employeeToBeUpdated.Address = updatedEmployee.Address;

            db.SaveChanges();

            return Redirect("/Home/Index");
        }

        //public IActionResult AfterEdit(Employee updatedEmployee)
        //{
        //    Employee employeeToBeUpdated = 
        //        db.Employees.Find(updatedEmployee.No);
        //    employeeToBeUpdated.Name = updatedEmployee.Name;
        //    employeeToBeUpdated.Address = updatedEmployee.Address;

        //    db.SaveChanges();

        //    return Redirect("/Home/Index");
        //}
    
    
        public IActionResult About()
        {
            return View();
        }
    
    }

   
}








