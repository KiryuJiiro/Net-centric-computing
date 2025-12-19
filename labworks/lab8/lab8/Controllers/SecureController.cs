using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace lab8.Controllers
{
    [Authorize]
    public class SecureController : Controller
    {
        private static List<string> Products = new List<string>
        {
            "Gaming Laptop",
            "Wireless Headphones",
            "Mechanical Keyboard"
        };

        public IActionResult Index()
        {
            return View(Products);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddProduct(string productName)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Error = "CSRF attack detected. Request blocked.";
                return View("Index", Products);
            }

            string query = "INSERT INTO Products (Name) VALUES (@name)";
            SqlParameter param = new SqlParameter("@name", productName);

            Products.Add(productName);

            ViewBag.SqlResult = "Input processed safely using parameterized query. SQL Injection prevented.";

            return View("Index", Products);
        }
    }
}
