using System.ComponentModel.DataAnnotations;

namespace EducationManagementAPIs.DTOs.CourseDTOs
{
    public class CreateCourseDto
    {
        [Required(ErrorMessage = "This Field Is Requied")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "CourseName must be in length of 2 to 50 chars")]
        [Display(Name = "Course Name")]
        [DataType(DataType.Text)]
        public string CourseName { get; set; } = string.Empty;
    }
}
