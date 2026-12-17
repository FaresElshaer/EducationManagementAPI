using EducationManagementAPIs.Data;
using EducationManagementAPIs.Models;
using EducationManagementAPIs.Repositories.GenericRepositories;
using Microsoft.EntityFrameworkCore;

namespace EducationManagementAPIs.Repositories.StudentRepositories
{
    public class StudentRepository(ApplicationDbContext context) : GenericRepository<Student>(context), IStudentRepository
    {
        public async Task<Student> GetStudentByNameAsync(string studentName, CancellationToken cancellationToken = default)
        {
            return await _context.Students.FirstOrDefaultAsync(s => s.StudentName == studentName, cancellationToken)!;
        }
    }
}
