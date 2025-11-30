// using System.ComponentModel.DataAnnotations;

// namespace SafeVault.Models
// {
//     public class User
//     {
//         [Key]
//         public int Id { get; set; }

//         [Required]
//         [StringLength(50, MinimumLength = 3)]
//         [RegularExpression(@"^[a-zA-Z0-9_.-]+$", ErrorMessage = "Username can only contain letters, numbers, and underscores.")]
//         [MaxLength(100)]
//         public string Username { get; set; } = string.Empty;

//         [Required]
//         [EmailAddress]
//         [StringLength(254)]
//         public string Email { get; set; } = string.Empty;
//     }
// }