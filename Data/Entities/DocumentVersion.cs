using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMS.WebApp.Data.Entities
{
    public class DocumentVersion
    {
        public Guid Id { get; set; }

        public Guid DocumentId { get; set; }

        public int VersionNo { get; set; }

        public string FilePath { get; set; }

        public DateTime UploadedOn { get; set; }

        public string UploadedBy { get; set; }

        public virtual Document Document { get; set; }
    }
}
