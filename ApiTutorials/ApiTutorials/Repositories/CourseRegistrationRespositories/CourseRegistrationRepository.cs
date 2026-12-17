
using EducationManagementAPIs.Data;
using EducationManagementAPIs.DTOs.CourseRegistrationDTOs;
using EducationManagementAPIs.Models;
using EducationManagementAPIs.Repositories.GenericRepositories;
using Microsoft.EntityFrameworkCore;

namespace EducationManagementAPIs.Repositories.CourseRegistrationRespositories
{
    public class CourseRegistrationRepository(ApplicationDbContext context)
        : GenericRepository<CourseRegistration>(context),
          ICourseRegistrationRepository
    {
        public async Task<CourseRegistration?> GetByStudentIdAndCourseIdAsync(
            int studentId,
            int courseId,
            CancellationToken cancellationToken = default)
        {
            return await _context.CourseRegistrations
                .FirstOrDefaultAsync(
                    cr => cr.StudentId == studentId &&
                          cr.CourseId == courseId,
                    cancellationToken);
        }

        public async Task<List<string?>> GetCourseByStudentNameAsync(
            string studentName,
            CancellationToken cancellationToken = default)
        {
            var student = await _context.Students
                .FirstOrDefaultAsync(
                    s => s.StudentName == studentName,
                    cancellationToken);

            if (student == null)
                return [];

            return await _context.CourseRegistrations
                .Where(cr => cr.StudentId == student.StudentId)
                .Select(cr => cr.Course != null
                    ? cr.Course.CourseName
                    : null)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<CourseRegistrationDetailsDto>>
            GetCourseRegistrationsAsync(
                CancellationToken cancellationToken = default)
        {
            return await _context.CourseRegistrations
                .Select(cr => new CourseRegistrationDetailsDto
                {
                    CourseRegistrationId = cr.CourseRegistrationId,

                    CourseName = cr.Course != null
                        ? cr.Course.CourseName
                        : null,

                    StudentName = cr.Student != null
                        ? cr.Student.StudentName
                        : null,

                    TeacherName = cr.Course != null &&
                                  cr.Course.Teacher != null
                        ? cr.Course.Teacher.TeacherName
                        : null
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<List<string?>> GetStudentsByCourseNameAsync(
            string courseName,
            CancellationToken cancellationToken = default)
        {
            var course = await _context.Courses
                .FirstOrDefaultAsync(
                    c => c.CourseName == courseName,
                    cancellationToken);

            if (course == null)
                return [];

            return await _context.CourseRegistrations
                .Where(cr => cr.CourseId == course.CourseId)
                .Select(cr => cr.Student != null
                    ? cr.Student.StudentName
                    : null)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<CourseRegistration>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            return await _context.CourseRegistrations
                .Include(cr => cr.Student)
                .Include(cr => cr.Course)
                    .ThenInclude(c => c!.Teacher)
                .ToListAsync(cancellationToken);
        }

        public async Task<CourseRegistration?> GetByRegistrationIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            return await _context.CourseRegistrations
                .Include(cr => cr.Student)
                .Include(cr => cr.Course)
                    .ThenInclude(c => c!.Teacher)
                .FirstOrDefaultAsync(
                    cr => cr.CourseRegistrationId == id,
                    cancellationToken);
        }

        public async Task UpdateRegistrationAsync(
            CourseRegistration registration,
            CancellationToken cancellationToken = default)
        {
            var existingRegistration = await _context.CourseRegistrations
                .FirstOrDefaultAsync(
                    cr => cr.CourseRegistrationId ==
                          registration.CourseRegistrationId,
                    cancellationToken);

            if (existingRegistration == null)
                return;

            existingRegistration.StudentId = registration.StudentId;
            existingRegistration.CourseId = registration.CourseId;
            existingRegistration.RegistrationDate =
                registration.RegistrationDate;
        }
    }
}
