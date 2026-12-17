using EducationManagementAPIs.Validations;
using System.ComponentModel.DataAnnotations;

namespace EducationManagementAPIs.DTOs.CourseRegistrationDTOs
{
    public class CreateCourseRegistrationDto
    {
        [Required(ErrorMessage = "StudentId is required.")]
        public int StudentId { get; set; }

        [Required(ErrorMessage = "CourseId is required.")]
        public int CourseId { get; set; }

        [Required(ErrorMessage = "RegistrationDate is required.")]
        [FutureDate(ErrorMessage = "The registration date must be in the future.")]
        public DateTime RegistrationDate { get; set; }
        
    }
}
