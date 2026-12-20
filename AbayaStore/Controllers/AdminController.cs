using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using AbayaStore.Models;

namespace AbayaStore.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordHasher<AdminUser> _hasher;
        private readonly IWebHostEnvironment _environment;

        public AdminController(
            ApplicationDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
            _hasher = new PasswordHasher<AdminUser>();
        }

        private void LoadCategories()
        {
            ViewBag.Categories = _context.Categories
                .OrderBy(c => c.CategoryName)
                .ToList();
        }

        private bool CategoryExists(int categoryId)
        {
            return categoryId > 0 &&
                   _context.Categories.Any(
                       c => c.CategoryId == categoryId);
        }

        // ADMIN SETUP
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Setup()
        {
            if (_context.AdminUsers.Any())
                return NotFound();

            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Setup(string username, string password)
        {
            if (_context.AdminUsers.Any())
                return NotFound();

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password) ||
                password.Length < 12)
            {
                ViewBag.Error =
                    "Username required hai. Password kam az kam 12 characters ka hona chahiye.";

                return View();
            }

            var admin = new AdminUser
            {
                Username = username.Trim()
            };

            admin.PasswordHash =
                _hasher.HashPassword(admin, password);

            _context.AdminUsers.Add(admin);
            _context.SaveChanges();

            return RedirectToAction("Login");
        }

        // ADMIN LOGIN
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            string username,
            string password)
        {
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error =
                    "Username and password are required.";

                return View();
            }

            var admin = _context.AdminUsers
                .FirstOrDefault(x => x.Username == username);

            if (admin == null ||
                _hasher.VerifyHashedPassword(
                    admin,
                    admin.PasswordHash,
                    password)
                == PasswordVerificationResult.Failed)
            {
                ViewBag.Error =
                    "Invalid username or password.";

                return View();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, admin.Username),
                new Claim(ClaimTypes.Role, "Admin")
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity));

            return RedirectToAction("Dashboard");
        }

        // ADMIN DASHBOARD WITH SALES STATISTICS
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Dashboard()
        {
            ViewBag.TotalOrders =
                await _context.Orders.CountAsync();

            ViewBag.TotalProducts =
                await _context.Products.CountAsync();

            ViewBag.TotalSales =
                await _context.Orders
                    .SumAsync(o => (decimal?)o.TotalAmount) ?? 0m;

            ViewBag.PendingOrders =
                await _context.Orders.CountAsync(
                    o => o.Status != null &&
                         o.Status.ToLower() == "pending");

            ViewBag.CompletedOrders =
                await _context.Orders.CountAsync(
                    o => o.Status != null &&
                         (o.Status.ToLower() == "completed" ||
                          o.Status.ToLower() == "delivered"));

            return View();
        }

        // PRODUCTS LIST
        [Authorize(Roles = "Admin")]
        public IActionResult Products()
        {
            var products = _context.Products
                .Include(p => p.Category)
                .ToList();

            return View(products);
        }

        // ADD PRODUCT PAGE
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult AddProduct()
        {
            LoadCategories();
            return View();
        }

        // SAVE NEW PRODUCT
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddProduct(
            Product product,
            IFormFile imageFile)
        {
            LoadCategories();

            if (!CategoryExists(product.CategoryId))
            {
                ModelState.AddModelError(
                    "CategoryId",
                    "Please select a valid category.");
            }

            if (imageFile == null || imageFile.Length == 0)
            {
                ModelState.AddModelError(
                    "imageFile",
                    "Product image select karein.");
            }
            else
            {
                var extension = Path.GetExtension(
                    imageFile.FileName).ToLowerInvariant();

                var allowedExtensions = new[]
                {
                    ".jpg", ".jpeg", ".png", ".webp"
                };

                if (!allowedExtensions.Contains(extension) ||
                    imageFile.Length > 5 * 1024 * 1024)
                {
                    ModelState.AddModelError(
                        "imageFile",
                        "Sirf JPG, PNG ya WEBP image (maximum 5 MB) upload karein.");
                }
            }

            if (!ModelState.IsValid)
                return View(product);

            var folder = Path.Combine(
                _environment.WebRootPath,
                "images",
                "products");

            Directory.CreateDirectory(folder);

            var extensionToSave = Path.GetExtension(
                imageFile!.FileName).ToLowerInvariant();

            var fileName =
                Guid.NewGuid().ToString("N") + extensionToSave;

            var filePath = Path.Combine(folder, fileName);

            using (var stream = new FileStream(
                filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }

            product.Image = "/images/products/" + fileName;

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return RedirectToAction("Products");
        }

        // EDIT PRODUCT PAGE
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult EditProduct(int id)
        {
            var product = _context.Products.Find(id);

            if (product == null)
                return NotFound();

            LoadCategories();
            return View(product);
        }

        // UPDATE PRODUCT
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProduct(
            Product product,
            IFormFile? imageFile)
        {
            LoadCategories();

            if (!CategoryExists(product.CategoryId))
            {
                ModelState.AddModelError(
                    "CategoryId",
                    "Please select a valid category.");
            }

            if (imageFile != null && imageFile.Length > 0)
            {
                var extension = Path.GetExtension(
                    imageFile.FileName).ToLowerInvariant();

                var allowedExtensions = new[]
                {
                    ".jpg", ".jpeg", ".png", ".webp"
                };

                if (!allowedExtensions.Contains(extension) ||
                    imageFile.Length > 5 * 1024 * 1024)
                {
                    ModelState.AddModelError(
                        "imageFile",
                        "Sirf JPG, PNG ya WEBP image (maximum 5 MB) upload karein.");
                }
            }

            if (!ModelState.IsValid)
                return View(product);

            var existing = await _context.Products
                .FindAsync(product.ProductId);

            if (existing == null)
                return NotFound();

            existing.ProductName = product.ProductName;
            existing.Price = product.Price;
            existing.Description = product.Description;
            existing.CategoryId = product.CategoryId;
            existing.StockQuantity = product.StockQuantity;

            if (imageFile != null && imageFile.Length > 0)
            {
                var extension = Path.GetExtension(
                    imageFile.FileName).ToLowerInvariant();

                var folder = Path.Combine(
                    _environment.WebRootPath,
                    "images",
                    "products");

                Directory.CreateDirectory(folder);

                var fileName =
                    Guid.NewGuid().ToString("N") + extension;

                var filePath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(
                    filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }

                existing.Image = "/images/products/" + fileName;
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Products");
        }

        // DELETE PRODUCT
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound();

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return RedirectToAction("Products");
        }

        // ADMIN LOGOUT
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Login");
        }

        // LOGOUT AND RETURN TO SHOP
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ExitToShop()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Index", "Home");
        }
    }
}