using Microsoft.AspNetCore.Mvc.Filters;

namespace DemoMVCCRUD.Filters
{
    public class SBAuthFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if(context.HttpContext.Session.GetString("UserName") == null)
            {
               context.HttpContext.Response.Redirect("/Login/SignIn");
            }

        }
    }
}
