using System.ComponentModel.DataAnnotations;

namespace EducationManagementAPIs.DTOs.AuthDTOs
{
    public class LogoutDto
    {
        [Required(ErrorMessage = "This Field Is Requied")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "UserEmail must be in length of 3 to 20 chars")]
        [Display(Name = "User Email")]
        [DataType(DataType.EmailAddress)]
        public string UserEmail { get; set; } = string.Empty;
    }
}
