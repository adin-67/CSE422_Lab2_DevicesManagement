using DevicesManagement.Data;
using DevicesManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DevicesManagement.Controllers
{
    public class DeviceController : Controller
    {
        private const string SuccessMessageKey = "SuccessMessage";
        private const string ErrorMessageKey = "ErrorMessage";

        private readonly ApplicationDbContext _context;

        public DeviceController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(
            string? searchTerm,
            string? status,
            int? categoryId)
        {
            IQueryable<Device> query = _context.Devices
                .AsNoTracking()
                .Include(device => device.DeviceCategory);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim();

                query = query.Where(device =>
                    device.DeviceName.Contains(searchTerm) ||
                    device.DeviceCode.Contains(searchTerm));
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(device => device.Status == status);
            }

            if (categoryId.HasValue)
            {
                query = query.Where(device =>
                    device.DeviceCategoryId == categoryId.Value);
            }

            ViewData["SearchTerm"] = searchTerm;
            ViewData["SelectedStatus"] = status;

            await PopulateCategoryFilterAsync(categoryId);

            var devices = await query
                .OrderBy(device => device.DeviceName)
                .ToListAsync();

            return View(devices);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var device = await _context.Devices
                .AsNoTracking()
                .Include(item => item.DeviceCategory)
                .FirstOrDefaultAsync(item => item.Id == id.Value);

            if (device is null)
            {
                return NotFound();
            }

            return View(device);
        }

        public async Task<IActionResult> Create()
        {
            await PopulateDeviceCategoriesAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind(
                "DeviceName,DeviceCode,DeviceCategoryId,Status,DateOfEntry")]
            Device device)
        {
            NormalizeDevice(device);
            await ValidateDeviceAsync(device);

            if (!ModelState.IsValid)
            {
                await PopulateDeviceCategoriesAsync(
                    device.DeviceCategoryId);

                return View(device);
            }

            try
            {
                _context.Devices.Add(device);
                await _context.SaveChangesAsync();

                TempData[SuccessMessageKey] =
                    "Device was created successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    nameof(Device.DeviceCode),
                    "Unable to create the device. The device code may already exist.");

                await PopulateDeviceCategoriesAsync(
                    device.DeviceCategoryId);

                return View(device);
            }
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var device = await _context.Devices.FindAsync(id.Value);

            if (device is null)
            {
                return NotFound();
            }

            await PopulateDeviceCategoriesAsync(
                device.DeviceCategoryId);

            return View(device);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind(
                "Id,DeviceName,DeviceCode,DeviceCategoryId,Status,DateOfEntry")]
            Device device)
        {
            if (id != device.Id)
            {
                return NotFound();
            }

            NormalizeDevice(device);
            await ValidateDeviceAsync(device, device.Id);

            if (!ModelState.IsValid)
            {
                await PopulateDeviceCategoriesAsync(
                    device.DeviceCategoryId);

                return View(device);
            }

            try
            {
                _context.Devices.Update(device);
                await _context.SaveChangesAsync();

                TempData[SuccessMessageKey] =
                    "Device was updated successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                bool deviceExists =
                    await DeviceExistsAsync(device.Id);

                if (!deviceExists)
                {
                    return NotFound();
                }

                throw;
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    nameof(Device.DeviceCode),
                    "Unable to update the device. The device code may already exist.");

                await PopulateDeviceCategoriesAsync(
                    device.DeviceCategoryId);

                return View(device);
            }
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var device = await _context.Devices
                .AsNoTracking()
                .Include(item => item.DeviceCategory)
                .FirstOrDefaultAsync(item => item.Id == id.Value);

            if (device is null)
            {
                return NotFound();
            }

            return View(device);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var device = await _context.Devices.FindAsync(id);

            if (device is null)
            {
                return NotFound();
            }

            try
            {
                _context.Devices.Remove(device);
                await _context.SaveChangesAsync();

                TempData[SuccessMessageKey] =
                    "Device was deleted successfully.";
            }
            catch (DbUpdateException)
            {
                TempData[ErrorMessageKey] =
                    "The device could not be deleted.";
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task ValidateDeviceAsync(
            Device device,
            int? excludedDeviceId = null)
        {
            DateOnly today =
                DateOnly.FromDateTime(DateTime.Today);

            if (device.DateOfEntry == DateOnly.MinValue)
            {
                ModelState.AddModelError(
                    nameof(Device.DateOfEntry),
                    "Date of entry is required.");
            }
            else if (device.DateOfEntry > today)
            {
                ModelState.AddModelError(
                    nameof(Device.DateOfEntry),
                    "Date of entry cannot be in the future.");
            }

            bool categoryExists =
                await _context.DeviceCategories.AnyAsync(category =>
                    category.Id == device.DeviceCategoryId);

            if (!categoryExists)
            {
                ModelState.AddModelError(
                    nameof(Device.DeviceCategoryId),
                    "Please select a valid device category.");
            }

            bool deviceCodeExists =
                await _context.Devices.AnyAsync(existingDevice =>
                    existingDevice.DeviceCode == device.DeviceCode &&
                    (!excludedDeviceId.HasValue ||
                     existingDevice.Id != excludedDeviceId.Value));

            if (deviceCodeExists)
            {
                ModelState.AddModelError(
                    nameof(Device.DeviceCode),
                    "Device code already exists.");
            }
        }

        private static void NormalizeDevice(Device device)
        {
            device.DeviceName = device.DeviceName.Trim();
            device.DeviceCode = device.DeviceCode.Trim();
            device.Status = device.Status.Trim();
        }

        private async Task PopulateDeviceCategoriesAsync(
            int? selectedCategoryId = null)
        {
            var categories = await _context.DeviceCategories
                .AsNoTracking()
                .OrderBy(category => category.CategoryName)
                .ToListAsync();

            ViewData[nameof(Device.DeviceCategoryId)] =
                new SelectList(
                    categories,
                    nameof(DeviceCategory.Id),
                    nameof(DeviceCategory.CategoryName),
                    selectedCategoryId);
        }

        private async Task PopulateCategoryFilterAsync(
            int? selectedCategoryId)
        {
            var categories = await _context.DeviceCategories
                .AsNoTracking()
                .OrderBy(category => category.CategoryName)
                .ToListAsync();

            ViewData["CategoryFilter"] =
                new SelectList(
                    categories,
                    nameof(DeviceCategory.Id),
                    nameof(DeviceCategory.CategoryName),
                    selectedCategoryId);
        }

        private async Task<bool> DeviceExistsAsync(int id)
        {
            return await _context.Devices
                .AnyAsync(device => device.Id == id);
        }
    }
}