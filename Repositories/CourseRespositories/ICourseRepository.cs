using ApiTutorials.Models;
using ApiTutorials.Repositories.GenericRepositories;

namespace ApiTutorials.Repositories.CourseRespositories
{
    public interface ICourseRepository : IGenericRepository<Course>
    {
        Task<Course> GetCourseByNameAsync(string courseName, CancellationToken cancellationToken = default);
    }
}
