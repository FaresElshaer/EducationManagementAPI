using EducationManagementAPIs.Validations;

namespace EducationManagementAPIs.DTOs.CourseRegistrationDTOs
{
    public class UpdateCourseRegistrationDto
    {
        public int StudentId { get; set; }
        public int CourseId { get; set; }

        [FutureDate(ErrorMessage = "The registration date must be in the future.")]
        public DateTime RegistrationDate { get; set; }
        public string? TeacherName { get; set; }
    }
}
