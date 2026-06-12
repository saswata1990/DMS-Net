using DMS.WebApp.Data;
using DMS.WebApp.Data.Entities;
using DMS.WebApp.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DMS.WebApp.Controllers
{
    public class DocumentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public DocumentsController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _environment = webHostEnvironment;
        }

        public IActionResult Index()
        {
            var documents = _context.Documents.Where(x=>x.IsActive==true).ToList();
            return View(documents);
        }

        public IActionResult Upload()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Upload(UploadDocumentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string folder = Path.Combine(_environment.WebRootPath,"documents");
            Directory.CreateDirectory(folder);

            string fileName =$"{Guid.NewGuid()}.pdf";
            string filePath =Path.Combine(folder, fileName);

            using (var stream =
          new FileStream(filePath, FileMode.Create))
            {
                await model.DocFile.CopyToAsync(stream);
            }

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
    }
}
