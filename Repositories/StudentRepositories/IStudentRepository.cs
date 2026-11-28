using ApiTutorials.Models;
using ApiTutorials.Repositories.GenericRepositories;

namespace ApiTutorials.Repositories.StudentRepositories
{
    public interface IStudentRepository : IGenericRepository<Student>
    {
        Task<Student> GetStudentByNameAsync(string studentName, CancellationToken cancellationToken = default);
    }
}
