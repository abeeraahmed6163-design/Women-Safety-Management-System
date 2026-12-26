
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Security.Claims;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

using WomenSafetyWeb.Data;
using WomenSafetyWeb.Models;
using WomenSafetyWeb.Services;

namespace WomenSafetyWeb.Controllers
{
    public class AuthController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly EmailService _emailService;
        private readonly PasswordHasher<User> _passwordHasher = new();

        public AuthController(
            ApplicationDbContext context,
            EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        public IActionResult Index()
        {
            return View();
        }

        // REGISTRATION PAGE
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
       // CREATE ACCOUNT (NO EMAIL VERIFICATION HERE)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            string email = model.Email.Trim().ToLowerInvariant();

            if (await _context.Users.AnyAsync(u => u.Email == email))
            {
                ModelState.AddModelError(
                    "Email",
                    "An account with this email already exists.");

                return View(model);
            }

            bool secondContactStarted =
                !string.IsNullOrWhiteSpace(model.EmergencyContact2Name) ||
                !string.IsNullOrWhiteSpace(model.EmergencyContact2Phone);

            if (secondContactStarted &&
                (string.IsNullOrWhiteSpace(model.EmergencyContact2Name) ||
                 string.IsNullOrWhiteSpace(model.EmergencyContact2Phone)))
            {
                ModelState.AddModelError(
                    "",
                    "Please provide both the name and phone number for your second emergency contact.");

                return View(model);
            }

            using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var user = new User
                {
                    FullName = model.FullName.Trim(),
                    Email = email,
                    PhoneNumber = model.PhoneNumber.Trim(),
                    Address = model.Address?.Trim(),
                    IsEmailVerified = false
                };

                user.PasswordHash =
                    _passwordHasher.HashPassword(user, model.Password);

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                _context.EmergencyContacts.Add(new EmergencyContact
                {
                    UserId = user.UserId,
                    ContactName = model.EmergencyContact1Name.Trim(),
                    Relationship = model.EmergencyContact1Relationship?.Trim(),
                    PhoneNumber = model.EmergencyContact1Phone.Trim()
                });

                if (secondContactStarted)
                {
                    _context.EmergencyContacts.Add(new EmergencyContact
                    {
                        UserId = user.UserId,
                        ContactName = model.EmergencyContact2Name!.Trim(),
                        Relationship = model.EmergencyContact2Relationship?.Trim(),
                        PhoneNumber = model.EmergencyContact2Phone!.Trim()
                    });
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["SuccessMessage"] =
                    "Your account has been created successfully. Please log in.";

                return RedirectToAction("Login");
            }
            catch
            {
                await transaction.RollbackAsync();

                ModelState.AddModelError(
                    "",
                    "Account creation failed. Please try again.");

                return View(model);
            }
        }

