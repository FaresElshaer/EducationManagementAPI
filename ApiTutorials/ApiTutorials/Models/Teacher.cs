
using System.ComponentModel.DataAnnotations;

namespace EducationManagementAPIs.Models
{
    public class Teacher
    {
        public int TeacherId { get; set; }

        [Required]
        public string TeacherName { get; set; } = string.Empty;

        public ICollection<Course> Courses { get; set; }
            = new List<Course>();
    }
}
