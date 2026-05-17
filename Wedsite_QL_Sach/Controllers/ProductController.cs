using Microsoft.AspNetCore.Mvc;
using Wedsite_QL_Sach.Data;
using Microsoft.EntityFrameworkCore;
namespace Wedsite_QL_Sach.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _db;
        public ProductController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index(int? categoryId, string search)
        {
            var query = _db.Products.Include(p => p.Category).AsQueryable();

            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId.Value);

            if (!string.IsNullOrEmpty(search))
                query = query.Where(p => p.Title.Contains(search) || p.Author.Contains(search));

            ViewBag.Categories = await _db.Categories.ToListAsync();
            ViewBag.SelectedCategory = categoryId;
            return View(await query.ToListAsync());
        }

        public async Task<IActionResult> Detail(int id)
        {
            var product = await _db.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) return NotFound();
            return View(product);
        }
    }
}
