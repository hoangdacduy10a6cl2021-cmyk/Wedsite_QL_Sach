using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Wedsite_QL_Sach.Data;
using Wedsite_QL_Sach.Models;
namespace Wedsite_QL_Sach.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _db;
        private const string CartKey = "Cart";

        public CartController(ApplicationDbContext db) => _db = db;

        private List<CartItem> GetCart()
        {
            var json = HttpContext.Session.GetString(CartKey);
            return json == null ? new List<CartItem>() : JsonSerializer.Deserialize<List<CartItem>>(json);
        }

        private void SaveCart(List<CartItem> cart)
        {
            HttpContext.Session.SetString(CartKey, JsonSerializer.Serialize(cart));
        }

        public IActionResult Index()
        {
            return View(GetCart());
        }

        public async Task<IActionResult> Add(int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product == null) return NotFound();

            var cart = GetCart();
            if (!cart.Any(c => c.ProductId == id))
            {
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    Title = product.Title,
                    Price = product.Price,
                    CoverImage = product.CoverImage
                });
            }
            SaveCart(cart);
            return RedirectToAction("Index");
        }

        public IActionResult Remove(int id)
        {
            var cart = GetCart();
            cart.RemoveAll(c => c.ProductId == id);
            SaveCart(cart);
            return RedirectToAction("Index");
        }
    }
}
