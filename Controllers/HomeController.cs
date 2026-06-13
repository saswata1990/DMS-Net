using DMS.WebApp.Data;
using DMS.WebApp.Data.Entities;
using DMS.WebApp.Models;
using DMS.WebApp.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace DMS.WebApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger,ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            //Total Documents
            var docCount = _context.Documents.Where(x => x.IsActive == true).Count();

            //Total Versions
            var versionCount = _context.DocumentVersions.Include(x=>x.Document).Where(x=>x.Document.IsActive==true).Count();

            //Total Users
            var totalUsers = _context.Users.Count();

            //Today's upload
            var todaysUpload = _context.DocumentVersions.Include(x=>x.Document).Where(x=>x.Document.IsActive==true).Where(x => x.UploadedOn.Date == DateTime.Now.Date).Count();

            //Recent Documents
            List<DocumentVersion> recentDocuments = _context.DocumentVersions.OrderByDescending(x => x.UploadedOn).Take(5).Include(x => x.Document).Where(x=>x.Document.IsActive==true).ToList();


            //Recent Documents
            List<AuditLog> recentActivities = _context.AuditLogs.OrderByDescending(x => x.TimeStamp).Take(8).ToList();


            DashboardViewModel model = new DashboardViewModel
            {
                TotalDocuments = docCount,
                TotalUsers = totalUsers,
                TotalVersions = versionCount,
                TodaysUploads= todaysUpload,
                RecentUploads = recentDocuments,
                RecentActivities = recentActivities
            };

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
