using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wedsite_QL_Sach.Data;
namespace Wedsite_QL_Sach.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;
        public HomeController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var featured = await _db.Products
                .Include(p => p.Category)
                .Where(p => p.IsFeatured)
                .ToListAsync();

            var categories = await _db.Categories.ToListAsync();

            ViewBag.Categories = categories;
            return View(featured);
        }
    }
}
