using ApiTutorials.DTOs.CourseRegistrationDTOs;
using ApiTutorials.Models;
using ApiTutorials.Repositories.GenericRepositories;

namespace ApiTutorials.Repositories.CourseRegistrationRespositories
{
    public interface ICourseRegistrationRepository
        : IGenericRepository<CourseRegistration>
    {
        Task<List<CourseRegistrationDetailsDto>> GetCourseRegistrationsAsync(
            CancellationToken cancellationToken = default);

        Task<List<string?>> GetStudentsByCourseNameAsync(
            string courseName,
            CancellationToken cancellationToken = default);

        Task<List<string?>> GetCourseByStudentNameAsync(
            string studentName,
            CancellationToken cancellationToken = default);

        Task<CourseRegistration?> GetByStudentIdAndCourseIdAsync(
            int studentId,
            int courseId,
            CancellationToken cancellationToken = default);

        Task<List<CourseRegistration>> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<CourseRegistration?> GetByRegistrationIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task UpdateRegistrationAsync(
            CourseRegistration registration,
            CancellationToken cancellationToken = default);
    }
}