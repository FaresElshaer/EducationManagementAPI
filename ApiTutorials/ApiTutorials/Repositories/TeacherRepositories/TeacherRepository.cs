using EducationManagementAPIs.Data;
using EducationManagementAPIs.Models;
using EducationManagementAPIs.Repositories.GenericRepositories;
using Microsoft.EntityFrameworkCore;

namespace EducationManagementAPIs.Repositories.TeacherRepositories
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
