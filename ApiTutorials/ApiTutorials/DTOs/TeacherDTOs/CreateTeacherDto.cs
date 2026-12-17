using System.ComponentModel.DataAnnotations;

namespace EducationManagementAPIs.DTOs.TeacherDTOs
{
    public class CreateTeacherDto
    {
        [Required]
        [StringLength(50,MinimumLength=2)]
        public string? TeacherName { get; set; }
    }
}
