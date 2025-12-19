using Microsoft.AspNetCore.Mvc;
using StudentMVCmodel.Models;

namespace StudentMVCmodel.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Index()
        {
            IndexModel model = new IndexModel();
            model.Age = 23;
            model.Name = "Ram";
            model.Id = 1;
            return View(model);
        }
    }
}
