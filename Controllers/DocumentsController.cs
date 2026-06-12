using DMS.WebApp.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace DMS.WebApp.Controllers
{
    public class DocumentsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Upload()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Upload(UploadDocumentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }



            return View();
        }
    }
}
