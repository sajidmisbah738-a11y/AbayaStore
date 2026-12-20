
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using AbayaStore.Models;

namespace AbayaStore.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminStockController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminStockController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _context.Products
                .OrderBy(p => p.ProductName)
                .ToListAsync();

            return View("~/Views/Admin/Stock.cshtml", products);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStock(int id, int stockQuantity)
        {
            if (stockQuantity < 0 || stockQuantity > 10000)
                return BadRequest("Invalid stock quantity.");

            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound();

            product.StockQuantity = stockQuantity;

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}
