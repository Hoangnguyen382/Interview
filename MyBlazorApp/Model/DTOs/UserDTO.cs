namespace MyBlazorApp.Model.DTOs
{
    public class UserDTO
    {
        public int UserID { get; set; }   
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }  
        public bool IsEmailVerified { get; set; } = false;
        public string? VerificationToken { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
