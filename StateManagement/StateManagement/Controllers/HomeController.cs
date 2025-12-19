using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using StateManagement.Models;

namespace StateManagement.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        //usage of httpconext to maintain state
        public IActionResult Index()
        {
            var request = HttpContext.Request;
            var userAgent = request.Headers["User-Agent"].ToString();
            var ipAddress = HttpContext.Connection.RemoteIpAddress.ToString();

            return View();
        }

        //usage of session to maintain state
        public IActionResult SetSession()
        {
            HttpContext.Session.SetString("Username", "Zero");
            return RedirectToAction("GetSession");
        }

        public IActionResult GetSession()
        {
            var userName = HttpContext.Session.GetString("Username");

            if(userName == null)
            {
                return Content("Session is empty or expired");
            }
            return Content($"Hello, {userName}");
        }

        public IActionResult SetCookies()
        {
            Response.Cookies.Append("UserName", "X", new CookieOptions
            {
                Expires = DateTimeOffset.Now.AddDays(1)
            }
            );
            return Ok("Cookies set sucessfully");
        }

        public IActionResult GetCookies()
        {
            var userName = Request.Cookies["UserName"];
            if(userName != null)
            {
                return Ok($"Cookie value :{userName}");
            }
            else
            {
                return Ok("Cookie not found");
            }
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
