using lab7.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace lab7.Controllers
{

    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Books()
        {
            List<Book> books = new List<Book>
            {
                new Book { Id=201, Title="Project Hail Mary", Author="Andy Weir", Price=18.99 },
                new Book { Id=202, Title="The Midnight Library", Author="Matt Haig", Price=14.50 },
                new Book { Id=203, Title="Klara and the Sun", Author="Kazuo Ishiguro", Price=16.25 }
            };

            return View(books);
        }
    }
}
