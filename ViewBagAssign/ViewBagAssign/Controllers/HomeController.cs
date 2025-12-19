using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ViewBagAssign.Models;

namespace ViewBagAssign.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            ViewBag.Name = "Aditya";
            ViewBag.Age = 23;
            ViewBag.Game = "League of legends";
            ViewBag.Roll_no = 3;
            ViewBag.Grade = "sixth";
            return View();
        }

        public IActionResult Privacy()
        {
            ViewData["Name"] = "Aditya";
            ViewData["Age"] = 23;
            ViewData["Game"] = "League of legends";
            ViewData["Roll_no"] = 3;
            ViewData["Grade"] = "sixth";
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
