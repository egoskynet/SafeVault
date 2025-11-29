using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SafeVault.Data;
using SafeVault.Models;
using SafeVault.Services;
using System.ComponentModel.DataAnnotations;

namespace SafeVault.Pages;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _dbContext;

    public IndexModel(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [Required]
        [StringLength(50, MinimumLength = 3)]
        [RegularExpression(@"^[a-zA-Z0-9_.-]+$", ErrorMessage = "Username can only contain letters, numbers, and underscores.")]
        public string Username { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(254)]
        public string Email { get; set; } = string.Empty;
    }

    public void OnGet()
    {

    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        System.Console.WriteLine("Before Sanitization:");
        System.Console.WriteLine($"Username: {Input.Username}");
        System.Console.WriteLine($"Email: {Input.Email}");

        Input.Username = InputSanitizer.Sanitize(Input.Username);
        Input.Email = InputSanitizer.Sanitize(Input.Email);

        System.Console.WriteLine("After Sanitization:");
        System.Console.WriteLine($"Username: {Input.Username}");
        System.Console.WriteLine($"Email: {Input.Email}");

        var user = new User
        {
            Username = Input.Username,
            Email = Input.Email
        };

        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync();

        TempData["SuccessMessage"] = "User information submitted successfully.";
        return RedirectToPage();
    }
}
