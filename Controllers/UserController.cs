using AfyaEats.Data;
using AfyaEats.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using System;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace AfyaEats.Controllers
{
    public class UserController : Controller
    {
        private readonly AfyaEatsContext _context;

        public UserController(AfyaEatsContext context)
        {
            _context = context;
        }

        // Helper class for password hashing using KeyDerivation.Pbkdf2
        public static class PasswordHasherCustom
        {
            public static string HashPassword(string password, byte[] salt = null)
            {
                if (salt == null)
                {
                    salt = new byte[128 / 8];
                    using var rngCsp = new RNGCryptoServiceProvider();
                    rngCsp.GetBytes(salt);
                }

                byte[] hashBytes = KeyDerivation.Pbkdf2(
                    password: password,
                    salt: salt,
                    prf: KeyDerivationPrf.HMACSHA512,
                    iterationCount: 10000,
                    numBytesRequested: 256 / 8);

                byte[] saltAndHash = new byte[salt.Length + hashBytes.Length];
                Buffer.BlockCopy(salt, 0, saltAndHash, 0, salt.Length);
                Buffer.BlockCopy(hashBytes, 0, saltAndHash, salt.Length, hashBytes.Length);
                return Convert.ToBase64String(saltAndHash);
            }

            public static bool VerifyPassword(string enteredPassword, string storedSaltAndHashBase64)
            {
                byte[] saltAndHashBytes = Convert.FromBase64String(storedSaltAndHashBase64);
                int saltLengthBytes = 128 / 8;

                byte[] saltBytes = new byte[saltLengthBytes];
                byte[] hashBytesStored = new byte[saltAndHashBytes.Length - saltLengthBytes];

                Buffer.BlockCopy(saltAndHashBytes, 0, saltBytes, 0, saltLengthBytes);
                Buffer.BlockCopy(saltAndHashBytes, saltLengthBytes, hashBytesStored, 0, hashBytesStored.Length);

                byte[] hashBytesEntered = KeyDerivation.Pbkdf2(
                    password: enteredPassword,
                    salt: saltBytes,
                    prf: KeyDerivationPrf.HMACSHA512,
                    iterationCount: 10000,
                    numBytesRequested: hashBytesStored.Length);

                return CryptographicOperations.FixedTimeEquals(hashBytesStored, hashBytesEntered);
            }
        }

        public IActionResult Register() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register([Bind("Username,FirstName,LastName,Email,PasswordHash")] User user)
        {
            if (ModelState.IsValid)
            {
                byte[] salt = new byte[16]; // 128 bits
                using (var rngCsp = new RNGCryptoServiceProvider())
                {
                    rngCsp.GetBytes(salt);
                }

                user.PasswordHash = PasswordHasherCustom.HashPassword(user.PasswordHash, salt);
                _context.Add(user);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Login));
            }
            return View(user);
        }

        public IActionResult Login() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ViewBag.ErrorMessage = "Username and password are required.";
                return View();
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null)
            {
                ViewBag.ErrorMessage = "Invalid username or password.";
                return View();
            }

            if (PasswordHasherCustom.VerifyPassword(password, user.PasswordHash))
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                    new Claim(ClaimTypes.Name, user.Username)
                };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.ErrorMessage = "Invalid username or password.";
                return View();
            }
        }

        public async Task <IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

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
                    return View();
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
    }
}