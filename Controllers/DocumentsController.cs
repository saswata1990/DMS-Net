using DMS.WebApp.Data;
using DMS.WebApp.Data.Entities;
using DMS.WebApp.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Configuration;

namespace DMS.WebApp.Controllers
{
    public class DocumentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly IConfiguration _configuration;

        public DocumentsController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment, IConfiguration configuration)
        {
            _context = context;
            _environment = webHostEnvironment;
            _configuration = configuration;
        }

        public async Task<IActionResult> Index()
        {
            var docs = await _context.Documents
            .Where(x=>x.IsActive==true)
            .Include(x => x.Versions)
            .ToListAsync();
            return View(docs);
        }

        [Authorize(Roles ="Admin")]
        public IActionResult Upload()
        {
            return View();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Upload(UploadDocumentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (Path.GetExtension(model.DocFile.FileName)!= ".pdf")
            {
                ModelState.AddModelError("","Only PDF files allowed");
                return View(model);
            }

            string fileName = await FileUploadHelper(model.DocFile);

            var document = new Document
            {
                Title = model.Title,
                Author = User.Identity?.Name ?? "Unknown",
                UploadDate = DateTime.UtcNow,
                IsActive = true
            };

            document.Versions =
            [
                new DocumentVersion
                {
                    VersionNo = 1,
                    FilePath = fileName,
                    UploadedBy = User.Identity?.Name ?? "Unknown",
                    UploadedOn = DateTime.UtcNow
                }
            ];

            _context.Documents.Add(document);

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");

        }

        private async Task<string> FileUploadHelper(IFormFile file)
        {
            //string folder = Path.Combine(_environment.WebRootPath, "documents");
            string folder = _configuration.GetSection("FileLocationpath").Value ?? Path.Combine(_environment.WebRootPath, "documents");
            Directory.CreateDirectory(folder);

            string fileName = $"{Guid.NewGuid()}.pdf";
            string filePath = Path.Combine(folder, fileName);

            using (var stream =
          new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return filePath;
        }

        public async Task<IActionResult> ViewPDF(Guid id)
        {
            var doc = await _context.Documents
                .Include(x => x.Versions)
                .FirstAsync(x => x.Id == id);

            var latest =
                doc.Versions
                .Where(x=>x.DocumentId == id)
                .OrderByDescending(x => x.VersionNo)
                .First();

            var bytes =
                await System.IO.File.ReadAllBytesAsync(latest.FilePath);

            return File(
                bytes,
                "application/pdf",
                enableRangeProcessing: true);

            //return View(latest);
        }

        public async Task<IActionResult> ViewDocument(Guid id)
        {

            return View(id);
        }

        public async Task<IActionResult> UploadVersion(Guid id)
        {
            GetVersions(id);
            return View();
        }

        private void GetVersions(Guid id)
        {
            var latestVersion =
                        _context.DocumentVersions
                        .Where(x => x.DocumentId == id)
                        .OrderByDescending(v => v.VersionNo);

            var document = _context.Documents.Where(x => x.Id == id).FirstOrDefault();

            //var newVersion =
            //new DocumentVersion
            //{
            //    DocumentId = document.Id,
            //    VersionNo = latestVersion.VersionNo + 1,
            //    FilePath = fileName,
            //    UploadedOn = DateTime.UtcNow
            //};

            ViewBag.Versions = latestVersion is not null ? latestVersion.ToList() : new List<DocumentVersion>();
            ViewBag.VersionCount = latestVersion is not null ? latestVersion.Count() : 0;
            ViewBag.DocId = id;
            ViewBag.DocumentTitle = document?.Title;
        }

        [HttpPost]
        public async Task<IActionResult> UploadVersion(UploadVersionViewModel model)
        {

            if (!ModelState.IsValid)
            {
                GetVersions(model.ID);
                return View();
            }
            
            var latestVersion =
            _context.DocumentVersions
            .Where(x => x.DocumentId == model.ID)
            .OrderByDescending(v => v.VersionNo).First();

            var newVersion =
            new DocumentVersion
            {
                DocumentId = model.ID,
                VersionNo = latestVersion.VersionNo + 1,
                FilePath = await FileUploadHelper(model.DocFile),
                UploadedOn = DateTime.UtcNow,
                UploadedBy = User.Identity.Name
            };

            _context.DocumentVersions.Add(newVersion);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index","Documents");
        }

        public IActionResult Delete(Guid id)
        {
            var document = _context.Documents.Where(x => x.Id == id).FirstOrDefault();
            if(document is not null)
            {
                document.IsActive = false;
                _context.SaveChanges();
            }
            

            return RedirectToAction("Index");
        }


    }
}
