using BUOI6.Data;
using BUOI6.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BUOI6.Controllers
{
    public class Dish_BIT242338Controller : Controller
    {
        private readonly BookManagementDbContext _context;

        public Dish_BIT242338Controller(BookManagementDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(
            string? search,
            int? categoryId,
            bool? isAvailable,
            decimal? minPrice,
            decimal? maxPrice,
            string? sortBy)
        {
            if (minPrice.HasValue && maxPrice.HasValue && minPrice > maxPrice)
            {
                ModelState.AddModelError(string.Empty, "Invalid price range: min price must be less than or equal to max price.");
            }

            var query = _context.Dishes_BIT242338
                .Include(d => d.DishCategory)
                .Include(d => d.DishImages)
                .AsQueryable();

            if (ModelState.IsValid)
            {
                if (!string.IsNullOrWhiteSpace(search))
                {
                    var keyword = search.Trim();
                    query = query.Where(d => d.Name.Contains(keyword));
                }

                if (categoryId.HasValue)
                {
                    query = query.Where(d => d.DishCategoryId == categoryId.Value);
                }

                if (isAvailable.HasValue)
                {
                    query = query.Where(d => d.IsAvailable == isAvailable.Value);
                }

                if (minPrice.HasValue)
                {
                    query = query.Where(d => d.Price >= minPrice.Value);
                }

                if (maxPrice.HasValue)
                {
                    query = query.Where(d => d.Price <= maxPrice.Value);
                }
            }

            query = sortBy switch
            {
                "price_asc" => query.OrderBy(d => d.Price),
                "price_desc" => query.OrderByDescending(d => d.Price),
                "time_asc" => query.OrderBy(d => d.PreparationTime),
                _ => query.OrderBy(d => d.Id)
            };

            ViewBag.Search = search;
            ViewBag.CategoryId = categoryId;
            ViewBag.IsAvailable = isAvailable;
            ViewBag.MinPrice = minPrice;
            ViewBag.MaxPrice = maxPrice;
            ViewBag.SortBy = sortBy;
            await LoadCategoriesAsync(categoryId);

            return View(await query.ToListAsync());
        }

        public async Task<IActionResult> Detail(int? id)
        {
            if (id == null)
            {
                return NotFound("DishId does not exist.");
            }

            var dish = await _context.Dishes_BIT242338
                .Include(d => d.DishCategory)
                .Include(d => d.DishImages)
                .FirstOrDefaultAsync(d => d.Id == id.Value);

            if (dish == null)
            {
                return NotFound("DishId does not exist.");
            }

            if (!dish.DishImages.Any())
            {
                ViewBag.ImageWarning = "This dish has no images.";
            }

            return View(dish);
        }

        public async Task<IActionResult> Create()
        {
            await LoadCategoriesAsync();
            return View(new Dish_BIT242338 { IsAvailable = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Dish_BIT242338 dish)
        {
            await ValidateDishAsync(dish);

            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync(dish.DishCategoryId);
                return View(dish);
            }

            _context.Dishes_BIT242338.Add(dish);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Dish created successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound("DishId does not exist.");
            }

            var dish = await _context.Dishes_BIT242338.FindAsync(id.Value);
            if (dish == null)
            {
                return NotFound("DishId does not exist.");
            }

            await LoadCategoriesAsync(dish.DishCategoryId);
            return View(dish);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Dish_BIT242338 dish)
        {
            if (id != dish.Id)
            {
                return NotFound("DishId does not exist.");
            }

            await ValidateDishAsync(dish);

            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync(dish.DishCategoryId);
                return View(dish);
            }

            _context.Update(dish);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Dish updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound("DishId does not exist.");
            }

            var dish = await _context.Dishes_BIT242338
                .Include(d => d.DishCategory)
                .FirstOrDefaultAsync(d => d.Id == id.Value);

            if (dish == null)
            {
                return NotFound("DishId does not exist.");
            }

            return View(dish);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var dish = await _context.Dishes_BIT242338.FindAsync(id);
            if (dish == null)
            {
                return NotFound("DishId does not exist.");
            }

            _context.Dishes_BIT242338.Remove(dish);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Dish deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddImage(int dishId, string imageUrl, bool isThumbnail)
        {
            var dish = await _context.Dishes_BIT242338
                .Include(d => d.DishImages)
                .FirstOrDefaultAsync(d => d.Id == dishId);

            if (dish == null)
            {
                return NotFound("DishId does not exist.");
            }

            if (string.IsNullOrWhiteSpace(imageUrl))
            {
                TempData["ErrorMessage"] = "Image URL is required.";
                return RedirectToAction(nameof(Detail), new { id = dishId });
            }

            if (isThumbnail)
            {
                foreach (var image in dish.DishImages)
                {
                    image.IsThumbnail = false;
                }
            }

            dish.DishImages.Add(new DishImage_BIT242338
            {
                ImageUrl = imageUrl.Trim(),
                IsThumbnail = isThumbnail || !dish.DishImages.Any()
            });

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Image added successfully.";
            return RedirectToAction(nameof(Detail), new { id = dishId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetThumbnail(int dishId, int imageId)
        {
            var dish = await _context.Dishes_BIT242338
                .Include(d => d.DishImages)
                .FirstOrDefaultAsync(d => d.Id == dishId);

            if (dish == null)
            {
                return NotFound("DishId does not exist.");
            }

            var selectedImage = dish.DishImages.FirstOrDefault(i => i.Id == imageId);
            if (selectedImage == null)
            {
                return NotFound("DishImageId does not exist.");
            }

            foreach (var image in dish.DishImages)
            {
                image.IsThumbnail = image.Id == imageId;
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Thumbnail changed successfully.";
            return RedirectToAction(nameof(Detail), new { id = dishId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteImage(int dishId, int imageId)
        {
            var image = await _context.DishImages_BIT242338
                .FirstOrDefaultAsync(i => i.Id == imageId && i.DishId == dishId);

            if (image == null)
            {
                return NotFound("DishImageId does not exist.");
            }

            _context.DishImages_BIT242338.Remove(image);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Image deleted successfully.";
            return RedirectToAction(nameof(Detail), new { id = dishId });
        }

        private async Task ValidateDishAsync(Dish_BIT242338 dish)
        {
            var categoryExists = await _context.DishCategories_BIT242338.AnyAsync(c => c.Id == dish.DishCategoryId);
            if (!categoryExists)
            {
                ModelState.AddModelError(nameof(dish.DishCategoryId), "DishCategoryId does not exist.");
            }

            var duplicated = await _context.Dishes_BIT242338.AnyAsync(d =>
                d.Id != dish.Id &&
                d.DishCategoryId == dish.DishCategoryId &&
                d.Name == dish.Name);
            if (duplicated)
            {
                ModelState.AddModelError(nameof(dish.Name), "Dish name cannot be duplicated in the same category.");
            }
        }

        private async Task LoadCategoriesAsync(int? selectedId = null)
        {
            var categories = await _context.DishCategories_BIT242338
                .OrderBy(c => c.Name)
                .ToListAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", selectedId);
        }
    }
}
