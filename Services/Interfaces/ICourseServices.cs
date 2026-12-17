using ApiTutorials.DTOs.CourseDTOs;
using ApiTutorials.Services.Implementation;

namespace ApiTutorials.Services.Interfaces
{
    public interface ICourseServices
    {
        Task<CourseResponseDto> GetAllCoursesAsync(CancellationToken cancellationToken = default);
        Task<CourseResponseDto> GetCourseByIdAsync(int courseId, CancellationToken cancellationToken = default);
        Task<CourseResponseDto> GetCourseByNameAsync(string courseName, CancellationToken cancellationToken = default);
        Task<CourseResponseDto> CreateCourseAsync(CreateCourseDto course, CancellationToken cancellationToken = default);
        Task<CourseResponseDto> UpdateCourseAsync(int courseId, UpdateCourseDto course, CancellationToken cancellationToken = default);
        Task<CourseResponseDto> DeleteCourseAsync(int courseId, CancellationToken cancellationToken = default);
    }
}
