
namespace EducationManagementAPIs.Models
{
    public class Course
    {
        public int CourseId { get; set; }

        public string? CourseName { get; set; }

        public int? TeacherId { get; set; }

        public Teacher? Teacher { get; set; }

        public ICollection<CourseRegistration> CourseRegistrations
        { get; set; } = new List<CourseRegistration>();
    }
}
