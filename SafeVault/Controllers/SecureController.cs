using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SafeVault.Services;

namespace SafeVault.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SecureController : ControllerBase
    {
        // Admin only
        [HttpGet("admin-area")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Policy = "AdminOnly")]
        public async Task<IActionResult> AdminArea([FromServices] IAuditLoggerService _auditLogger)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var username = User.Identity?.Name;
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

            await _auditLogger.LogAsync(
                eventType: "AccessAdminArea",
                userId: userId,
                username: username,
                ipAddress: ip,
                details: "User accessed admin area."
            );

            return Ok("Admin Area: Admin only.");
        }

        // User o Admin
        [HttpGet("user-area")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Policy = "UserOrAdmin")]
        public IActionResult UserArea()
        {   
            return Ok("User Area: User o Admin.");
        }

        // Guest + User + Admin
        [HttpGet("guest-area")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Policy = "GuestOrAbove")]
        public IActionResult GuestArea()
        {
            return Ok("Guest Area: Guest, User, Admin.");
        }

        // Nessuna auth
        [HttpGet("public")]
        [AllowAnonymous]
        public IActionResult Public()
        {
            return Ok("Pubilic endpoint.");
        }
    }
}
