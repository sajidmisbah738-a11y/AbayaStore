
using AbayaStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace AbayaStore.Controllers
{
    [Authorize(AuthenticationSchemes = "CustomerCookie")]
    public class CustomerProfileController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordHasher<Customer> _passwordHasher = new();

        public CustomerProfileController(ApplicationDbContext context)
        {
            _context = context;
        }

        private async Task<Customer?> GetCustomer()
        {
            var customerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(customerId, out int id))
                return null;

            return await _context.Customers
                .FirstOrDefaultAsync(c => c.CustomerId == id);
        }

        public async Task<IActionResult> Index()
        {
            var customer = await GetCustomer();

            if (customer == null)
                return NotFound();

            return View(customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(Customer model)
        {
            var customer = await GetCustomer();

            if (customer == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(model.FullName))
            {
                ModelState.AddModelError("FullName", "Name is required.");
                return View("Index", customer);
            }

            customer.FullName = model.FullName;
            customer.PhoneNumber = model.PhoneNumber;
            customer.Address = model.Address;
            customer.City = model.City;
            customer.PostalCode = model.PostalCode;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Profile updated successfully!";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View(new ChangePasswordViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(
            ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var customer = await GetCustomer();

            if (customer == null)
                return NotFound();

            var result = _passwordHasher.VerifyHashedPassword(
                customer,
                customer.PasswordHash,
                model.CurrentPassword
            );

            if (result == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError(
                    "CurrentPassword",
                    "Current password is incorrect."
                );

                return View(model);
            }

            customer.PasswordHash = _passwordHasher.HashPassword(
                customer,
                model.NewPassword
            );

            await _context.SaveChangesAsync();

            TempData["PasswordSuccess"] =
                "Your password has been changed successfully!";

            return RedirectToAction(nameof(Index));
        }
    }
}
