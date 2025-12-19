using CustomerRegistrationform.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
namespace CustomerRegistrationform.Controllers
{
    public class CustomerController : Controller
    {
        public IActionResult Register()
        {
            var viewModel = new CustomerViewModel
            {
                customer = new Customer(),
               PaymentMethod = new List<string> { "Cash","Online" }
            };
            return View(viewModel);
        }

        
        [HttpPost]
        public IActionResult Register(CustomerViewModel model)
        {
            if (ModelState.IsValid)
            {
                var cus = model.customer;

                ViewBag.Message = $"Customer {cus.Name} has selected {cus.PaymentMethods} for payment!";
                return View("Success");
            }

            model.PaymentMethod = new List<string> { "Cash","Online" };
            return View(model);
        }
    }
}