
using Microsoft.EntityFrameworkCore;
using AbayaStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Text.Json;
using System.Security.Claims;

namespace AbayaStore.Controllers
{
    [Authorize(AuthenticationSchemes = "CustomerCookie")]
    public class CheckoutController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CheckoutController(ApplicationDbContext context)
        {
            _context = context;
        }

        private const string CartSessionKey = "ShoppingCart";

        private List<CartItem> GetCart()
        {
            var cartJson = HttpContext.Session.GetString(CartSessionKey);

            return string.IsNullOrEmpty(cartJson)
                ? new List<CartItem>()
                : JsonSerializer.Deserialize<List<CartItem>>(cartJson)
                    ?? new List<CartItem>();
        }

        private void PrepareCheckout()
        {
            var cart = GetCart();

            ViewBag.Cart = cart;
            ViewBag.Total = cart.Sum(x => x.Price * x.Quantity);
        }

        [HttpGet]
        public IActionResult Index()
        {
            var cart = GetCart();

            if (!cart.Any())
                return RedirectToAction("Index", "Cart");

            PrepareCheckout();

            return View(new CheckoutViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(CheckoutViewModel model)
        {
            var cart = GetCart();

            if (!cart.Any())
                return RedirectToAction("Index", "Cart");

            if (!ModelState.IsValid)
            {
                PrepareCheckout();
                return View(model);
            }

            var customerIdValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(customerIdValue, out int customerId))
                return Challenge("CustomerCookie");

            var customerExists = await _context.Customers
                .AnyAsync(c => c.CustomerId == customerId);

            if (!customerExists)
                return Challenge("CustomerCookie");

            var productIds = cart.Select(x => x.ProductId)
                .Distinct()
                .ToList();

            var products = await _context.Products
                .Where(p => productIds.Contains(p.ProductId))
                .ToListAsync();

            foreach (var item in cart)
            {
                var product = products.FirstOrDefault(
                    p => p.ProductId == item.ProductId);

                if (product == null)
                {
                    ModelState.AddModelError("",
                        item.ProductName + " is no longer available.");

                    PrepareCheckout();
                    return View(model);
                }

                if (item.Quantity <= 0 ||
                    product.StockQuantity < item.Quantity)
                {
                    ModelState.AddModelError("",
                        item.ProductName + " has only " +
                        product.StockQuantity + " items available.");

                    PrepareCheckout();
                    return View(model);
                }
            }

            foreach (var item in cart)
            {
                var product = products.First(
                    p => p.ProductId == item.ProductId);

                product.StockQuantity -= item.Quantity;
            }

            var order = new Order
            {
                CustomerId = customerId,

                CustomerName = model.CustomerName,
                Email = model.Email,
                Phone = model.Phone,
                Address = model.Address,
                City = model.City,
                PostalCode = model.PostalCode,

                OrderDate = DateTime.Now,
                TotalAmount = cart.Sum(x => x.Price * x.Quantity),
                Status = "Pending",

                Items = cart.Select(x => new OrderItem
                {
                    ProductId = x.ProductId,
                    ProductName = x.ProductName,
                    Price = x.Price,
                    Quantity = x.Quantity,
                    Size = x.Size,
                    Length = x.Length
                }).ToList()
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            HttpContext.Session.Remove(CartSessionKey);

            return RedirectToAction("Confirmation",
                new { id = order.OrderId });
        }

        [HttpGet]
        public async Task<IActionResult> Confirmation(int id)
        {
            var customerIdValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(customerIdValue, out int customerId))
                return Challenge("CustomerCookie");

            var order = await _context.Orders
                .Include(x => x.Items)
                .FirstOrDefaultAsync(x =>
                    x.OrderId == id &&
                    x.CustomerId == customerId);

            if (order == null)
                return NotFound();

            return View(order);
        }
    }
}
