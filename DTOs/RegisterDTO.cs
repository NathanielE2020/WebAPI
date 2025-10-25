using System.ComponentModel.DataAnnotations;

namespace WebAPI.DTOs
{
    public class RegisterDTO
    {
        [Required]
        [StringLength(50)]
        public string UserName { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [MinLength(8)]
        public string Password { get; set; }
        public string? Role { get; set; }
    }
}
