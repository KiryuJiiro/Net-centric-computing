using Microsoft.AspNetCore.Mvc;
using LooselyCoupled.Interfaces;
using LooselyCoupled.Services;

namespace LooselyCoupled.Controllers
{
    public class StudentController : Controller
    {
        private readonly IAlertMessage _alertmessage;


        public StudentController(IAlertMessage alertMessage)
        {
            _alertmessage = alertMessage;
        }

        public IActionResult Index()
        {
            ViewBag.message = _alertmessage.Alert();
            return View();
        }

        public IActionResult About()
        {
            AlertMessage message = new AlertMessage();
            ViewBag.alert = message.Alert();
            return View();
        }
    }
}
