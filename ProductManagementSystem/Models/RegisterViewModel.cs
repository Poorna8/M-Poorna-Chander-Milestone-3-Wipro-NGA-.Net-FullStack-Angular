using System.ComponentModel.DataAnnotations;

namespace ProductManagementSystem.Models
{
    public class RegisterViewModel
    {
        [Required]
        
        public string Username { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [Required]
        [Display(Name = "Role")]
        public string Role { get; set; }
    }
}
