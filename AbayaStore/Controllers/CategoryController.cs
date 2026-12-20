
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AbayaStore.Models;

namespace AbayaStore.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CategoryController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return NotFound();

            var requestedName = name.Trim().ToLower();

            var aliases = new Dictionary<string, string[]>
            {
                ["black"] = new[] { "black", "black abaya", "black abayas" },
                ["open abayas"] = new[] { "open abayas", "open abaya" },
                ["embroidery"] = new[] { "embroidery", "embroidered abaya", "embroidery abayas" }
            };

            var canonicalName = aliases.Keys.FirstOrDefault(key =>
                aliases[key].Contains(requestedName));

            if (canonicalName == null)
                return NotFound();

            var matchingNames = aliases[canonicalName];

            var categories = await _context.Categories.ToListAsync();

            var category = categories.FirstOrDefault(c =>
                matchingNames.Contains(c.CategoryName.Trim().ToLower()));

            if (category == null)
            {
                category = new Category
                {
                    CategoryName = canonicalName == "black"
                        ? "Black"
                        : canonicalName == "open abayas"
                            ? "Open Abayas"
                            : "Embroidery"
                };

                _context.Categories.Add(category);
                await _context.SaveChangesAsync();
            }

            var products = await _context.Products
                .AsNoTracking()
                .Where(p => p.CategoryId == category.CategoryId)
                .ToListAsync();

            ViewBag.CategoryName = category.CategoryName;

            return View(products);
        }
    }
}
