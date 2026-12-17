using System.ComponentModel.DataAnnotations;

namespace EducationManagementAPIs.DTOs.StudentDTOs
{
    public class CreateStudentDto
    {
        [Required(ErrorMessage = "This Field Is Requied")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "StudentName must be in length of 3 to 20 chars")]
        [Display(Name = "Student Name")]
        [DataType(DataType.Text)]
        public string StudentName { get; set; } = string.Empty;
    }
}
