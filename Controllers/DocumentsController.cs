using DMS.WebApp.Data;
using DMS.WebApp.Data.Entities;
using DMS.WebApp.Services;
using DMS.WebApp.ViewModel;
using ImageMagick;
using ImageMagick.Drawing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
//using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Mono.TextTemplating.CodeCompilation;
using System.Configuration;

namespace DMS.WebApp.Controllers
{
    public class DocumentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly IConfiguration _configuration;
        private readonly IPdfRenderService _pdfRenderService;

        public DocumentsController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment, IConfiguration configuration, IPdfRenderService pdfRenderService)
        {
            _context = context;
            _environment = webHostEnvironment;
            _configuration = configuration;
            _pdfRenderService = pdfRenderService;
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

            //Create Audit-Log
            AuditLog log = new AuditLog
            {
                Id = Guid.NewGuid(),
                Action = $"Created {model.Title}",
                TimeStamp = DateTime.Now,
                UserName = User.Identity?.Name ?? "Unknown",
            };
            _context.AuditLogs.Add(log);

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

        public async Task<IActionResult> PageImage(Guid documentId,int page)
        {
            var document = _context.DocumentVersions.Where(x=>x.DocumentId==documentId).OrderByDescending(x=>x.VersionNo).FirstOrDefault();

            var bytes =
                await _pdfRenderService.RenderPageAsync(
                    document.FilePath,
                    page,User.Identity.Name);

            

            return File(
                bytes,
                "image/png");
        }

        private int GetPageCount(string pdfPath)
        {
            using var images =
                new MagickImageCollection();

            images.Ping(pdfPath);

            return images.Count;
        }

        public async Task<IActionResult> ViewDocument(Guid id)
        {
            var document = _context.DocumentVersions.Where(x => x.DocumentId == id).OrderByDescending(x => x.VersionNo).FirstOrDefault();
            
            if(document != null)
            {
                var documentName = _context.Documents.Where(x => x.Id == id)?.FirstOrDefault()?.Title;
                ViewBag.PageCount = GetPageCount(document.FilePath);

                //Create Audit Log
                AuditLog log = new AuditLog
                {
                    Id = Guid.NewGuid(),
                    Action = $"Opened {documentName}",
                    TimeStamp = DateTime.Now,
                    UserName = User.Identity.IsAuthenticated ? User.Identity?.Name : HttpContext?.Connection?.RemoteIpAddress?.ToString()+"(anonymous)"
                };
                _context.AuditLogs.Add(log);

                await _context.SaveChangesAsync();




                return View(id);
            }
            
            return View(id);
        }

        [Authorize(Roles ="Admin")]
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

        [Authorize(Roles = "Admin")]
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

            //Get document Title
            var docTitle = _context.Documents.Where(x=>x.Id==model.ID)?.FirstOrDefault()?.Title;

            var newVersion =
            new DocumentVersion
            {
                DocumentId = model.ID,
                VersionNo = latestVersion.VersionNo + 1,
                FilePath = await FileUploadHelper(model.DocFile),
                UploadedOn = DateTime.UtcNow,
                UploadedBy = User.Identity.Name
            };

            //Create Audit Log
            AuditLog log = new AuditLog
            {
                Id = Guid.NewGuid(),
                Action = $"Versioned {docTitle}",
                TimeStamp = DateTime.Now,
                UserName = User.Identity?.Name ?? "Unknown",
            };
            _context.AuditLogs.Add(log);

            _context.DocumentVersions.Add(newVersion);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index","Documents");
        }

        [Authorize(Roles ="Admin")]
        public IActionResult Delete(Guid id)
        {
            var document = _context.Documents.Where(x => x.Id == id).FirstOrDefault();
            if(document is not null)
            {
                document.IsActive = false;

                //Create Audit Log
                AuditLog log = new AuditLog
                {
                    Id = Guid.NewGuid(),
                    Action = $"Deleted {document.Title}",
                    TimeStamp = DateTime.Now,
                    UserName = User.Identity?.Name ?? "Unknown",
                };
                _context.AuditLogs.Add(log);

                _context.SaveChanges();
            }
            

            return RedirectToAction("Index");
        }


    }
}
