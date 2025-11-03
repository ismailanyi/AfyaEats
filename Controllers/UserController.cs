// File: Controllers/UserController.cs
// Purpose: Fully updated to use ViewModels for registration and login,
// which fixes model state validation issues and makes the code cleaner.

using AfyaEats.Data;
using AfyaEats.Models;
using AfyaEats.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Collections.Generic;
using System;
using System.Linq;

namespace AfyaEats.Controllers
{
    public class UserController : Controller
    {
        private readonly AfyaEatsContext _context;
        private readonly IEmailSender _emailSender;


        public UserController(AfyaEatsContext context, IEmailSender emailSender)
        {
            _context = context;
            _emailSender = emailSender;
        }

        // GET: User/Register
        public IActionResult Register()
        {
            return View();
        }

        // POST: User/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Check if username or email already exists to prevent duplicates
                if (await _context.Users.AnyAsync(u => u.Username == model.Username))
                {
                    ModelState.AddModelError("Username", "Username is already taken.");
                    return View(model);
                }
                if (await _context.Users.AnyAsync(u => u.Email == model.Email))
                {
                    ModelState.AddModelError("Email", "An account with this email already exists.");
                    return View(model);
                }

                // Create a new User entity from the view model
                var user = new User
                {
                    Username = model.Username,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Email = model.Email,
                    // Hash the password from the view model
                    PasswordHash = PasswordHasherCustom.HashPassword(model.Password),
                    CreatedAt = DateTime.Now
                };

