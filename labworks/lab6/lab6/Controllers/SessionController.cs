using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
namespace lab6.Controllers
{
    public class SessionController : Controller
    {
        public IActionResult SetSession()
        {
            HttpContext.Session.SetString("Username", "Aditya Pokhrel");
            HttpContext.Session.SetString("Email", "pokhreladitya663@gmail.com");
            HttpContext.Session.SetString("Address", "Bhaktapur");
            ViewBag.Message = "Session data stored successfully";
            return View();
        }
        public IActionResult GetSession()
        {
            ViewBag.Username = HttpContext.Session.GetString("Username");
            ViewBag.Email = HttpContext.Session.GetString("Email");
            ViewBag.Address = HttpContext.Session.GetString("Address");
            return View();
        }
        public IActionResult ClearSession()
        {
            HttpContext.Session.Clear();
            ViewBag.Message = "All Session data clear successfully";
            return View();
        }
    }
}