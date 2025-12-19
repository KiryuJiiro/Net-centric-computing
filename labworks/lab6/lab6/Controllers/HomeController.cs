using lab6.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace lab6.Controllers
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
            return View();
        }

        public IActionResult SetData()
        {
            HttpContext.Response.Cookies.Append("Username", " Aditya Pokhrel ", new
            CookieOptions
            {
                Expires = DateTime.Now.AddMinutes(5)
            });
            TempData["Message"] = "Cookie Created and TempData Set!";
            return RedirectToAction("GetData");
        }
        public IActionResult GetData()
        {
            string user = HttpContext.Request.Cookies["Username"];
            string msg = TempData["Message"] as string;
            ViewBag.Username = user;
            ViewBag.Message = msg;
            return View();
        }
        public IActionResult DeleteData()
        {
            Response.Cookies.Delete("Username");
            ViewBag.Info = "Cookie Deleted";
            return View();
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore
        = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ??
            HttpContext.TraceIdentifier
            });
        }
    }



}

