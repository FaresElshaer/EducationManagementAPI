using System.ComponentModel.DataAnnotations;

namespace ApiTutorials.DTOs.AuthDTOs
{
    public class LoginDto
    {
        [Required(ErrorMessage = "This Field Is Requied")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "UserEmail must be in length of 3 to 20 chars")]
        [Display(Name = "User Email")]
        [DataType(DataType.EmailAddress)]
        public string UserEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "This Field Is Requied")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "Password must be in length of 3 to 20 chars")]
        [Display(Name = "Password")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

    }
}
