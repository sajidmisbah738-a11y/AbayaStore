
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AbayaStore.Models;

namespace AbayaStore.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _context.Products
                .ToListAsync();

            return View(products);
        }

        public async Task<IActionResult> Details(int id)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
                return NotFound();

            ViewBag.Reviews = await _context.Reviews
                .Include(r => r.Customer)
                .Where(r => r.ProductId == id && r.IsApproved)
                .OrderByDescending(r => r.ReviewDate)
                .ToListAsync();

            return View(product);
        }
    }
}
