using EFwAdo.Interfaces;
using EFwAdo.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;   
using System.Threading.Tasks;

namespace EFwAdo.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IDbService _dbService;

        public EmployeeController(IDbService dbService)
        {
            _dbService = dbService;
        }

       
        public IActionResult Index()
        {
            var employees = _dbService.GetAllEmployees();
            return View(employees);
        }

      
        public IActionResult Details(int? id)
        {
            if (id == null) return NotFound();

            var employee = _dbService.GetEmployeeById(id.Value);
            if (employee == null) return NotFound();

            return View(employee);
        }

     
        public IActionResult Create()
        {
            return View();
        }

     
        [HttpPost]
        public async Task<IActionResult> Create(Employee employee)
        {
            if (ModelState.IsValid)
            {
                await _dbService.AddEmployee(employee);
                return RedirectToAction(nameof(Index));
            }
            return View(employee);
        }

      
        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();

            var employee = _dbService.GetEmployeeById(id.Value);
            if (employee == null) return NotFound();

            return View(employee);
        }

        [HttpPost]

        public async Task<IActionResult> Edit(int id, Employee employee)
        {
            if (id != employee.Id) return NotFound();

            if (ModelState.IsValid)
            {
                await _dbService.UpdateEmployee(employee);
                return RedirectToAction(nameof(Index));
            }

            return View(employee);
        }


        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();

            var employee = _dbService.GetEmployeeById(id.Value);
            if (employee == null) return NotFound();

            return View(employee);
        }

       
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _dbService.DeleteEmployee(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
