using ApiTutorials.Models;
using System.ComponentModel.DataAnnotations;

namespace ApiTutorials.DTOs.AuthDTOs
{
    public class RegisterDto
    {
        [Required(ErrorMessage = "This Field Is Requied")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "UserName must be in length of 3 to 20 chars")]
        [Display(Name = "User Name")]
        [DataType(DataType.Text)]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "This Field Is Requied")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "Password must be in length of 3 to 20 chars")]
        [Display(Name = "Password")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "This Field Is Requied")]
        [Range(1, 150, ErrorMessage = "Age must be between 1 and 150")]
        [Display(Name = "Age")]
        public int UserAge { get; set; }

        [Required(ErrorMessage = "This Field Is Requied")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "UserEmail must be in length of 3 to 20 chars")]
        [Display(Name = "User Email")]
        [DataType(DataType.EmailAddress)]
        public string UserEmail { get; set; } = string.Empty;

        public Roles Role { get; set; }
    }
}
