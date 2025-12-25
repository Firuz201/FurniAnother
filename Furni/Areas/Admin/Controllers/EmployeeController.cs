using Furni.Contexts;
using Furni.Models;
using Microsoft.AspNetCore.Mvc;

namespace Furni.Areas.Admin.Controllers
{
        [Area("Admin")]
    public class EmployeeController(AppDBContext _context) : Controller
    {
        public IActionResult Index()
        {
            var employees = _context.Employees.ToList();
            return View(employees);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Employee employee)
        {
            if (!ModelState.IsValid) return View(employee);
            _context.Employees.Add(employee);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var employee = _context.Employees.FirstOrDefault(p => p.Id == id);
            if (employee == null) return NotFound();
            _context.Employees.Remove(employee);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }


        [HttpGet]
        public IActionResult Update(int id)
        {
            var employee = _context.Employees.Find(id);
            if (employee == null) return NotFound();
            return View(employee);
        }

        [HttpPost]
        public IActionResult Update(Employee employee)
        {
            if (!ModelState.IsValid) return View(employee);
            var existingEmployee = _context.Employees.Find(employee.Id);
            if (existingEmployee == null) return NotFound();
            existingEmployee.FirstName = employee.FirstName;
            existingEmployee.LastName = employee.LastName;
            existingEmployee.Position = employee.Position;
            existingEmployee.ImageName = employee.ImageName;
            existingEmployee.ImageUrl = employee.ImageUrl;
            _context.Update(existingEmployee);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
