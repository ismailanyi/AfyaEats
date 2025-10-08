using AfyaEats.Data;
using AfyaEats.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace AfyaEats.Controllers
{
    public class MealPlanController : Controller
    {
        private readonly AfyaEatsContext _context;

        public MealPlanController(AfyaEatsContext context)
        {
            _context = context;
        }

        // GET: MealPlan/WeeklyPlan
        public async Task<IActionResult> WeeklyPlan()
        {
            ViewData["Title"] = "Weekly Meal Plan";

            // **Authentication Needed:** In a real app, get UserId of logged-in user
           

            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "User"); // Redirect to login if not authenticated
            }

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return View("Error", new ErrorViewModel { RequestId = "MealPlan_UserIdClaimMissing", Message = "User ID claim is missing or invalid." });
            }


            // Get the current week's start date (Monday of the current week)
            DateTime weekStartDate = DateTime.Now.StartOfWeek(DayOfWeek.Monday);

            // Fetch the user's meal plan for the current week, or create a new one if it doesn't exist
            var mealPlan = await _context.MealPlans
                .Include(mp => mp.PlannedMeals) // Eager load PlannedMeals
                    .ThenInclude(pm => pm.Meal) // Then eager load Meal for each PlannedMeal
                .FirstOrDefaultAsync(mp => mp.UserId == userId && mp.WeekStartDate == weekStartDate);

            if (mealPlan == null)
            {
                // No meal plan for this week, create a new one
                mealPlan = new MealPlan { UserId = userId, WeekStartDate = weekStartDate };
                _context.MealPlans.Add(mealPlan);
                await _context.SaveChangesAsync(); // Save the new MealPlan to get PlanId
            }

            // Structure the data for the view (similar to the hardcoded dictionary)
            var weeklyPlanViewModel = new Dictionary<string, Dictionary<string, PlannedMeal>>();
            string[] daysOfWeek = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };
            string[] mealTypes = { "Breakfast", "Lunch", "Dinner", "Snacks" };

            foreach (var day in daysOfWeek)
            {
                weeklyPlanViewModel[day] = new Dictionary<string, PlannedMeal>();
                foreach (var mealType in mealTypes)
                {
                    var plannedMeal = mealPlan.PlannedMeals
                        .FirstOrDefault(pm => pm.DayOfWeek == day && pm.MealType == mealType);
                    weeklyPlanViewModel[day][mealType] = plannedMeal; // PlannedMeal object, can be null
                }
            }

            return View(weeklyPlanViewModel); // Pass the structured data to the view
        }

        // GET: MealPlan/EditWeeklyPlan
        public async Task<IActionResult> EditWeeklyPlan()
        {
            ViewData["Title"] = "Edit Weekly Meal Plan";

            // Authentication Needed: Get UserId of logged-in user
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "User"); // Redirect to login if not authenticated
            }

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return View("Error", new ErrorViewModel { RequestId = "MealPlan_UserIdClaimMissing", Message = "User ID claim is missing or invalid." });
            }

            // Get the current week's start date
            DateTime weekStartDate = DateTime.Now.StartOfWeek(DayOfWeek.Monday);

            // Fetch the user's meal plan for the current week (or create a new one) - similar to WeeklyPlan action
            var mealPlan = await _context.MealPlans
                .Include(mp => mp.PlannedMeals)
                    .ThenInclude(pm => pm.Meal)
                .FirstOrDefaultAsync(mp => mp.UserId == userId && mp.WeekStartDate == weekStartDate);

            if (mealPlan == null)
            {
                mealPlan = new MealPlan { UserId = userId, WeekStartDate = weekStartDate };
                _context.MealPlans.Add(mealPlan);
                await _context.SaveChangesAsync();
            }

            // Structure the data for the view (same as WeeklyPlan action)
            var weeklyPlanViewModel = new Dictionary<string, Dictionary<string, PlannedMeal>>();
            string[] daysOfWeek = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };
            string[] mealTypes = { "Breakfast", "Lunch", "Dinner", "Snacks" };

            foreach (var day in daysOfWeek)
            {
                weeklyPlanViewModel[day] = new Dictionary<string, PlannedMeal>();
                foreach (var mealType in mealTypes)
                {
                    var plannedMeal = mealPlan.PlannedMeals
                        .FirstOrDefault(pm => pm.DayOfWeek == day && pm.MealType == mealType);
                    weeklyPlanViewModel[day][mealType] = plannedMeal;
                }
            }

            return View(weeklyPlanViewModel); // Return the same ViewModel as WeeklyPlan
        }


        // POST: MealPlan/UpdateWeeklyPlan
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateWeeklyPlan(Dictionary<string, Dictionary<string, int?>> plannedMeals) // Model binding from form data
        {
            if (ModelState.IsValid)
            {
                // Authentication Needed: Get UserId of logged-in user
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
                    return View("Error", new ErrorViewModel { RequestId = "MealPlan_UpdateWeeklyPlan_UserIdClaimMissing", Message = "User ID claim is missing or invalid." });
                }

                // Get the current week's start date
                DateTime weekStartDate = DateTime.Now.StartOfWeek(DayOfWeek.Monday);

                // Fetch the user's meal plan for the current week
                var mealPlan = await _context.MealPlans
                    .Include(mp => mp.PlannedMeals)
                    .FirstOrDefaultAsync(mp => mp.UserId == userId && mp.WeekStartDate == weekStartDate);

                if (mealPlan == null)
                {
                    // This should not happen in normal flow, but handle just in case
                    return NotFound("Meal plan not found."); // Or redirect to create a plan
                }

                string[] daysOfWeek = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };
                string[] mealTypes = { "Breakfast", "Lunch", "Dinner", "Snacks" };

                // Update or create PlannedMeals based on form data
                foreach (var day in daysOfWeek)
                {
                    foreach (var mealType in mealTypes)
                    {
                        string formKey = $"PlannedMeals[{day}-{mealType}]"; // Match the name attribute in EditWeeklyPlan.cshtml
                        int? selectedMealId = plannedMeals.GetValueOrDefault(day, new Dictionary<string, int?>()).GetValueOrDefault(mealType); // Get selected MealId from form data

                        var existingPlannedMeal = mealPlan.PlannedMeals.FirstOrDefault(pm => pm.DayOfWeek == day && pm.MealType == mealType);

                        if (selectedMealId.HasValue && selectedMealId > 0)
                        {
                            // User selected a meal
                            var selectedMeal = await _context.Meals.FindAsync(selectedMealId.Value);
                            if (selectedMeal != null)
                            {
                                if (existingPlannedMeal == null)
                                {
                                    // Create new PlannedMeal if it doesn't exist
                                    existingPlannedMeal = new PlannedMeal
                                    {
                                        PlanId = mealPlan.PlanId,
                                        DayOfWeek = day,
                                        MealType = mealType,
                                        MealId = selectedMealId.Value
                                    };
                                    _context.PlannedMeals.Add(existingPlannedMeal);
                                }
                                else
                                {
                                    // Update existing PlannedMeal
                                    existingPlannedMeal.MealId = selectedMealId.Value;
                                }
                            }
                        }
                        else
                        {
                            // User selected "No Meal" (empty dropdown value) - remove PlannedMeal if it exists
                            if (existingPlannedMeal != null)
                            {
                                _context.PlannedMeals.Remove(existingPlannedMeal);
                            }
                        }
                    }
                }

                await _context.SaveChangesAsync(); // Save all changes to PlannedMeals

                return RedirectToAction(nameof(WeeklyPlan)); // Redirect back to WeeklyPlan view to display updated plan
            }

            // If ModelState is not valid, redisplay the edit form with errors (not fully implemented in this basic example)
            return View("EditWeeklyPlan", plannedMeals); // You might need to repopulate the ViewModel here in a real app
        }

    }

    // Helper extension method to get the start of the week (Monday)
    public static class DateTimeExtensions
    {
        public static DateTime StartOfWeek(this DateTime dt, DayOfWeek startOfWeek)
        {
            int diff = (dt.DayOfWeek - startOfWeek + 7) % 7;
            return dt.AddDays(-1 * diff).Date;
        }
    }
}