using ApiTutorials.Data;
using ApiTutorials.Models;
using ApiTutorials.Repositories.GenericRepositories;
using Microsoft.EntityFrameworkCore;

namespace ApiTutorials.Repositories.TeacherRepositories
{
    public class TeacherRepository(ApplicationDbContext context)
       : GenericRepository<Teacher>(context),
         ITeacherRepository
    {
        public async Task<Teacher?> GetTeacherByNameAsync(
            string teacherName,
            CancellationToken cancellationToken = default)
        {
            return await _context.Teachers
                .FirstOrDefaultAsync(
                    t => t.TeacherName == teacherName,
                    cancellationToken);
        }
    }
}
