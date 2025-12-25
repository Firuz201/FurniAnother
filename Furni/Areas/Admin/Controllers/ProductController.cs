using Furni.Contexts;
using Furni.Models;
using Microsoft.AspNetCore.Mvc;

namespace Furni.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController(AppDBContext _context) : Controller
    {
        public IActionResult Index()
        {
            var products = _context.Products.ToList();
            return View(products);
        }    

        [HttpGet]

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Product product)
        {
            if (!ModelState.IsValid) return View(product);
            _context.Products.Add(product);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var product = _context.Products.FirstOrDefault(p => p.Id == id);
            if (product == null) return NotFound();
            _context.Products.Remove(product);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Toggle(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();
            product.IsDeleted = !product.IsDeleted;
            _context.Products.Update(product);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Update(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();
            return View();
        }

        [HttpPost]
        public IActionResult Update(Product product)
        {
            if (!ModelState.IsValid) return View(product);
            var existingProduct = _context.Products.Find(product.Id);
            if (existingProduct == null) return NotFound();
            existingProduct.Name = product.Name;
            existingProduct.Price = product.Price;
            existingProduct.ImageUrl = product.ImageUrl;
            existingProduct.CreatedTable = product.CreatedTable;
            existingProduct.UpdatedTable = DateTime.UtcNow.AddHours(4);
            _context.Update(existingProduct);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
