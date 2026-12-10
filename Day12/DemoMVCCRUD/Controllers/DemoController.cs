using DemoMVCCRUD.Loggers;
using DemoMVCCRUD.ModelBinders;
using DemoMVCCRUD.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.ViewEngines;

namespace DemoMVCCRUD.Controllers
{
    public class DemoController : Controller
    {

        public IActionResult Result(int id)
        {
            int x = 10;
            int result = x / id;

            return new ContentResult
            {
                Content = "result is " + result,
                ContentType = "text/plain"
            };

            //try
            //{
            //    int x = 10;
            //    int result = x / id;

            //    return new ContentResult
            //    {
            //        Content = "result is " + result,
            //        ContentType = "text/plain"
            //    };
            //}
            //catch (Exception ex)
            //{
            //    Logger.CurrentLogger.Log("Error in Demo/Result " + ex.Message);
            //    return View("Error");
            //}

            //return View();
            //return new JsonResult(new { Name = "John", Age = 30, Country = "USA" });    
            //return new ContentResult
            //{
            //    Content = "Hello World",
            //    ContentType = "text/plain"
            //};
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index([ModelBinder(typeof(SBModelBinder))]
                                    List <Employee> employees)
        {
            return View();
        }

    }


}
