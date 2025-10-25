using System.ComponentModel.DataAnnotations;

namespace WebAPI.DTOs
{
    public class SetRoleDTO
    {
        [Required(ErrorMessage = "Role cannot be empty.")]
        public string Role { get; set; }
    }
}
