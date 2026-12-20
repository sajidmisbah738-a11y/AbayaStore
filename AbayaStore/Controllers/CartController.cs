
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using AbayaStore.Models;

namespace AbayaStore.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        private const string CartSessionKey = "ShoppingCart";

        private List<CartItem> GetCart()
        {
            var cartJson = HttpContext.Session.GetString(CartSessionKey);

            if (string.IsNullOrEmpty(cartJson))
                return new List<CartItem>();

            return JsonSerializer.Deserialize<List<CartItem>>(cartJson)
                   ?? new List<CartItem>();
        }

        private void SaveCart(List<CartItem> cart)
        {
            HttpContext.Session.SetString(
                CartSessionKey,
                JsonSerializer.Serialize(cart)
            );
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(
            int id,
            string? size,
            string? length,
            int quantity = 1)
        {
            string[] allowedSizes =
            {
                "XS", "S", "M", "L", "XL", "XXL"
            };

            string[] allowedLengths =
            {
                "52 inches",
                "54 inches",
                "56 inches",
                "58 inches",
                "60 inches"
            };

            size = size?.Trim();
            length = length?.Trim();

            if (string.IsNullOrWhiteSpace(size) ||
                string.IsNullOrWhiteSpace(length) ||
                !allowedSizes.Contains(size) ||
                !allowedLengths.Contains(length))
            {
                TempData["CartError"] =
                    "Please select a valid size and length.";

                return RedirectToAction(
                    "Details",
                    "ProductDetails",
                    new { id = id }
                );
            }

            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
                return NotFound();

            if (product.StockQuantity <= 0)
            {
                TempData["CartError"] = "This product is out of stock.";

                return RedirectToAction(
                    "Details",
                    "ProductDetails",
                    new { id = id }
                );
            }

            quantity = Math.Max(1, quantity);

            var cart = GetCart();

            var existingItem = cart.FirstOrDefault(x =>
                x.ProductId == id &&
                x.Size == size &&
                x.Length == length
            );

            int currentQuantity = existingItem?.Quantity ?? 0;

            if (currentQuantity + quantity > product.StockQuantity)
            {
                TempData["CartError"] =
                    $"Only {product.StockQuantity} item(s) are available in stock.";

                return RedirectToAction("Index");
            }

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    Price = product.Price,
                    Image = product.Image,
                    Quantity = quantity,
                    Size = size,
                    Length = length
                });
            }

            SaveCart(cart);

            return RedirectToAction("Index");
        }

        public IActionResult Index()
        {
            return View(GetCart());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int id, string size, string length)
        {
            var cart = GetCart();

            cart.RemoveAll(x =>
                x.ProductId == id &&
                x.Size == size &&
                x.Length == length
            );

            SaveCart(cart);

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateQuantity(
            int id,
            string size,
            string length,
            int quantity)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(x =>
                x.ProductId == id &&
                x.Size == size &&
                x.Length == length
            );

            if (item != null)
            {
                var product = await _context.Products
                    .FirstOrDefaultAsync(p => p.ProductId == id);

                if (quantity <= 0)
                {
                    cart.Remove(item);
                }
                else if (product != null)
                {
                    item.Quantity = Math.Min(
                        quantity,
                        product.StockQuantity
                    );

                    if (item.Quantity <= 0)
                        cart.Remove(item);
                }
            }

            SaveCart(cart);

            return RedirectToAction("Index");
        }
    }
}
