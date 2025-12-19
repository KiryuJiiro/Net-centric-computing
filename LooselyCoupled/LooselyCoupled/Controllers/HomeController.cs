using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using LooselyCoupled.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using LooselyCoupled.Interfaces;
using LooselyCoupled.Services;

namespace LooselyCoupled.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IAlertMessage _alertmessage;

   
        public HomeController(IAlertMessage alertMessage)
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

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
