using Microsoft.AspNetCore.Mvc;

public class ErrorController : Controller
{
    public IActionResult HandleError(string message)
    {
        return View("Error", message);
    }
}