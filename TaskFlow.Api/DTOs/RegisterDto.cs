using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Api.DTOs
{
    public class RegisterDto
    {
        [Required,EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required,MinLength(8)]
        public string Password { get; set; } = string.Empty;
        [Required,MaxLength(100)]
        public string FullName { get; set; } = string.Empty;
    }
    public class LoginDto
    {
        [Required,EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required]
        public string Password { get; set; } = string.Empty;
    }
    public class AuthResponseDto
    {
        public string AccessToken { get; set; }=string.Empty;
        public DateTime ExpiresAt { get; set; }
    }
}
