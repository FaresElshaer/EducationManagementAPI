using EducationManagementAPIs.Data;
using EducationManagementAPIs.Models;
using EducationManagementAPIs.Repositories.GenericRepositories;
using Microsoft.EntityFrameworkCore;

namespace EducationManagementAPIs.Repositories.CourseRespositories
{
    public class CourseRepository(ApplicationDbContext context) : GenericRepository<Course>(context), ICourseRepository
    {
        public async Task<Course> GetCourseByNameAsync(string courseName, CancellationToken cancellationToken = default)
        {
            return await _context.Courses.FirstOrDefaultAsync(c => c.CourseName == courseName, cancellationToken)!;
        }
    }
}
