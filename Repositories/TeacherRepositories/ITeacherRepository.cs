using ApiTutorials.Models;
using ApiTutorials.Repositories.GenericRepositories;

namespace ApiTutorials.Repositories.TeacherRepositories
{
    public interface ITeacherRepository : IGenericRepository<Teacher>
    {
        Task<Teacher?> GetTeacherByNameAsync(string teacherName, CancellationToken cancellationToken = default);
    }
}
