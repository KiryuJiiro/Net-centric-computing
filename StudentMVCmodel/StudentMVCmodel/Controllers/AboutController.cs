using Microsoft.AspNetCore.Mvc;
using StudentMVCmodel.Models;

namespace StudentMVCmodel.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult About()
        {
            AboutModel model = new AboutModel();  
            model.Id = 1;
            model.Name = "Test";
            model.Description = "Description about something here";
            return View(model);
        }
  
    }
}
