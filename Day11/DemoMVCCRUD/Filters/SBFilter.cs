using Microsoft.AspNetCore.Mvc.Filters;
using DemoMVCCRUD.Loggers;

namespace DemoMVCCRUD.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true)]
    public class SBFilter :Attribute, IActionFilter, IResultFilter
    {
        public void OnActionExecuted(ActionExecutedContext context)
        {

            Logger.CurrentLogger.Log(context.HttpContext.Request.Path + " call completed.");
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
          Logger.CurrentLogger.Log(context.HttpContext.Request.Path + " is getting called.");
        }

        public void OnResultExecuted(ResultExecutedContext context)
        {
            Logger.CurrentLogger.Log(context.HttpContext.Request.Path + " UI processed.");
        }

        public void OnResultExecuting(ResultExecutingContext context)
        {
            Logger.CurrentLogger.Log(context.HttpContext.Request.Path + " UI is getting processed.");
        }
    }
}
