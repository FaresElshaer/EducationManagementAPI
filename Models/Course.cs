namespace ApiTutorials.Models
{
    public class Course
    {
        public int CourseId { get; set; }
        public string? CourseName { get; set; }

        public ICollection<CourseRegistration> CourseRegistrations { get; set; } = [];
    }
}
