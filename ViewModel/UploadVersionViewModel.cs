using System.ComponentModel.DataAnnotations;

namespace DMS.WebApp.ViewModel
{
    public class UploadVersionViewModel
    {
        [Display(Name ="Document ID")]
        public Guid ID { get; set; }

        //public string Title { get; set; }

        [Required]
        [Display(Name = "Upload file")]
        public IFormFile DocFile { get; set; } 
    }
}
