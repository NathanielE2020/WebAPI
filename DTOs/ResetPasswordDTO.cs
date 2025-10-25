using System.ComponentModel.DataAnnotations;

namespace WebAPI.DTOs
{
    public class ResetPasswordDTO
    {
        [Required(ErrorMessage = "New password is required.")]
        public string NewPassword { get; set; }
    }
}
