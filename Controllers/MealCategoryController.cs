using AfyaEats.Data;
using AfyaEats.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace AfyaEats.Controllers
{
    public class MealCategoryController : Controller
    {
        private readonly AfyaEatsContext _context;

        public MealCategoryController(AfyaEatsContext context)
        {
            _context = context;
        }

        // GET: MealCategory
        public async Task<IActionResult> Index()
        {
            return View(await _context.MealCategories.ToListAsync());
        }
    }
}