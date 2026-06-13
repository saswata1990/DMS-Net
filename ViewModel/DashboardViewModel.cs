using DMS.WebApp.Data.Entities;

namespace DMS.WebApp.ViewModel
{
    public class DashboardViewModel
    {
        public int TotalDocuments { get; set; }
        public int TotalUsers { get; set; }
        public int TotalVersions { get; set; }
        public int TodaysUploads { get; internal set; }
        public List<DocumentVersion> RecentUploads { get; internal set; }
        public List<AuditLog> RecentActivities { get; internal set; }
    }
}
