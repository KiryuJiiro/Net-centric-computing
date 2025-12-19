using Microsoft.AspNetCore.Mvc;

public class UserController : Controller
{
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Register(UserModel model)
    {
        ViewBag.Msg = "Form Submitted Successfully!";
        return View();
    }
}
