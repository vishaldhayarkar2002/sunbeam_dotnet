using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using DemoMVC.Models;

#region First Demo code
namespace DemoMVC.Controllers
{
    public class HomeController : Controller
    {
        public HomeController()
        {

        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {

        }

        public override void OnActionExecuted(ActionExecutedContext context)
        {
        }


        public IActionResult Show()
        {
            //return new JsonResult(new { Name = "John", Age = 30 });
            //return new ContentResult() { Content = "Hello World!" };

            Emp emp = 
                new Emp() { No = 1, Name = "ABC", Address = "Pune" };
            return View("MyView",emp);
        }
    }

    //    public class AdminController: Controller
    //    {
    //        public AdminController()
    //        {

    //        }
    //        public IActionResult Index()
    //        {
    //            return View();
    //        }
    //    }


}
#endregion


namespace DemoMVC.Controllers.English
{
    //public class HomeController : Controller
    //{
    //    public IActionResult Show()
    //    {
    //        return View("MyView");
    //    }
    //}
}

namespace DemoMVC.Controllers.French
{ 
    //public class HomeController: Controller
    //{
    //    public IActionResult Show()
    //    {
    //        return View("MyView");
    //    }
    //}
}

#region How to create your own ControllerFactory

//Then you end up in exception about which HomeController To be created 
//like:
//AmbiguousMatchException: The request matched multiple endpoints. Matches:
//DemoMVC.Controllers.French.HomeController.Show(DemoMVC)
//DemoMVC.Controllers.English.HomeController.Show(DemoMVC)
//To resolve such exceptions - solution is to create your own 
//ControllerFactory
//public class MyOwnConrollerFactory : IControllerFactory
//{
//    public object CreateController(ControllerContext context)
//    {
//Your logic to check 
//context.HttpContext.Request.Path - this gives you Home/Show
//context.HttpContext.Request.Headers.AcceptLanguage - this gives
//you default languages available on users browser

//if(context.HttpContext.Request.Headers.AcceptLanguage[0] contains("fr-Fr))
//{
//Search and return object of HomeController from DemoMVC.Controllers.French namespace

//DemoMVC.Controllers.French gives you "Home/Index"
//After Split you get ["Home", "Index"]

//string nameOfController = 
//    "DemoMVC.Controllers.French." + "Home" + ""Controller"";

//return Activator.CreateInstance(nameOfController) as Controller;
//}
//else
//{
//Search and return object of HomeController from DemoMVC.Controllers.English namespace
//}
//}

//public void ReleaseController(ControllerContext context, object controller)
//{
//    throw new NotImplementedException();
//}
//}

#endregion