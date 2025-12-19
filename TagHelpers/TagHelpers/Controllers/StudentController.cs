// Controllers/StudentController.cs
using Microsoft.AspNetCore.Mvc;
using MvcDemo.Models;
using System.Collections.Generic;
namespace MvcDemo.Controllers
{
    public class StudentController : Controller
    {
        // GET: Student/Create
        public IActionResult Create()
        {
            var viewModel = new StudentViewModel
            {
                Student = new Student(),
                AvailableCourses = new List<string> { "C#", "Java", "Python", "JavaScript" }
            };
            return View(viewModel);
        }

        // POST: Student/Create
        [HttpPost]
        public IActionResult Create(StudentViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Model binding automatically binds form fields → Student object
                var student = model.Student;

                // Save to database (not implemented, just demonstration)
                ViewBag.Message = $"Student {student.Name} registered for {student.Course}!";
                return View("Success");
            }

            // If invalid, reload courses
            model.AvailableCourses = new List<string> { "C#", "Java", "Python", "JavaScript" };
            return View(model);
        }
    }
}