        // LOGIN PAGE
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // CHECK PASSWORD AND SEND LOGIN VERIFICATION
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            string email,
            string password,
            string verificationMethod)
        {
            email = email?.Trim().ToLowerInvariant() ?? "";

            if (verificationMethod != "OTP" &&
                verificationMethod != "Link")
            {
                ViewBag.ErrorMessage =
                    "Choose a valid verification method.";

                return View();
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email);

            if (user == null)
            {
                ViewBag.ErrorMessage = "Invalid email or password.";
                return View();
            }

            var passwordResult =
                _passwordHasher.VerifyHashedPassword(
                    user,
                    user.PasswordHash,
                    password ?? "");

            if (passwordResult == PasswordVerificationResult.Failed)
            {
                ViewBag.ErrorMessage = "Invalid email or password.";
                return View();
            }

            if (user.IsBlocked)
            {
                ViewBag.ErrorMessage =
                    "This account has been blocked. Please contact support.";
                return View();
            }

            if (!_emailService.IsConfigured)
            {
                ViewBag.ErrorMessage =
                    "Email delivery is not configured. Set the EmailSettings SMTP values before requesting a verification code.";

                return View();
            }

            string? otp = null;
            string? token = null;

            var verification = new EmailVerification
            {
                UserId = user.UserId,
                Method = verificationMethod,
                Purpose = "Login",
                ExpiresAt = DateTime.UtcNow.AddMinutes(
                    verificationMethod == "OTP" ? 5 : 15),
                IsUsed = false,
                CreatedAt = DateTime.UtcNow
            };

            if (verificationMethod == "OTP")
            {
                otp = RandomNumberGenerator.GetInt32(0, 1000000)
                    .ToString("D6");

                verification.OTPHash = HashValue(otp);
            }
            else
            {
                token = Convert.ToHexString(
                    RandomNumberGenerator.GetBytes(32));

                verification.TokenHash = HashValue(token);
            }

            _context.EmailVerifications.Add(verification);
            await _context.SaveChangesAsync();

            string message;

            if (verificationMethod == "OTP")
            {
                message = $@"
                    <h2>SafeHer Login Verification</h2>
                    <p>Your login verification code is:</p>
                    <h1>{otp}</h1>
                    <p>This code expires in 5 minutes.</p>";
            }
            else
            {
                string url = Url.Action(
                    "VerifyLoginLinkPage",
                    "Auth",
                    new { userId = user.UserId, token },
                    Request.Scheme)!;

                message = $@"
                    <h2>SafeHer Login Verification</h2>
                    <p>
                        <a href='{HtmlEncoder.Default.Encode(url)}'>
                            Confirm your login
                        </a>
                    </p>
                    <p>This link expires in 15 minutes.</p>";
            }

            try
            {
                await _emailService.SendEmailAsync(
                    user.Email,
                    "SafeHer Login Verification",
                    message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("EMAIL SENDING ERROR:");
                Console.WriteLine(ex.ToString());

                verification.IsUsed = true;
                await _context.SaveChangesAsync();

                ViewBag.ErrorMessage =
                    "The verification email could not be sent. Check the SMTP settings and application logs, then try again.";

                return View();
            }

            // REDIRECT BASED ON SELECTED METHOD
            if (verificationMethod == "OTP")
            {
                return RedirectToAction(
                    "VerifyLogin",
                    new
                    {
                        verificationId = verification.VerificationId
                    });
            }

            return RedirectToAction(
                "VerifyLoginLinkPage",
                new
                {
                    userId = user.UserId,
                    token = token
                });
        }

        // LOGIN OTP PAGE
        [HttpGet]
        public IActionResult VerifyLogin(int verificationId)
        {
            ViewBag.VerificationId = verificationId;
            return View();
        }

        // VERIFY LOGIN OTP
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyLogin(
            int verificationId,
            string otp)
        {
            var verification = await _context.EmailVerifications
                .Include(v => v.User)
                .FirstOrDefaultAsync(v =>
                    v.VerificationId == verificationId &&
                    v.Purpose == "Login" &&
                    v.Method == "OTP" &&
                    !v.IsUsed);

            if (verification?.User == null ||
                verification.ExpiresAt <= DateTime.UtcNow ||
                string.IsNullOrWhiteSpace(otp) ||
                verification.OTPHash != HashValue(otp.Trim()))
            {
                ViewBag.ErrorMessage =
                    "The verification code is invalid or expired.";

                ViewBag.VerificationId = verificationId;
                return View();
            }

            verification.IsUsed = true;
            verification.User.IsEmailVerified = true;

            await _context.SaveChangesAsync();

            await SignInUserAsync(verification.User);

            return RedirectAfterLogin(verification.User);
        }

        // LOGIN EMAIL LINK CONFIRMATION PAGE
        [HttpGet]
        public IActionResult VerifyLoginLinkPage(
            int userId,
            string token)
        {
            ViewBag.UserId = userId;
            ViewBag.Token = token;

            return View("VerifyLoginLink");
        }

        // CONFIRM LOGIN EMAIL LINK
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyLoginLink(
            int userId,
            string token)
        {
            var verification = await _context.EmailVerifications
                .Include(v => v.User)
                .FirstOrDefaultAsync(v =>
                    v.UserId == userId &&
                    v.Purpose == "Login" &&
                    v.Method == "Link" &&
                    v.TokenHash == HashValue(token ?? "") &&
                    !v.IsUsed);

            if (verification?.User == null ||
                verification.ExpiresAt <= DateTime.UtcNow)
            {
                return Content(
                    "This login link is invalid or expired.");
            }

            verification.IsUsed = true;
            verification.User.IsEmailVerified = true;

            await _context.SaveChangesAsync();

            await SignInUserAsync(verification.User);

            return RedirectAfterLogin(verification.User);
        }

        // SIGN IN USER
        private async Task SignInUserAsync(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    user.UserId.ToString()),

                new Claim(
                    ClaimTypes.Name,
                    user.FullName),

                new Claim(
                    ClaimTypes.Email,
                    user.Email)
            };

            if (!string.IsNullOrWhiteSpace(user.Role))
            {
                claims.Add(new Claim(ClaimTypes.Role, user.Role));
            }

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal);
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction(nameof(Login));
        }

        // ROLE SELECTION PAGE
        public IActionResult ChooseRole()
        {
            return RedirectToAction("Index", "SafetySeeker");
        }

        private IActionResult RedirectAfterLogin(User user)
        {
            return string.Equals(
                user.Role,
                "Admin",
                StringComparison.OrdinalIgnoreCase)
                ? RedirectToAction("Index", "Admin")
                : RedirectToAction("Index", "SafetySeeker");
        }

        // HASH OTP AND TOKEN
        private static string HashValue(string value)
        {
            byte[] hash = SHA256.HashData(
                Encoding.UTF8.GetBytes(value));

            return Convert.ToHexString(hash);
        }
    }
}
