using EducationManagementAPIs.DTOs.CourseRegistrationDTOs;
using EducationManagementAPIs.Services.Implementation;

namespace EducationManagementAPIs.Services.Interfaces
{
    public interface ICourseRegistrationServices
    {
        Task<CourseRegistrationResponseDto> GetCoursesRegistrationsAsync(CancellationToken cancellationToken = default);
        Task<CourseRegistrationResponseDto> GetCourseRegistrationByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<CourseRegistrationResponseDto> GetStudentsByCourseNameAsync(string courseName, CancellationToken cancellationToken = default);
        Task<CourseRegistrationResponseDto> GetCourseByStudentNameAsync(string studentName, CancellationToken cancellationToken = default);
        Task<CourseRegistrationResponseDto> CreateCourseRegistrationAsync(CreateCourseRegistrationDto dto, CancellationToken cancellationToken = default);
        Task<CourseRegistrationResponseDto> UpdateCourseRegistrationAsync(int id, UpdateCourseRegistrationDto dto, CancellationToken cancellationToken = default);
        Task<CourseRegistrationResponseDto> DeleteCourseRegistrationAsync(int id, CancellationToken cancellationToken = default);
    }
}
