using Microsoft.AspNetCore.Mvc;

namespace SalesInventory.Web.Controllers
{
    public class ErrorController : Controller
    {
        [Route("Error")]
        public IActionResult Error()
        {
            return View("Error500");
        }

        [Route("Error/404")]
        public IActionResult Error404()
        {
            return View("Error404");
        }
    }
}