                _context.Add(user);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Login));
            }

            // If ModelState is not valid, return the view with the entered data and validation errors
            return View(model);
        }

        // GET: User/Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: User/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == model.Username);

                // Check if user exists and if the provided password is correct
                if (user != null && PasswordHasherCustom.VerifyPassword(model.Password, user.PasswordHash))
                {
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                        new Claim(ClaimTypes.Name, user.Username)
                        // You can add more claims here, such as roles
                    };

                    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(claimsIdentity));

                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    // Use ModelState to show a generic error message if login fails
                    ModelState.AddModelError(string.Empty, "Invalid username or password.");
                    return View(model);
                }
            }

            // If model state is invalid, return the view to show validation errors
            return View(model);
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        // --- Other methods (EditProfile, etc.) remain below ---
        // (No changes needed for the rest of your controller methods based on your problem description)

        public async Task<IActionResult> EditProfile()
        {
            ViewData["Title"] = "Edit Profile";
            if (!User.Identity.IsAuthenticated) return RedirectToAction("Login", "User");

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim?.Value, out int userId))
                return View("Error", new ErrorViewModel { RequestId = "EditProfile_UserIdClaimMissing", Message = "User ID claim is missing or invalid." });

            var user = await _context.Users.FindAsync(userId);
            return user == null ? NotFound() : View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile([Bind("UserId,FirstName,LastName,Email")] User user)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(user);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(EditProfileConfirmation));
                }
                catch (DbUpdateConcurrencyException)
                {
                    return UserExists(user.UserId) ? View(user) : NotFound();
                }
            }
            return View(user);
        }

        public IActionResult EditProfileConfirmation()
        {
            ViewData["Title"] = "Profile Updated";
            return View();
        }

        public async Task<IActionResult> DietaryPreferences()
        {
            ViewData["Title"] = "Dietary Preferences";
            if (!User.Identity.IsAuthenticated) return RedirectToAction("Login", "User");

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim?.Value, out int userId))
                return View("Error", new ErrorViewModel { RequestId = "DietaryPreferences_UserIdClaimMissing", Message = "User ID claim is missing or invalid." });

            var preferences = await _context.DietaryPreferences.FirstOrDefaultAsync(dp => dp.UserId == userId);
            return View(preferences ?? new DietaryPreference { UserId = userId }); // Return existing preferences or a new empty one
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DietaryPreferences([Bind("PreferenceId,UserId,IsVegetarian,IsVegan,IsGlutenFree,IsLactoseFree,IsNutFree,HasShellfishAllergy,OtherRestrictions")] DietaryPreference dietaryPreference)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(dietaryPreference);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(DietaryPreferencesConfirmation));
                }
                catch (DbUpdateConcurrencyException)
                {
                    return DietaryPreferenceExists(dietaryPreference.PreferenceId) ? View(dietaryPreference) : NotFound();
                }
            }
            return View(dietaryPreference);
        }

        public IActionResult DietaryPreferencesConfirmation()
        {
            ViewData["Title"] = "Dietary Preferences Updated";
            return View();
        }

        private bool UserExists(int id) => _context.Users.Any(e => e.UserId == id);
        private bool DietaryPreferenceExists(int id) => _context.DietaryPreferences.Any(e => e.PreferenceId == id);


        public IActionResult AdminLogin()
        {
            ViewData["Title"] = "Admin Login";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdminLogin(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ViewBag.ErrorMessage = "Username and password are required.";
                return View();
            }

            var user = await _context.Users
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.Username == username);

            if (user == null)
            {
                ViewBag.ErrorMessage = "Invalid username or password.";
                return View();
            }

            if (PasswordHasherCustom.VerifyPassword(password, user.PasswordHash))
            {
                bool isAdmin = user.UserRoles.Any(ur => ur.Role.RoleName == "Admin");

                if (isAdmin)
                {
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                        new Claim(ClaimTypes.Name, user.Username),
                        new Claim(ClaimTypes.Role, "Admin")
                    };

                    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var principal = new ClaimsPrincipal(identity);

                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
                    return RedirectToAction("Index", "Admin", new { area = "Admin" });
                }
                else
                {
                    ViewBag.ErrorMessage = "You are not authorized to access the Admin Panel.";
                    return   View();
                }
            }
            else
            {
                ViewBag.ErrorMessage = "Invalid username or password.";
                return View();
            }
        }

        public IActionResult AccessDenied()
        {
            ViewData["Title"] = "Access Denied";
            return View();
        }

        // GET: User/ForgotPassword
        public IActionResult ForgotPassword()
        {
            return View();
        }

        // POST: User/ForgotPassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _context.Users.SingleOrDefaultAsync(u => u.Email == model.Email);
                if (user != null)
                {
                    var token = Guid.NewGuid().ToString();
                    user.ResetToken = token;
                    user.ResetTokenExpiration = DateTime.UtcNow.AddHours(1);
                    await _context.SaveChangesAsync();

                    var passwordResetLink = Url.Action("ResetPassword", "User", new { email = user.Email, token }, Request.Scheme);

                    await _emailSender.SendEmailAsync(model.Email, "Reset Password", $"Please reset your password by clicking here: <a href='{passwordResetLink}'>link</a>");
                }

                return RedirectToAction("ForgotPasswordConfirmation");
            }

            return View(model);
        }

        public IActionResult ForgotPasswordConfirmation()
        {
            return View();
        }

        // GET: User/ResetPassword
        public IActionResult ResetPassword(string token, string email)
        {
            if (token == null || email == null)
            {
                ModelState.AddModelError("", "Invalid password reset token.");
            }
            var model = new ResetPasswordViewModel { Token = token, Email = email };
            return View(model);
        }

        // POST: User/ResetPassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _context.Users.SingleOrDefaultAsync(u => u.Email == model.Email);
                if (user != null && user.ResetToken == model.Token && user.ResetTokenExpiration > DateTime.UtcNow)
                {
                    // Hash the new password
                    user.PasswordHash = PasswordHasherCustom.HashPassword(model.Password);
                    user.ResetToken = null;
                    user.ResetTokenExpiration = null;
                    await _context.SaveChangesAsync();
                    return RedirectToAction("Login");
                }
                ModelState.AddModelError("", "Invalid password reset token.");
            }
            return View(model);
        }
    }
}