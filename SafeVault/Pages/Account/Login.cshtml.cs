using System.ComponentModel.DataAnnotations;
using System.Net;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration.UserSecrets;
using SafeVault.Models;
using SafeVault.Services;

namespace SafeVault.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IAuditLoggerService _auditLogger;

        public LoginModel(SignInManager<ApplicationUser> signInManager, IAuditLoggerService auditLogger)
        {
            _signInManager = signInManager;
            _auditLogger = auditLogger;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public string? ErrorMessage { get; set; }

        public class InputModel
        {
            [Required]
            [Display(Name = "Username")]
            public string Username { get; set; } = string.Empty;

            [Required]
            [DataType(DataType.Password)]
            [Display(Name = "Password")]
            public string Password { get; set; } = string.Empty;

            [Display(Name = "Ricordami")]
            public bool RememberMe { get; set; }
        }

        public void OnGet()
        {
            // querystring (ReturnUrl) for redirect post-login
        }

        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            if (!ModelState.IsValid)
                return Page();

            var result = await _signInManager.PasswordSignInAsync(
                Input.Username,
                Input.Password,
                Input.RememberMe,
                lockoutOnFailure: true);

            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

            if (result.Succeeded)
            {
                // Log successful login
                await _auditLogger.LogAsync(
                    "LoginSuccess",
                    userId: null,
                    username: Input.Username,
                    ipAddress: ip,
                    details: "User logged in successfully."
                );

                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);

                return RedirectToPage("/Index");
            }

            if (result.IsLockedOut)
            {
                // Log lockout event
                await _auditLogger.LogAsync(
                    "LoginLockout",
                    userId: null,
                    username: Input.Username,
                    ipAddress: ip,
                    details: "User account locked out due to multiple failed login attempts."
                );

                ErrorMessage = "Account locked out. Too many attemots.";
            }
            else
            {
                // Log failed login attempt
                await _auditLogger.LogAsync(
                    "LoginFailed",
                    userId: null,
                    username: Input.Username,
                    ipAddress: ip,
                    details: "Invalid login attempt."
                );
                
                ErrorMessage = "Invalid credentials.";
            }

            return Page();
        }
    }
}
