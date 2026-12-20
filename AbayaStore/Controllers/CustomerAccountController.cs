
using AbayaStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace AbayaStore.Controllers
{
    public class CustomerAccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordHasher<Customer> _passwordHasher;

        public CustomerAccountController(ApplicationDbContext context)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<Customer>();
        }

        [HttpGet]
        public IActionResult Register(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(
            string FullName,
            string Email,
            string Password,
            string ConfirmPassword,
            string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;

            if (string.IsNullOrWhiteSpace(FullName) ||
                string.IsNullOrWhiteSpace(Email) ||
                string.IsNullOrWhiteSpace(Password))
            {
                ModelState.AddModelError("", "Please fill all required fields.");
                return View();
            }

            if (Password != ConfirmPassword)
            {
                ModelState.AddModelError("", "Passwords do not match.");
                return View();
            }

            bool emailExists = await _context.Customers
                .AnyAsync(c => c.Email.ToLower() == Email.ToLower());

            if (emailExists)
            {
                ModelState.AddModelError("",
                    "This email is already registered. Please login.");
                return View();
            }

            var customer = new Customer
            {
                FullName = FullName.Trim(),
                Email = Email.Trim()
            };

            customer.PasswordHash =
                _passwordHasher.HashPassword(customer, Password);

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Account created successfully. Please login.";

            return RedirectToAction("Login",
                new { returnUrl = returnUrl });
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            string Email,
            string Password,
            string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;

            var customer = await _context.Customers
                .FirstOrDefaultAsync(c =>
                    c.Email.ToLower() == Email.Trim().ToLower());

            if (customer == null)
            {
                ModelState.AddModelError("",
                    "Invalid email or password.");
                return View();
            }

            var result = _passwordHasher.VerifyHashedPassword(
                customer,
                customer.PasswordHash,
                Password);

            if (result == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("",
                    "Invalid email or password.");
                return View();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier,
                    customer.CustomerId.ToString()),

                new Claim(ClaimTypes.Name, customer.FullName),

                new Claim(ClaimTypes.Email, customer.Email)
            };

            var identity = new ClaimsIdentity(
                claims, "CustomerCookie");

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                "CustomerCookie",
                principal);

            if (!string.IsNullOrEmpty(returnUrl) &&
                Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("CustomerCookie");

            return RedirectToAction("Index", "Home");
        }
    }
}
