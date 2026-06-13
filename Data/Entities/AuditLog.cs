namespace DMS.WebApp.Data.Entities
{
    public class AuditLog
    {
        public Guid Id { get; set; }

        public string UserName { get; set; }

        public string Action { get; set; }

        public DateTime TimeStamp { get; set; }
    }
}
