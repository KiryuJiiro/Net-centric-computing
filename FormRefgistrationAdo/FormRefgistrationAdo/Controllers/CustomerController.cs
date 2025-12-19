using FormRefgistrationAdo.Interfaces;
using FormRefgistrationAdo.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace FormRefgistrationAdo.Controllers
{
    public class CustomerController : Controller
    {
        
        private readonly IDatabaseRegister _dataRegister;
        private readonly IDatabaseRead _dataRead;
        private readonly IDatabasesDelete _dataDelete;
        private readonly IDatabaseUpdate _dataUpdate;
        public CustomerController(IDatabaseRegister dataRegister, IDatabaseRead dataRead, IDatabasesDelete dataDelete, IDatabaseUpdate dataUpdate)
        {
            _dataRegister = dataRegister;
            _dataRead = dataRead;
            _dataDelete = dataDelete;
            _dataUpdate = dataUpdate;
        }
        public IActionResult Register()
        {
            var viewModel = new Customer();
            return View(viewModel);
        }


        [HttpPost]
        public IActionResult Register(Customer model)
        {
            if (ModelState.IsValid)
            {
                var cus = model;
                _dataRegister.Register(cus);

                ViewBag.Message = $"Customer {cus.Name} has been registered";
                return View("Success");
            }
            return View(model);
        }

        public IActionResult List()
        {
            var customers = _dataRead.Read(); 
            return View(customers); 
        }

        [HttpGet]
        public IActionResult Delete()
        {
            var customer = _dataRead.Read();
            return View(customer);
        }
        [HttpPost]
        public IActionResult Delete(int id)
        {
            _dataDelete.Delete(id); 
            return RedirectToAction("List");  
        }

       [HttpGet]
        public IActionResult Edit()
        {
            var customers = _dataRead.Read(); 
            return View(customers);
        }

       
        [HttpGet]
        public IActionResult Reform(int id)
        {
            var customer = _dataRead.Read(id);
            if (customer == null) return NotFound();
            return View(customer);
        }

     
        [HttpPost]
        public IActionResult Reform(Customer model)
        {
            if (ModelState.IsValid)
            {
                _dataUpdate.Update(model);
                return RedirectToAction("Edit"); 
            }
            return View(model); 
        }
    }

}

