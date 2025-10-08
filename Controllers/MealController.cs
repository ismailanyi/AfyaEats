using AfyaEats.Data;
using AfyaEats.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace AfyaEats.Controllers
{
    public class MealController : Controller
    {
        private readonly AfyaEatsContext _context;

        public MealController(AfyaEatsContext context)
        {
            _context = context;
        }

        // GET: Meal
        public async Task<IActionResult> Index()
        {
            var afyaEatsContext = _context.Meals.Include(m => m.MealCategory).Include(m => m.User);
            return View(await afyaEatsContext.ToListAsync());
        }

        // GET: Meal/Category/{categoryName}
        public async Task<IActionResult> Category(string categoryName)
        {
            if (string.IsNullOrEmpty(categoryName))
            {
                return RedirectToAction("Index"); // Or handle error appropriately
            }

            var category = await _context.MealCategories.FirstOrDefaultAsync(c => c.CategoryName == categoryName);
            if (category == null)
            {
                return NotFound($"Category '{categoryName}' not found."); // Or handle error
            }

            var meals = await _context.Meals
                .Include(m => m.MealCategory)
                .Include(m => m.User)
                .Where(m => m.CategoryId == category.CategoryId)
                .ToListAsync();

            ViewData["CategoryName"] = categoryName; // Pass category name to the view
            return View("CategoryIndex", meals); // Use a separate view for category listings
        }


        // GET: Meal/Create
        public IActionResult Create()
        {
            ViewData["CategoryId"] = _context.MealCategories.ToList();

            // **User Authentication: Get UserId of logged-in user**
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "User"); // Redirect to login if not authenticated
            }

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return View("Error", new ErrorViewModel { RequestId = "MealCreate_UserIdClaimMissing", Message = "User ID claim is missing or invalid." });
            }

            // Now you can use 'userId' if needed for meal creation (e.g., to associate the meal with the user)
            ViewBag.UserId = userId; // Set ViewBag.UserId to the logged-in user's ID
            return View();
        }

        // POST: Meal/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MealId,UserId,MealName,Description,Instructions,CategoryId")] Meal meal)
        {
            if (ModelState.IsValid)
            {
                _context.Add(meal);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = _context.MealCategories.ToList();
            return View(meal);
        }

        

        // GET: Meal/Search
        public IActionResult Search(string searchString)
        {
            var meals = from m in _context.Meals select m;

            if (!string.IsNullOrEmpty(searchString))
            {
                meals = meals.Where(s => s.MealName.Contains(searchString) || s.Description.Contains(searchString) || s.Instructions.Contains(searchString));
            }

            return View("Index", meals.Include(m => m.MealCategory).Include(m => m.User).ToList());
        }

        // GET: Meal/LunchIdeas (Placeholder)
        public async Task<IActionResult> LunchIdeas()
        {
            ViewData["Title"] = "Lunch Ideas";

            // Fetch meals categorized as "Lunch" from the database
            var lunchMeals = await _context.Meals
                .Include(m => m.MealCategory) // Include category for display
                .Include(m => m.User)        // Include user (creator) for display
                .Where(m => m.MealCategory.CategoryName == "Lunch") // Filter by category name "Lunch"
                .ToListAsync();

            return View(lunchMeals); // Pass the list of lunch meals to the view
        }

        // GET: Meal/Suggestions (Placeholder)
        public async Task<IActionResult> Suggestions()
        {
            ViewData["Title"] = "Meal Suggestions";

            // **Authentication Needed:** Get UserId of logged-in user
            int userId = 2; // **Placeholder - Replace with actual logged-in user ID**

            // Fetch the user's dietary preferences from the database
            var userPreferences = await _context.DietaryPreferences
                .FirstOrDefaultAsync(dp => dp.UserId == userId);

            if (userPreferences == null)
            {
                // If no preferences found for the user, return all meals as suggestions (or handle differently)
                var allMeals = await _context.Meals
                    .Include(m => m.MealCategory)
                    .Include(m => m.User)
                    .ToListAsync();
                return View(allMeals); // Suggest all meals if no preferences
            }

            // Query meals based on user preferences
            IQueryable<Meal> suggestedMealsQuery = _context.Meals
                .Include(m => m.MealCategory)
                .Include(m => m.User);

            if (userPreferences.IsVegetarian)
            {
                suggestedMealsQuery = suggestedMealsQuery.Where(m => m.MealCategory.CategoryName != "Meat"); // Example: Assuming "Meat" category for non-veg meals
            }
            if (userPreferences.IsVegan)
            {
                suggestedMealsQuery = suggestedMealsQuery.Where(m => !m.Description.Contains("dairy") && !m.Description.Contains("egg")); // Basic example - improve with ingredient-based filtering
            }
            if (userPreferences.IsGlutenFree)
            {
                suggestedMealsQuery = suggestedMealsQuery.Where(m => !m.MealName.Contains("Gluten")); // Very basic example - improve with ingredient/category-based filtering
            }
            // Add more filtering conditions based on other dietary preferences (IsLactoseFree, IsNutFree, HasShellfishAllergy, etc.)
            // ...

            var suggestedMeals = await suggestedMealsQuery.ToListAsync();

            return View(suggestedMeals); // Pass the list of suggested meals to the view
        }
    }
}