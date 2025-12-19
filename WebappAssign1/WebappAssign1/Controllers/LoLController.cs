using Microsoft.AspNetCore.Mvc;

namespace WebappAssign1.Controllers
{
    public class LoLController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult LeagueOfLegends()
        {
            return View();
        }
        public IActionResult JungleGap()
        {
            return View();
        }
    }
}
