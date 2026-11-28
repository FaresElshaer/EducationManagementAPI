using ApiTutorials.Data;
using ApiTutorials.DTOs.CourseRegistrationDTOs;
using ApiTutorials.Models;
using ApiTutorials.Repositories.GenericRepositories;
using Microsoft.EntityFrameworkCore;

namespace ApiTutorials.Repositories.CourseRegistrationRespositories
{
    public class CourseRegistrationRepository(ApplicationDbContext context) : GenericRepository<CourseRegistration>(context), ICourseRegistrationRepository
    {
        public async Task<CourseRegistration> GetByStudentIdAndCourseIdAsync(int studentId, int courseId, CancellationToken cancellationToken = default)
        {
            return await _context.CourseRegistrations.FirstOrDefaultAsync(cr => cr.StudentId == studentId && cr.CourseId == courseId, cancellationToken)!;
        }

        public async Task<List<string?>> GetCourseByStudentNameAsync(string studentName, CancellationToken cancellationToken = default)
        {
            var existingStudent = await _context.Students.FirstOrDefaultAsync(u => u.StudentName == studentName);
            if (existingStudent == null) return null!;

            var courseIds = await _context.CourseRegistrations
                .Where(cr => cr.StudentId == existingStudent.StudentId)
                .Select(cr => cr.CourseId)
                .ToListAsync(cancellationToken);

            return await _context.Courses
                .Where(c => courseIds.Contains(c.CourseId))
                .Select(c => c.CourseName)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<CourseRegistrationDetailsDto>> GetCourseRegistrationsAsync(CancellationToken cancellationToken = default)
        {
            return await _context.CourseRegistrations.Select(cr => new CourseRegistrationDetailsDto
            {
                CourseRegistrationId = cr.CourseRegistrationId,
                CourseName = _context.Courses.FirstOrDefault(c => c.CourseId == cr.CourseId)!.CourseName,
                StudentName = _context.Students.FirstOrDefault(u => u.StudentId == cr.StudentId)!.StudentName
            }).ToListAsync(cancellationToken);
        }

        public async Task<List<string?>> GetStudentsByCourseNameAsync(string courseName, CancellationToken cancellationToken = default)
        {
            var existingCourse = await _context.Courses.FirstOrDefaultAsync(c => c.CourseName == courseName, cancellationToken);
            if (existingCourse == null) return null!;

            var StudentsIds = await _context.CourseRegistrations
                .Where(cr => cr.CourseId == existingCourse.CourseId)
                .Select(cr => cr.StudentId)
                .ToListAsync(cancellationToken);

            return await _context.Students
                .Where(u => StudentsIds.Contains(u.StudentId))
                .Select(u => u.StudentName)
                .ToListAsync(cancellationToken);
        }
    }
}
