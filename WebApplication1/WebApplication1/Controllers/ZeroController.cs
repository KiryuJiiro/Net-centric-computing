using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class ZeroController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult MyFirstAction()
        {
            return View();
        }
    }
}
