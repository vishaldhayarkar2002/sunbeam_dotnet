using Microsoft.AspNetCore.Mvc;
using DemoMVCCRUD.Filters;
using Microsoft.Identity.Client.Platforms.Features.DesktopOs.Kerberos;
using DemoMVCCRUD.Models;
using System.Net;
namespace DemoMVCCRUD.Controllers
{
    public class LoginController : Controller
    {
        public IActionResult SignIn()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SignIn(Credentials credentials)
        {
            if(ModelState.IsValid)
            {
                if(CheckCredentialsWithDatabase(credentials))
                {
                    HttpContext.Session.SetString("UserName", credentials.UserName);
                    return Redirect("/Home/Index");
                }
                else
                {
                    //ViewData["Message"] = "Invalid Credentials. Please try again.";

                    ViewBag.Message = "Invalid Credentials. Please try again.";
                    return View("SignIn", credentials);
                }
            }
            else
            {
                return View("SignIn", credentials);
            }

        }

        public IActionResult SignOut()
        {
            HttpContext.Session.Remove("UserName");
            return Redirect("/Login/SignIn");
        }

        public bool CheckCredentialsWithDatabase(Credentials credentials)
        {
            //This is what you will check with Database
            if(credentials.UserName == "admin" && credentials.Password == "admin")
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }


}









