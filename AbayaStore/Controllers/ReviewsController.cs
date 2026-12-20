
using AbayaStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace AbayaStore.Controllers
{
    [Authorize(AuthenticationSchemes = "CustomerCookie")]
    [Route("Reviews")]
    public class ReviewsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ReviewsController> _logger;

        public ReviewsController(
            ApplicationDbContext context,
            ILogger<ReviewsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpPost("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            int productId,
            int rating,
            string comment)
        {
            var customerIdValue =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(customerIdValue, out int customerId))
                return Challenge("CustomerCookie");

            if (rating < 1 || rating > 5 ||
                string.IsNullOrWhiteSpace(comment) ||
                comment.Length > 1000)
            {
                TempData["ReviewError"] =
                    "Please enter a valid rating and review.";

                return RedirectToAction(
                    "Details", "Product", new { id = productId });
            }

            var productExists = await _context.Products
                .AnyAsync(p => p.ProductId == productId);

            if (!productExists)
                return NotFound();

            try
            {
                var review = new Review
                {
                    ProductId = productId,
                    CustomerId = customerId,
                    Rating = rating,
                    Comment = comment.Trim(),
                    ReviewDate = DateTime.Now,
                    IsApproved = false
                };

                _context.Reviews.Add(review);
                await _context.SaveChangesAsync();

                TempData["ReviewSuccess"] =
                    "Your review has been submitted and is awaiting approval.";
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex,
                    "Database error while saving review for product {ProductId}",
                    productId);

                TempData["ReviewError"] =
                    "Review could not be saved. Please check the database configuration.";
            }

            return RedirectToAction(
                "Details", "Product", new { id = productId });
        }
    }
}
