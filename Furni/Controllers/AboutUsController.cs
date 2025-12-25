using Furni.Contexts;
using Furni.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Furni.Controllers
{
    public class AboutUsController : Controller
    {
        public AppDBContext _context;

        public AboutUsController(AppDBContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var employees = _context.Employees.ToList();
            EmployeesViewModel model = new()
            {
                Employees = employees,
            };
            return View(model);
        }
    }
}
