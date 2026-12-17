using ApiTutorials.Data;
using ApiTutorials.Models;
using ApiTutorials.Repositories.GenericRepositories;
using Microsoft.EntityFrameworkCore;

namespace ApiTutorials.Repositories.StudentRepositories
{
    public class StudentRepository(ApplicationDbContext context) : GenericRepository<Student>(context), IStudentRepository
    {
        public async Task<Student> GetStudentByNameAsync(string studentName, CancellationToken cancellationToken = default)
        {
            return await _context.Students.FirstOrDefaultAsync(s => s.StudentName == studentName, cancellationToken)!;
        }
    }
}
