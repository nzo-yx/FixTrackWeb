
using FixTrack.Data;
using FixTrack.Data.Seed;
using FixTrack.Models;
using FixTrack.Models.Enums;
using FixTrack.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FixTrack.Controllers
{
    [Authorize(Roles = FixTrackRoles.Admin)]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        private static readonly string[] PersonnelDepartments =
        {
            "Electrical Services",
            "Water Management",
            "Plumbing",
            "Road and Drainage",
            "General Maintenance",
            "Other"
        };

        public AdminController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ==========================================
        // ADMIN ACCESS CHECK
        // ==========================================

        private async Task<bool> IsActiveAdminAsync()
        {
            var admin = await _userManager.GetUserAsync(User);
            return admin != null && admin.IsActive;
        }

        // ==========================================
        // ADMIN DASHBOARD
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            if (!await IsActiveAdminAsync())
                return Forbid();

            var users = await _userManager.Users
                .AsNoTracking()
                .ToListAsync();

            var model = new AdminDashboardViewModel
            {
                TotalReports = await _context.Reports.CountAsync(),

                SubmittedReports = await _context.Reports.CountAsync(
                    r => r.Status == ReportStatus.Submitted),

                UnderReviewReports = await _context.Reports.CountAsync(
                    r => r.Status == ReportStatus.UnderReview),

                AssignedReports = await _context.Reports.CountAsync(
                    r => r.Status == ReportStatus.Assigned),

                InProgressReports = await _context.Reports.CountAsync(
                    r => r.Status == ReportStatus.InProgress),

                ResolvedReports = await _context.Reports.CountAsync(
                    r => r.Status == ReportStatus.Resolved),

                TotalResidents = (await _userManager.GetUsersInRoleAsync(
                    FixTrackRoles.Resident)).Count,

                TotalOfficials = (await _userManager.GetUsersInRoleAsync(
                    FixTrackRoles.Official)).Count,

                TotalMaintenance = (await _userManager.GetUsersInRoleAsync(
                    FixTrackRoles.Maintenance)).Count,

                TotalAdmins = (await _userManager.GetUsersInRoleAsync(
                    FixTrackRoles.Admin)).Count,

                ActiveUsers = users.Count(u => u.IsActive),
                InactiveUsers = users.Count(u => !u.IsActive),

                TotalCategories = await _context.Categories.CountAsync(),

                ActiveCategories = await _context.Categories.CountAsync(
                    c => c.IsActive),

                TotalPurokZones = await _context.PurokZones.CountAsync(),

                ActivePurokZones = await _context.PurokZones.CountAsync(
                    p => p.IsActive),

                RecentReports = await _context.Reports
                    .AsNoTracking()
                    .Include(r => r.Category)
                    .OrderByDescending(r => r.CreatedAt)
                    .Take(6)
                    .Select(r => new RecentReportItem
                    {
                        Id = r.Id,
                        TrackingNumber = r.TrackingNumber,
                        CategoryName = r.Category.Name,
                        LandmarkOrStreet = r.LandmarkOrStreet,
                        Status = r.Status.ToString(),
                        CreatedAt = r.CreatedAt
                    })
                    .ToListAsync()
            };

            return View(model);
        }

        // ==========================================
        // USER MANAGEMENT
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Users(string? role)
        {
            if (!await IsActiveAdminAsync())
                return Forbid();

            var users = new List<AdminUserViewModel>();

            var roleGroups = new[]
            {
                FixTrackRoles.Resident,
                FixTrackRoles.Official,
                FixTrackRoles.Maintenance,
                FixTrackRoles.Admin
            };

            foreach (var roleName in roleGroups)
            {
                if (!string.IsNullOrWhiteSpace(role) &&
                    !roleName.Equals(
                        role,
                        StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                var roleUsers = await _userManager
                    .GetUsersInRoleAsync(roleName);

                users.AddRange(roleUsers.Select(user =>
                    new AdminUserViewModel
                    {
                        Id = user.Id,
                        FullName = user.FullName,
                        Email = user.Email ?? "",
                        Role = roleName,
                        ContactNumber = user.ContactNumber,
                        IsActive = user.IsActive,
                        CreatedAt = user.CreatedAt
                    }));
            }

            ViewBag.SelectedRole = role ?? "";

            return View(users
                .OrderBy(u => u.Role)
                .ThenBy(u => u.FullName)
                .ToList());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleUserStatus(string id)
        {
            if (!await IsActiveAdminAsync())
                return Forbid();

            if (string.IsNullOrWhiteSpace(id))
                return BadRequest();

            var currentAdmin = await _userManager.GetUserAsync(User);
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return NotFound();

            if (currentAdmin == null)
                return Forbid();

            if (currentAdmin.Id == user.Id)
            {
                TempData["ErrorMessage"] =
                    "You cannot deactivate your own account.";

                return RedirectToAction(nameof(Users));
            }

            if (user.IsActive &&
                await _userManager.IsInRoleAsync(
                    user,
                    FixTrackRoles.Admin))
            {
                var activeAdmins = await _userManager
                    .GetUsersInRoleAsync(FixTrackRoles.Admin);

                if (activeAdmins.Count(admin => admin.IsActive) <= 1)
                {
                    TempData["ErrorMessage"] =
                        "You cannot deactivate the last active administrator.";

                    return RedirectToAction(nameof(Users));
                }
            }

            user.IsActive = !user.IsActive;

            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                TempData["SuccessMessage"] =
                    $"Account successfully {(user.IsActive ? "activated" : "deactivated")}.";
            }
            else
            {
                TempData["ErrorMessage"] =
                    "Unable to update this account: " +
                    string.Join(", ", result.Errors.Select(e => e.Description));
            }

            return RedirectToAction(nameof(Users));
        }

        // ==========================================
        // CREATE OFFICIAL / MAINTENANCE ACCOUNT
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> CreatePersonnel()
        {
            if (!await IsActiveAdminAsync())
                return Forbid();

            var model = new AdminCreatePersonnelViewModel();

            await PopulatePersonnelZonesAsync(model);
            PopulatePersonnelDepartments(model);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePersonnel(
            AdminCreatePersonnelViewModel model)
        {
            if (!await IsActiveAdminAsync())
                return Forbid();

            // Only these two roles may be created here.
            var allowedRoles = new[]
            {
                FixTrackRoles.Official,
                FixTrackRoles.Maintenance
            };

            if (!allowedRoles.Contains(model.Role))
            {
                ModelState.AddModelError(
                    nameof(model.Role),
                    "Select a valid personnel role.");
            }

            // Maintenance personnel must have a valid department.
            // Department is optional for Barangay Officials.
            var selectedDepartment = PersonnelDepartments.FirstOrDefault(
                department => string.Equals(
                    department,
                    model.Department?.Trim(),
                    StringComparison.OrdinalIgnoreCase));

            if (model.Role == FixTrackRoles.Maintenance &&
                selectedDepartment == null)
            {
                ModelState.AddModelError(
                    nameof(model.Department),
                    "Please select a valid maintenance department.");
            }
            else if (!string.IsNullOrWhiteSpace(model.Department) &&
                     selectedDepartment == null)
            {
                ModelState.AddModelError(
                    nameof(model.Department),
                    "Please select a valid department.");
            }

            // Validate selected zone only when provided.
            if (model.PurokZoneId.HasValue)
            {
                bool zoneExists = await _context.PurokZones
                    .AnyAsync(z =>
                        z.Id == model.PurokZoneId.Value &&
                        z.IsActive);

                if (!zoneExists)
                {
                    ModelState.AddModelError(
                        nameof(model.PurokZoneId),
                        "Please select a valid active Purok / Zone.");
                }
            }

            if (!ModelState.IsValid)
            {
                await PopulatePersonnelZonesAsync(model);
                PopulatePersonnelDepartments(model);
                return View(model);
            }

            string email = model.Email.Trim();

            var normalizedMiddleInitial =
                string.IsNullOrWhiteSpace(model.MiddleInitial)
                    ? null
                    : model.MiddleInitial.Trim().TrimEnd('.') + ".";

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,

                FirstName = model.FirstName.Trim(),
                MiddleInitial = normalizedMiddleInitial,
                LastName = model.LastName.Trim(),

                ContactNumber = string.IsNullOrWhiteSpace(
                    model.ContactNumber)
                    ? null
                    : model.ContactNumber.Trim(),

                Department = selectedDepartment,

                PurokZoneId = model.PurokZoneId,

                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            // Create account using ASP.NET Identity.
            var result = await _userManager.CreateAsync(
                user,
                model.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        error.Description);
                }

                await PopulatePersonnelZonesAsync(model);
                PopulatePersonnelDepartments(model);
                return View(model);
            }

            // Assign the selected personnel role.
            var roleResult = await _userManager.AddToRoleAsync(
                user,
                model.Role);

            if (!roleResult.Succeeded)
            {
                // Remove the account if role assignment fails.
                await _userManager.DeleteAsync(user);

                foreach (var error in roleResult.Errors)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        error.Description);
                }

                await PopulatePersonnelZonesAsync(model);
                PopulatePersonnelDepartments(model);
                return View(model);
            }

            TempData["SuccessMessage"] =
                $"{model.Role} account for {user.FullName} was created successfully.";

            return RedirectToAction(nameof(Users));
        }

        private async Task PopulatePersonnelZonesAsync(
            AdminCreatePersonnelViewModel model)
        {
            model.PurokZones = await _context.PurokZones
                .AsNoTracking()
                .Where(z => z.IsActive)
                .OrderBy(z => z.Name)
                .Select(z => new SelectListItem
                {
                    Value = z.Id.ToString(),
                    Text = z.Name
                })
                .ToListAsync();
        }

        private void PopulatePersonnelDepartments(
            AdminCreatePersonnelViewModel model)
        {
            model.Departments = PersonnelDepartments
                .Select(department => new SelectListItem
                {
                    Value = department,
                    Text = department
                })
                .ToList();
        }

        // ==========================================
        // CATEGORY MANAGEMENT
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Categories()
        {
            if (!await IsActiveAdminAsync())
                return Forbid();

            var categories = await _context.Categories
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .ToListAsync();

            return View(categories);
        }

        [HttpGet]
        public async Task<IActionResult> CreateCategory()
        {
            if (!await IsActiveAdminAsync())
                return Forbid();

            return View(new AdminCategoryViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCategory(
            AdminCategoryViewModel model)
        {
            if (!await IsActiveAdminAsync())
                return Forbid();

            if (!ModelState.IsValid)
                return View(model);

            string categoryName = model.Name.Trim();

            bool nameExists = await _context.Categories
                .AnyAsync(c => c.Name.ToLower() == categoryName.ToLower());

            if (nameExists)
            {
                ModelState.AddModelError(
                    nameof(model.Name),
                    "A category with this name already exists.");

                return View(model);
            }

            var category = new Category
            {
                Name = categoryName,
                Description = string.IsNullOrWhiteSpace(model.Description)
                    ? null
                    : model.Description.Trim(),
                IsActive = model.IsActive
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Category successfully created.";

            return RedirectToAction(nameof(Categories));
        }

        [HttpGet]
        public async Task<IActionResult> EditCategory(int id)
        {
            if (!await IsActiveAdminAsync())
                return Forbid();

            var category = await _context.Categories
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
                return NotFound();

            var model = new AdminCategoryViewModel
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                IsActive = category.IsActive
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCategory(
            int id,
            AdminCategoryViewModel model)
        {
            if (!await IsActiveAdminAsync())
                return Forbid();

            if (id != model.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(model);

            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
                return NotFound();

            string categoryName = model.Name.Trim();

            bool nameExists = await _context.Categories
                .AnyAsync(c =>
                    c.Id != id &&
                    c.Name.ToLower() == categoryName.ToLower());

            if (nameExists)
            {
                ModelState.AddModelError(
                    nameof(model.Name),
                    "Another category already uses this name.");

                return View(model);
            }

            category.Name = categoryName;
            category.Description =
                string.IsNullOrWhiteSpace(model.Description)
                    ? null
                    : model.Description.Trim();

            category.IsActive = model.IsActive;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Category successfully updated.";

            return RedirectToAction(nameof(Categories));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleCategoryStatus(int id)
        {
            if (!await IsActiveAdminAsync())
                return Forbid();

            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
                return NotFound();

            category.IsActive = !category.IsActive;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                $"Category successfully {(category.IsActive ? "activated" : "deactivated")}.";

            return RedirectToAction(nameof(Categories));
        }

        // ==========================================
        // PUROK / ZONE MANAGEMENT
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Zones()
        {
            if (!await IsActiveAdminAsync())
                return Forbid();

            var zones = await _context.PurokZones
                .AsNoTracking()
                .OrderBy(z => z.Name)
                .ToListAsync();

            return View(zones);
        }

        [HttpGet]
        public async Task<IActionResult> CreateZone()
        {
            if (!await IsActiveAdminAsync())
                return Forbid();

            return View(new AdminZoneViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateZone(
            AdminZoneViewModel model)
        {
            if (!await IsActiveAdminAsync())
                return Forbid();

            if (!ModelState.IsValid)
                return View(model);

            string zoneName = model.Name.Trim();

            bool nameExists = await _context.PurokZones
                .AnyAsync(z => z.Name.ToLower() == zoneName.ToLower());

            if (nameExists)
            {
                ModelState.AddModelError(
                    nameof(model.Name),
                    "A Purok / Zone with this name already exists.");

                return View(model);
            }

            var zone = new PurokZone
            {
                Name = zoneName,
                Description = string.IsNullOrWhiteSpace(model.Description)
                    ? null
                    : model.Description.Trim(),
                IsActive = model.IsActive
            };

            _context.PurokZones.Add(zone);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Purok / Zone successfully created.";

            return RedirectToAction(nameof(Zones));
        }

        [HttpGet]
        public async Task<IActionResult> EditZone(int id)
        {
            if (!await IsActiveAdminAsync())
                return Forbid();

            var zone = await _context.PurokZones
                .AsNoTracking()
                .FirstOrDefaultAsync(z => z.Id == id);

            if (zone == null)
                return NotFound();

            var model = new AdminZoneViewModel
            {
                Id = zone.Id,
                Name = zone.Name,
                Description = zone.Description,
                IsActive = zone.IsActive
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditZone(
            int id,
            AdminZoneViewModel model)
        {
            if (!await IsActiveAdminAsync())
                return Forbid();

            if (id != model.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(model);

            var zone = await _context.PurokZones
                .FirstOrDefaultAsync(z => z.Id == id);

            if (zone == null)
                return NotFound();

            string zoneName = model.Name.Trim();

            bool nameExists = await _context.PurokZones
                .AnyAsync(z =>
                    z.Id != id &&
                    z.Name.ToLower() == zoneName.ToLower());

            if (nameExists)
            {
                ModelState.AddModelError(
                    nameof(model.Name),
                    "Another Purok / Zone already uses this name.");

                return View(model);
            }

            zone.Name = zoneName;
            zone.Description =
                string.IsNullOrWhiteSpace(model.Description)
                    ? null
                    : model.Description.Trim();

            zone.IsActive = model.IsActive;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Purok / Zone successfully updated.";

            return RedirectToAction(nameof(Zones));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleZoneStatus(int id)
        {
            if (!await IsActiveAdminAsync())
                return Forbid();

            var zone = await _context.PurokZones
                .FirstOrDefaultAsync(z => z.Id == id);

            if (zone == null)
                return NotFound();

            zone.IsActive = !zone.IsActive;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                $"Purok / Zone successfully {(zone.IsActive ? "activated" : "deactivated")}.";

            return RedirectToAction(nameof(Zones));
        }
    }
}
