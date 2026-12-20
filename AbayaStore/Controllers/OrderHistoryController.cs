
using AbayaStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace AbayaStore.Controllers
{
    [Authorize(AuthenticationSchemes = "CustomerCookie")]
    public class OrderHistoryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrderHistoryController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var customerId = User.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

            if (!int.TryParse(customerId, out int id))
            {
                return RedirectToAction("Login", "CustomerAccount");
            }

            var orders = await _context.Orders
                .Where(o => o.CustomerId == id)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }
    }
}
