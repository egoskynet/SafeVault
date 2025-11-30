using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SafeVault.Models;
using SafeVault.Services;

namespace SafeVault.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ITokenService _tokenService;
        private readonly IAuditLoggerService _auditLogger;

        public AuthController(UserManager<ApplicationUser> userManager,ITokenService tokenService, IAuditLoggerService auditLogger)
        {
            _userManager = userManager;
            _tokenService = tokenService;
            _auditLogger = auditLogger;
        }

        public class LoginRequest
        {
            [Required]
            public string Username { get; set; } = string.Empty;

            [Required]
            public string Password { get; set; } = string.Empty;
        }

        public class LoginResponse
        {
            public string AccessToken { get; set; } = string.Empty;
            public string RefreshToken { get; set; } = string.Empty;
        }

        public class RefreshRequest
        {
            [Required]
            public string RefreshToken { get; set; } = string.Empty;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
        {
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            
            var user = await _userManager.FindByNameAsync(request.Username);
            if (user == null)
            {
                await _auditLogger.LogAsync(
                    eventType: "LoginFailed",
                    userId: null,
                    username: request.Username,
                    ipAddress: ip,
                    details: "User not found."
                );

                return Unauthorized("Invalid credentials.");
            }

                

            var passwordValid = await _userManager.CheckPasswordAsync(user, request.Password);
            if (!passwordValid)
            {
                await _auditLogger.LogAsync(
                    eventType: "LoginFailed",
                    userId: user.Id,
                    username: request.Username,
                    ipAddress: ip,
                    details: "Invalid password."
                );

                return Unauthorized("Invalid credentials.");
            }
                

            var (accessToken, refreshToken) = await _tokenService.CreateTokensAsync(user, ip);

            await _auditLogger.LogAsync(
                eventType: "LoginSuccess",
                userId: user.Id,
                username: request.Username,
                ipAddress: ip,
                details: "User logged in successfully."
            );

            return new LoginResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            };
        }

        [HttpPost("refresh")]
        [AllowAnonymous]
        public async Task<ActionResult<LoginResponse>> Refresh([FromBody] RefreshRequest request)
        {
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

            var tokens = await _tokenService.RefreshTokensAsync(request.RefreshToken, ip);
            if (tokens == null)
                return Unauthorized("Refresh token non valido o scaduto.");

            var (accessToken, newRefreshToken) = tokens.Value;

            return new LoginResponse
            {
                AccessToken = accessToken,
                RefreshToken = newRefreshToken
            };
        }
    }
}
