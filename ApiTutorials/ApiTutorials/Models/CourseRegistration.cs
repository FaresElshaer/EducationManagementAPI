using EducationManagementAPIs.Validations;

namespace EducationManagementAPIs.Models
{
    public class CourseRegistration
    {
        public int CourseRegistrationId { get; set; }

        [FutureDate(ErrorMessage = "The registration date must be in the future.")]
        public DateTime RegistrationDate { get; set; }
        public Student? Student { get; set; }
        public int StudentId { get; set; }
        public Course? Course { get; set; }
        public int CourseId { get; set; }

    }
}
