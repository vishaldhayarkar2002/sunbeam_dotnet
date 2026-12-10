using Microsoft.AspNetCore.Mvc;
using DemoMVCCRUD.Models;
using Microsoft.AspNetCore.Mvc.Filters;
using DemoMVCCRUD.Filters;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace DemoMVCCRUD.Controllers
{

    [SBAuthFilter]
    public class HomeController : BaseController
    {
        SbdbContext db = new SbdbContext();

        public IActionResult Index()
        {
            return View(db.Employees.ToList());
        }

        [HttpGet]
        public IActionResult Create()
        {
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
    }

    public class SBModelBinder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            return Task.CompletedTask;
        }
    }

}








