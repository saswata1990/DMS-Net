using System.ComponentModel.DataAnnotations;

namespace DMS.WebApp.ViewModel
{
    public class UploadDocumentViewModel
    {

        [Required]
        public string Title { get; set; }
        public string? Description { get; set; }

        [Required]
        [Display(Name ="Upload file")]
        public IFormFile DocFile { get; set; }
    }
}
