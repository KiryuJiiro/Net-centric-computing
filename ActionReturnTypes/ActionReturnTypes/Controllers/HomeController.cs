using ActionReturnTypes.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace ActionReturnTypes.Controllers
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

        public IActionResult Google()
        {
            return Redirect("https://www.google.com");
        }

        public IActionResult GetPlayer()
        {
            var player = new
            {
                Name = "Lujana",
                Gender = "Girl",
                Grade = "Bachelors"
            };

            return Json(player);
        }
        
        public IActionResult Nothing()
        {
            return new EmptyResult();
        }

        public IActionResult DownloadDoc()
        {
            var filePath = "C:\\Lujana\\ActionReturnTypes\\ActionReturnTypes\\Files\\moifile.docx";
            // Read file into byte array
            var fileBytes = System.IO.File.ReadAllBytes(filePath);
            // Return file for download
            return File(fileBytes, "application/msword", "moifile.doc");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
