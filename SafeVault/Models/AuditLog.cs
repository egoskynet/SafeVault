using System.ComponentModel.DataAnnotations;

namespace SafeVault.Models
{
    public class AuditLog
    {
        public int Id { get; set; }

        [Required]
        public string EventType { get; set; } = string.Empty; // e.g., "Login", "FileAccess", "SettingsChange"

        public string? UserId { get; set; }
        public string? Username { get; set; }

        public DateTime TimestampUtc { get; set; }

        public string? IpAddress { get; set; }

        [Required]
        public DateTime Timestamp { get; set; }

        [MaxLength(1024)]
        public string? Details { get; set; }
    }
}