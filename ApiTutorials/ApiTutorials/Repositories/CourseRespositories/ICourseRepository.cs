using EducationManagementAPIs.Models;
using EducationManagementAPIs.Repositories.GenericRepositories;

namespace EducationManagementAPIs.Repositories.CourseRespositories
{
    public interface ICourseRepository : IGenericRepository<Course>
    {
        Task<Course> GetCourseByNameAsync(string courseName, CancellationToken cancellationToken = default);
    }
}
