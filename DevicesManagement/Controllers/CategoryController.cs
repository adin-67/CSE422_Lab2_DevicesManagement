using DevicesManagement.Data;
using DevicesManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DevicesManagement.Controllers
{
    public class CategoryController : Controller
    {
        private const string SuccessMessageKey = "SuccessMessage";
        private const string ErrorMessageKey = "ErrorMessage";

        private readonly ApplicationDbContext _context;

        public CategoryController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var deviceCategories = await _context.DeviceCategories
                .AsNoTracking()
                .OrderBy(category => category.CategoryName)
                .ToListAsync();

            return View(deviceCategories);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var deviceCategory = await _context.DeviceCategories
                .AsNoTracking()
                .FirstOrDefaultAsync(category => category.Id == id.Value);

            if (deviceCategory is null)
            {
                return NotFound();
            }

            return View(deviceCategory);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("CategoryName")] DeviceCategory deviceCategory)
        {
            NormalizeCategoryName(deviceCategory);
            ValidateCategoryName(deviceCategory);

            if (await CategoryNameExistsAsync(deviceCategory.CategoryName))
            {
                ModelState.AddModelError(
                    nameof(DeviceCategory.CategoryName),
                    "Category name already exists.");
            }

            if (!ModelState.IsValid)
            {
                return View(deviceCategory);
            }

            try
            {
                _context.DeviceCategories.Add(deviceCategory);
                await _context.SaveChangesAsync();

                TempData[SuccessMessageKey] =
                    "Device category was created successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    nameof(DeviceCategory.CategoryName),
                    "Unable to create the category. The category name may already exist.");

                return View(deviceCategory);
            }
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var deviceCategory = await _context.DeviceCategories.FindAsync(id.Value);

            if (deviceCategory is null)
            {
                return NotFound();
            }

            return View(deviceCategory);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,CategoryName")] DeviceCategory deviceCategory)
        {
            if (id != deviceCategory.Id)
            {
                return NotFound();
            }

            NormalizeCategoryName(deviceCategory);
            ValidateCategoryName(deviceCategory);

            bool categoryNameExists = await CategoryNameExistsAsync(
                deviceCategory.CategoryName,
                deviceCategory.Id);

            if (categoryNameExists)
            {
                ModelState.AddModelError(
                    nameof(DeviceCategory.CategoryName),
                    "Category name already exists.");
            }

            if (!ModelState.IsValid)
            {
                return View(deviceCategory);
            }

            try
            {
                _context.DeviceCategories.Update(deviceCategory);
                await _context.SaveChangesAsync();

                TempData[SuccessMessageKey] =
                    "Device category was updated successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                bool categoryExists =
                    await DeviceCategoryExistsAsync(deviceCategory.Id);

                if (!categoryExists)
                {
                    return NotFound();
                }

                throw;
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    nameof(DeviceCategory.CategoryName),
                    "Unable to update the category. The category name may already exist.");

                return View(deviceCategory);
            }
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var deviceCategory = await _context.DeviceCategories
                .AsNoTracking()
                .FirstOrDefaultAsync(category => category.Id == id.Value);

            if (deviceCategory is null)
            {
                return NotFound();
            }

            return View(deviceCategory);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var deviceCategory =
                await _context.DeviceCategories.FindAsync(id);

            if (deviceCategory is null)
            {
                return NotFound();
            }

            bool categoryIsInUse = await _context.Devices
                .AnyAsync(device => device.DeviceCategoryId == id);

            if (categoryIsInUse)
            {
                TempData[ErrorMessageKey] =
                    "This category cannot be deleted because it contains devices.";

                return RedirectToAction(nameof(Index));
            }

            _context.DeviceCategories.Remove(deviceCategory);
            await _context.SaveChangesAsync();

            TempData[SuccessMessageKey] =
                "Device category was deleted successfully.";

            return RedirectToAction(nameof(Index));
        }

        private static void NormalizeCategoryName(
            DeviceCategory deviceCategory)
        {
            deviceCategory.CategoryName =
                deviceCategory.CategoryName?.Trim() ?? string.Empty;
        }

        private void ValidateCategoryName(
            DeviceCategory deviceCategory)
        {
            if (string.IsNullOrWhiteSpace(deviceCategory.CategoryName))
            {
                ModelState.AddModelError(
                    nameof(DeviceCategory.CategoryName),
                    "Category name is required.");
            }
        }

        private async Task<bool> CategoryNameExistsAsync(
            string categoryName,
            int? excludedCategoryId = null)
        {
            return await _context.DeviceCategories.AnyAsync(category =>
                category.CategoryName == categoryName &&
                (!excludedCategoryId.HasValue ||
                 category.Id != excludedCategoryId.Value));
        }

        private async Task<bool> DeviceCategoryExistsAsync(int id)
        {
            return await _context.DeviceCategories
                .AnyAsync(category => category.Id == id);
        }
    }
}