
using System.Security.Claims;
using FixTrack.Data;
using FixTrack.Data.Seed;
using FixTrack.Models.Enums;
using FixTrack.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FixTrack.Controllers
{
    [Authorize(Roles = FixTrackRoles.Resident)]
    public class ResidentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ResidentController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var residentId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(residentId))
            {
                return Forbid();
            }

            var residentReports = _context.Reports
                .Where(r => r.ResidentId == residentId);

            var viewModel = new ResidentDashboardViewModel
            {
                TotalReports = await residentReports.CountAsync(),

                PendingReview = await residentReports.CountAsync(r =>
                    r.Status == ReportStatus.Submitted ||
                    r.Status == ReportStatus.UnderReview),

                InProgress = await residentReports.CountAsync(r =>
                    r.Status == ReportStatus.Assigned ||
                    r.Status == ReportStatus.InProgress),

                Resolved = await residentReports.CountAsync(r =>
                    r.Status == ReportStatus.Resolved),

                RecentReports = await residentReports
                    .AsNoTracking()
                    .Include(r => r.Category)
                    .OrderByDescending(r => r.CreatedAt)
                    .Take(5)
                    .ToListAsync()
            };

            return View(viewModel);
        }
    }
}
