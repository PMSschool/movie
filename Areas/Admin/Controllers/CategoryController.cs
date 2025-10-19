using Microsoft.AspNetCore.Mvc;
using movie.Areas.Admin.Data;
using movie.Areas.Admin.Models;

namespace movie.Areas.Admin.Controllers
{
    public class CategoryController : Controller
    {
        private ApplicationDbContext _context = new();
        [Area("Admin")]
        [HttpGet]
        public IActionResult Index()
        {
            var category = _context.categories.AsQueryable();
            return View(category.AsEnumerable());
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Category category)
        {
            return View();
        }
    }
}
