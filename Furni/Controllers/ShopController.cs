using Furni.Contexts;
using Furni.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Furni.Controllers
{
    public class ShopController : Controller
    {
        public AppDBContext _context;

        public ShopController(AppDBContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var products = _context.Products.ToList();
            ShopViewModel model = new()
            {
                Products = products
            };
            return View(model);
        }
    }
}
