using DevicesManagement.Data;
using DevicesManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DevicesManagement.Controllers
{
    public class UserController : Controller
    {
        private const string SuccessMessageKey = "SuccessMessage";
        private const string ErrorMessageKey = "ErrorMessage";

        private readonly ApplicationDbContext _context;

        public UserController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _context.DeviceAppUsers
                .AsNoTracking()
                .OrderBy(user => user.FullName)
                .ToListAsync();

            return View(users);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var user = await _context.DeviceAppUsers
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.Id == id.Value);

            if (user is null)
            {
                return NotFound();
            }

            return View(user);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("FullName,Email,PhoneNumber")]
            DeviceAppUser user)
        {
            NormalizeUser(user);
            await ValidateEmailAsync(user.Email);

            if (!ModelState.IsValid)
            {
                return View(user);
            }

            try
            {
                _context.DeviceAppUsers.Add(user);
                await _context.SaveChangesAsync();

                TempData[SuccessMessageKey] =
                    "User was created successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    nameof(DeviceAppUser.Email),
                    "Unable to create the user. The email may already exist.");

                return View(user);
            }
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var user = await _context.DeviceAppUsers
                .FindAsync(id.Value);

            if (user is null)
            {
                return NotFound();
            }

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,FullName,Email,PhoneNumber")]
            DeviceAppUser user)
        {
            if (id != user.Id)
            {
                return NotFound();
            }

            NormalizeUser(user);
            await ValidateEmailAsync(user.Email, user.Id);

            if (!ModelState.IsValid)
            {
                return View(user);
            }

            try
            {
                _context.DeviceAppUsers.Update(user);
                await _context.SaveChangesAsync();

                TempData[SuccessMessageKey] =
                    "User was updated successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                bool userExists =
                    await UserExistsAsync(user.Id);

                if (!userExists)
                {
                    return NotFound();
                }

                throw;
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    nameof(DeviceAppUser.Email),
                    "Unable to update the user. The email may already exist.");

                return View(user);
            }
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var user = await _context.DeviceAppUsers
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.Id == id.Value);

            if (user is null)
            {
                return NotFound();
            }

            return View(user);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var user = await _context.DeviceAppUsers.FindAsync(id);

            if (user is null)
            {
                return NotFound();
            }

            try
            {
                _context.DeviceAppUsers.Remove(user);
                await _context.SaveChangesAsync();

                TempData[SuccessMessageKey] =
                    "User was deleted successfully.";
            }
            catch (DbUpdateException)
            {
                TempData[ErrorMessageKey] =
                    "The user could not be deleted.";
            }

            return RedirectToAction(nameof(Index));
        }

        private static void NormalizeUser(DeviceAppUser user)
        {
            user.FullName = user.FullName.Trim();
            user.Email = user.Email.Trim().ToLowerInvariant();
            user.PhoneNumber = user.PhoneNumber.Trim();
        }

        private async Task ValidateEmailAsync(
            string email,
            int? excludedUserId = null)
        {
            bool emailExists =
                await _context.DeviceAppUsers.AnyAsync(user =>
                    user.Email == email &&
                    (!excludedUserId.HasValue ||
                     user.Id != excludedUserId.Value));

            if (emailExists)
            {
                ModelState.AddModelError(
                    nameof(DeviceAppUser.Email),
                    "Email already exists.");
            }
        }

        private async Task<bool> UserExistsAsync(int id)
        {
            return await _context.DeviceAppUsers
                .AnyAsync(user => user.Id == id);
        }
    }
}