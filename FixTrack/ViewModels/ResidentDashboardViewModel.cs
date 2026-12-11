
using FixTrack.Models;

namespace FixTrack.ViewModels
{
    public class ResidentDashboardViewModel
    {
        public int TotalReports { get; set; }

        public int PendingReview { get; set; }

        public int InProgress { get; set; }

        public int Resolved { get; set; }

        public List<Report> RecentReports { get; set; } = new();
    }
}
