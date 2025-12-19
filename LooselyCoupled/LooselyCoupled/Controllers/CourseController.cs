using Microsoft.AspNetCore.Mvc;
using LooselyCoupled.Interfaces;
using LooselyCoupled.Services;

namespace LooselyCoupled.Controllers
{
    public class CourseController : Controller
    {
        private readonly IAlertMessage _alertmessage;


        public CourseController(IAlertMessage alertMessage)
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
            //AlertMessage message = new AlertMessage();
            NewAlertMessage message = new NewAlertMessage();
            ViewBag.alert = message.Alert();
            return View();
        }
    }
}
