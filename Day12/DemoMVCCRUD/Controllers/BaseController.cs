using DemoMVCCRUD.Filters;
using Microsoft.AspNetCore.Mvc;

namespace DemoMVCCRUD.Controllers
{
    [SBFilter]
    public abstract class BaseController : Controller { }

}
