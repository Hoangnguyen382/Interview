using System.ComponentModel.DataAnnotations;
namespace MyWebApi.Model
{
    public class User
    {
        [Key]
        public int UserID { get; set; }
        [Required(ErrorMessage = "FirstName is required")]
        public string? FirstName { get; set; }
        [Required(ErrorMessage = "LastName is required")]
        public string? LastName { get; set; }
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string? Email { get; set; }
        [Required(ErrorMessage = "Password is required")]
        public string? Password { get; set; }
        public bool IsEmailVerified { get; set; } = false;
        public string? VerificationToken { get; set; }
        public string? TokenResetPassword { get; set; } 
        public DateTime? ExpiresTokenReset { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}