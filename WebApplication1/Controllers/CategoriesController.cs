using Microsoft.AspNetCore.Mvc;
using Session1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class CategoriesController : Controller
    {
        ApplicationDbContext context = new ApplicationDbContext();
        public ViewResult Index()
        {
            var categories = context.Categories.ToList();
            return View("Index", categories);
        }
        public ViewResult Details(int id)
        {
            var category = context.Categories.Find(id);
            return View("Details", category);
        }
        public ViewResult Create() 
        {
            return View("Create",new Category());
        }
        public IActionResult Store(Category New)
        {
            if (ModelState.IsValid) { 
            context.Categories.Add(New);
            context.SaveChanges();
            return RedirectToAction("Index");
            }
            return View("Create",New);
        }
        public IActionResult Delete(int id)
        {
            var categories = context.Categories.Find(id);
            context.Categories.Remove(categories);
            context.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult update(int id)
        {
            var categories = context.Categories.Find(id);
            return View("update", categories);
        }
        public IActionResult edit(Category New)
        {
            if (ModelState.IsValid)
            {
                var categories = context.Categories.Find(New.Id);
                categories.Name = New.Name;
                categories.Description = New.Description;
                context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View("update", New);
        }
    }
}
