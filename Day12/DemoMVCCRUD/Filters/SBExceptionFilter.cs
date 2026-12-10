using DemoMVCCRUD.Loggers;
using Microsoft.AspNetCore.Diagnostics;

namespace DemoMVCCRUD.Filters
{
    public class SBExceptionFilter : IExceptionHandler
    {
        public ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            string path = httpContext.Request.Path;
            Logger.CurrentLogger.Log("Error " + exception.Message);
            httpContext.Response.Redirect("/Error/HandleError?message="+ exception.Message);
            return ValueTask.FromResult(true);
        }
    }
}
