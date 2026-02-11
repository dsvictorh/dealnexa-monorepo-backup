namespace Auth.Models
{
    public class UserAccountDto
    {
        public required string UserId { get; set; }
        public required string Email { get; set; }
        public required string FullName { get; set; }
        public required bool EmailVerified { get; set; }
    }
}
