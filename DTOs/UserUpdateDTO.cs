using System.ComponentModel.DataAnnotations;

namespace WebAPI.DTOs
{
    public class UserUpdateDTO
    {
        [Required]
        [MaxLength(50)]
        public string? UserName { get; set; }
        [Required]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string? Email { get; set; }
        [Required(ErrorMessage = "Role cannot be empty.")]
        public string? Role { get; set; }
        public bool? IsActive { get; set; }
    }
}
