using Furni.Contexts;
using Furni.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Furni.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BlogController(AppDBContext _context) : Controller
    {
        
        public IActionResult Index()
        {
            var blogs = _context.Blogs.Include(x=>x.Employee).ToList();
            return View(blogs);
        }

        [HttpGet]
        public IActionResult Create()
        {
            SendblogsWithViewBag();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Blog blog)
        {
            if (!ModelState.IsValid) {
                SendblogsWithViewBag();
                return View(blog); }
            _context.Blogs.Add(blog);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var blog = _context.Blogs.FirstOrDefault(p => p.Id == id);
            if (blog == null) return NotFound();
            _context.Blogs.Remove(blog);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }


        [HttpGet]
        public IActionResult Update(int id)
        {
            var blog = _context.Blogs.Find(id);
            if (blog == null) return NotFound();
            SendblogsWithViewBag();
            return View(blog);
        }

        [HttpPost]
        public IActionResult Update(Blog blog)
        {
            if (!ModelState.IsValid) return View(blog);
            var existingBlog = _context.Blogs.Find(blog.Id);
            if (existingBlog == null) return NotFound();
            existingBlog.Title = blog.Title;
            existingBlog.Text = blog.Text;
            existingBlog.employeId = blog.employeId;
            existingBlog.Employee = blog.Employee;
            existingBlog.postedDate = blog.postedDate;
            existingBlog.imageName = blog.imageName;
            existingBlog.imageUrl = blog.imageUrl;
            _context.Update(existingBlog);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        private void SendblogsWithViewBag()
        {
            var employee = _context.Employees.ToList();

            ViewBag.Employees = employee;
        }
    }
}
