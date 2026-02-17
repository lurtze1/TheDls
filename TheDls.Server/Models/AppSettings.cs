using TheDls.Server.Models.Abstracts;

namespace TheDls.Server.Models
{
    public class AppSettings : Entity
    {
        public bool MaintenanceMode { get; set; }
        public string? MaintenanceMessage { get; set; }
    }
}
