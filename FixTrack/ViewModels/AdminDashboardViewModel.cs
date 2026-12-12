
namespace FixTrack.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int TotalReports { get; set; }
        public int SubmittedReports { get; set; }
        public int UnderReviewReports { get; set; }
        public int AssignedReports { get; set; }
        public int InProgressReports { get; set; }
        public int ResolvedReports { get; set; }

        public int TotalResidents { get; set; }
        public int TotalOfficials { get; set; }
        public int TotalMaintenance { get; set; }
        public int TotalAdmins { get; set; }

        public int ActiveUsers { get; set; }
        public int InactiveUsers { get; set; }

        public int TotalCategories { get; set; }
        public int ActiveCategories { get; set; }

        public int TotalPurokZones { get; set; }
        public int ActivePurokZones { get; set; }

        public List<RecentReportItem> RecentReports { get; set; } = new();
    }

    public class RecentReportItem
    {
        public int Id { get; set; }
        public string TrackingNumber { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string LandmarkOrStreet { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
