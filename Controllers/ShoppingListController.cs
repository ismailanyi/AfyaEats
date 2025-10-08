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
    public class ShoppingListController : Controller
    {
        private readonly AfyaEatsContext _context;

        public ShoppingListController(AfyaEatsContext context)
        {
            _context = context;
        }

        // GET: ShoppingList
        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Shopping List";

            // **User Authentication:** Get UserId of logged-in user
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "User");
            }

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return View("Error", new ErrorViewModel { RequestId = "ShoppingList_Index_UserIdClaimMissing", Message = "User ID claim is missing or invalid." });
            }

            // Fetch the user's shopping list, or create a new one if it doesn't exist
            var shoppingList = await GetOrCreateShoppingList(userId);

            // Load ShoppingListItems along with Ingredients
            await _context.Entry(shoppingList)
                .Collection(sl => sl.ShoppingListItems)
                .LoadAsync();

            foreach (var item in shoppingList.ShoppingListItems)
            {
                await _context.Entry(item)
                    .Reference(si => si.Ingredient)
                    .LoadAsync();
            }

            return View(shoppingList);
        }

        // GET: ShoppingList/AddItems
        public IActionResult AddItems()
        {
            ViewData["Title"] = "Add Items to Shopping List";
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "User");
            }
            return View();
        }

        // POST: ShoppingList/AddItems
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddItems(string ingredientName, decimal quantity)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "User");
            }

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return View("Error", new ErrorViewModel { RequestId = "ShoppingList_AddItems_UserIdClaimMissing", Message = "User ID claim is missing or invalid." });
            }

            var shoppingList = await GetOrCreateShoppingList(userId);

            if (string.IsNullOrWhiteSpace(ingredientName) || quantity <= 0)
            {
                ViewBag.ErrorMessage = "Ingredient name and quantity are required.";
                return View();
            }

            // Check if ingredient already exists, if not, add it
            var ingredient = await _context.Ingredients.FirstOrDefaultAsync(i => i.IngredientName == ingredientName);
            if (ingredient == null)
            {
                ingredient = new Ingredient
                {
                    IngredientName = ingredientName,
                    Category = "General",
                    UnitMeasure = "units"
                }; 
                _context.Ingredients.Add(ingredient);
                await _context.SaveChangesAsync();
                // Save new ingredient
            }

            // Add item to shopping list
            var shoppingListItem = new ShoppingListItem
            {
                ListId = shoppingList.ListId,
                IngredientId = ingredient.IngredientId,
                Quantity = quantity
            };
            _context.ShoppingListItems.Add(shoppingListItem);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index)); // Redirect back to shopping list view
        }

        // GET: ShoppingList/RemoveItems
        public async Task<IActionResult> RemoveItems()
        {
            ViewData["Title"] = "Remove Items from Shopping List";

            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "User");
            }

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return View("Error", new ErrorViewModel { RequestId = "ShoppingList_RemoveItems_UserIdClaimMissing", Message = "User ID claim is missing or invalid." });
            }
            var shoppingList = await GetOrCreateShoppingList(userId);

            await _context.Entry(shoppingList)
               .Collection(sl => sl.ShoppingListItems)
               .LoadAsync();

            foreach (var item in shoppingList.ShoppingListItems)
            {
                await _context.Entry(item)
                    .Reference(si => si.Ingredient)
                    .LoadAsync();
            }

            return View(shoppingList);
        }

        // POST: ShoppingList/RemoveItems
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveItems(int itemId)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "User");
            }

            var itemToRemove = await _context.ShoppingListItems.FindAsync(itemId);
            if (itemToRemove == null)
            {
                return NotFound();
            }

            _context.ShoppingListItems.Remove(itemToRemove);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        // GET: ShoppingList/CheckOffItems
        public async Task<IActionResult> CheckOffItems()
        {
            ViewData["Title"] = "Check Off Items in Shopping List";

            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "User");
            }

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return View("Error", new ErrorViewModel { RequestId = "ShoppingList_CheckOffItems_UserIdClaimMissing", Message = "User ID claim is missing or invalid." });
            }
            var shoppingList = await GetOrCreateShoppingList(userId);

            await _context.Entry(shoppingList)
               .Collection(sl => sl.ShoppingListItems)
               .LoadAsync();

            foreach (var item in shoppingList.ShoppingListItems)
            {
                await _context.Entry(item)
                    .Reference(si => si.Ingredient)
                    .LoadAsync();
            }
            return View(shoppingList);
        }


        // POST: ShoppingList/CheckOffItems
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CheckOffItems(List<int> itemIds)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "User");
            }

            if (itemIds != null && itemIds.Any())
            {
                foreach (var itemId in itemIds)
                {
                    var item = await _context.ShoppingListItems.FindAsync(itemId);
                    if (item != null)
                    {
                        item.IsPurchased = true;
                    }
                }
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }


        private async Task<ShoppingList> GetOrCreateShoppingList(int userId)
        {
            var shoppingList = await _context.ShoppingLists
                .FirstOrDefaultAsync(sl => sl.UserId == userId);

            if (shoppingList == null)
            {
                shoppingList = new ShoppingList { UserId = userId };
                _context.ShoppingLists.Add(shoppingList);
                await _context.SaveChangesAsync();
            }
            return shoppingList;
        }
    }
}