using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SafeVault.Data;
using SafeVault.Models;

namespace SafeVault.Services
{
    public interface IAuditLoggerService
    {
        Task LogAsync(string eventType, string? userId, string? username, string? ipAddress, string? details = null);
    }

    public class AuditLoggerService : IAuditLoggerService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AuditLoggerService> _logger;

        public AuditLoggerService(ApplicationDbContext context, ILogger<AuditLoggerService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task LogAsync(string eventType, string? userId, string? username, string? ipAddress, string? details = null)
        {
            var log = new AuditLog
            {
                EventType = eventType,
                UserId = userId,
                Username = username,
                IpAddress = ipAddress,
                TimestampUtc = DateTime.UtcNow,
                Details = details
            };

            _context.AuditLogs.Add(log);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                // fallback: log on file/console if DB has problems
                _logger.LogError(ex, "Error while saving AuditLog {@Log}", log);
            }

            // log anche tramite ILogger per avere traccia nei log standard
            _logger.LogInformation("AuditLog: {EventType} User={User} Ip={Ip} Details={Details}",
                eventType, username ?? userId ?? "anonymous", ipAddress, details);
        }
    }
}
