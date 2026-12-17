using ApiTutorials.Data;
using ApiTutorials.Models;
using ApiTutorials.Repositories.GenericRepositories;
using Microsoft.EntityFrameworkCore;

namespace ApiTutorials.Repositories.CourseRespositories
{
    public class CourseRepository(ApplicationDbContext context) : GenericRepository<Course>(context), ICourseRepository
    {
        public async Task<Course> GetCourseByNameAsync(string courseName, CancellationToken cancellationToken = default)
        {
            return await _context.Courses.FirstOrDefaultAsync(c => c.CourseName == courseName, cancellationToken)!;
        }
    }
}
