using AfyaEats.Data;
using AfyaEats.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace AfyaEats.Controllers
{
    public class MealHistoryController : Controller
    {
        private readonly AfyaEatsContext _context;

        public MealHistoryController(AfyaEatsContext context)
        {
            _context = context;
        }

        // GET: MealHistory
        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Meal History";

            // **User Authentication: Get UserId of logged-in user**
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "User"); // Redirect to login if not authenticated
            }

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                // Handle case where UserId claim is missing or invalid
                // For simplicity, we'll return an error view, but you might want to redirect to an error page or login page
                return View("Error", new ErrorViewModel { RequestId = "MealHistory_UserIdClaimMissing", Message = "User ID claim is missing or invalid." });
            }


            // Fetch meal history for the logged-in user, including related Meal and User data
            var mealHistory = await _context.MealHistories
                .Include(mh => mh.Meal) // Eager load Meal navigation property
                .Include(mh => mh.User) // Eager load User navigation property
                .Where(mh => mh.UserId == userId) // Filter by UserId (for logged-in user)
                .OrderByDescending(mh => mh.DatePrepared) // Order history by date (newest first)
                .ToListAsync();

            return View(mealHistory); // Pass the meal history data to the view
        }

        // GET: MealHistory/Create (Optional - if you want users to manually add to history)
        // You can implement Create, Edit, Delete actions for MealHistory if needed, but for now, just Index for viewing.
    }

    public class ErrorViewModel
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);

        public string? Message { get; set; }
    }
}