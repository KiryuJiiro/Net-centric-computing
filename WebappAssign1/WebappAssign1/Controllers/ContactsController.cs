using Microsoft.AspNetCore.Mvc;

namespace WebappAssign1.Controllers
{
    public class ContactsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Contacts()
        {
            return View();
        }
        public IActionResult ContactsInfo()
        {
            return View();
        }
    }
}
