using EducationManagementAPIs.Models;
using EducationManagementAPIs.Repositories.GenericRepositories;

namespace EducationManagementAPIs.Repositories.TeacherRepositories
{
    public interface ITeacherRepository : IGenericRepository<Teacher>
    {
        Task<Teacher?> GetTeacherByNameAsync(string teacherName, CancellationToken cancellationToken = default);
    }
}
