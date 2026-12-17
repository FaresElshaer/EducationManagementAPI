namespace EducationManagementAPIs.Models
{
    public class Student
    {
        public int StudentId { get; set; }
        public string? StudentName { get; set; }

        public ICollection<CourseRegistration> CourseRegistrations { get; set; } = [];
    }
}
