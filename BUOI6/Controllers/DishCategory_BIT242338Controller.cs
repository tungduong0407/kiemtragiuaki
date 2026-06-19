using BUOI6.Data;
using BUOI6.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BUOI6.Controllers
{
    public class DishCategory_BIT242338Controller : Controller
    {
        private readonly BookManagementDbContext _context;

        public DishCategory_BIT242338Controller(BookManagementDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _context.DishCategories_BIT242338
                .Include(c => c.Dishes)
                .OrderBy(c => c.Id)
                .ToListAsync();
            return View(categories);
        }

        public IActionResult Create()
        {
            return View(new DishCategory_BIT242338());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DishCategory_BIT242338 category)
        {
            if (!ModelState.IsValid)
            {
                return View(category);
            }

            _context.DishCategories_BIT242338.Add(category);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Category created successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound("DishCategoryId does not exist.");
            }

            var category = await _context.DishCategories_BIT242338
                .Include(c => c.Dishes)
                .FirstOrDefaultAsync(c => c.Id == id.Value);

            if (category == null)
            {
                return NotFound("DishCategoryId does not exist.");
            }

            return View(category);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var category = await _context.DishCategories_BIT242338
                .Include(c => c.Dishes)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
            {
                return NotFound("DishCategoryId does not exist.");
            }

            if (category.Dishes.Any())
            {
                TempData["ErrorMessage"] = "Cannot delete a category that is being used by dishes.";
                return RedirectToAction(nameof(Delete), new { id });
            }

            _context.DishCategories_BIT242338.Remove(category);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Category deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
