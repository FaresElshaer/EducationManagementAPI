using EducationManagementAPIs.Models;
using EducationManagementAPIs.Repositories.GenericRepositories;

namespace EducationManagementAPIs.Repositories.StudentRepositories
{
    public interface IStudentRepository : IGenericRepository<Student>
    {
        Task<Student> GetStudentByNameAsync(string studentName, CancellationToken cancellationToken = default);
    }
}
