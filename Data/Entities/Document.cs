using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMS.WebApp.Data.Entities
{
    public class Document
    {
        public Guid Id { get; set; }

        public string Title { get; set; }

        public string Author { get; set; }

        public string Description { get; set; } = string.Empty;

        public DateTime UploadDate { get; set; }

        public bool IsActive { get; set; }

        public ICollection<DocumentVersion> Versions { get; set; }
    }
}
