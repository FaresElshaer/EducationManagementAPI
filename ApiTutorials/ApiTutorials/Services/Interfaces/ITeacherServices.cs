using EducationManagementAPIs.DTOs.TeacherDTOs;
using EducationManagementAPIs.Services.Implementation;

namespace EducationManagementAPIs.Services.Interfaces
{
    public interface ITeacherServices
    {
        Task<TeacherResponseDto> GetAllTeachersAsync(
            CancellationToken cancellationToken = default);

        Task<TeacherResponseDto> GetTeacherByIdAsync(
            int teacherId,
            CancellationToken cancellationToken = default);

        Task<TeacherResponseDto> GetTeacherByNameAsync(
            string teacherName,
            CancellationToken cancellationToken = default);

        Task<TeacherResponseDto> CreateTeacherAsync(
            CreateTeacherDto teacher,
            CancellationToken cancellationToken = default);

        Task<TeacherResponseDto> UpdateTeacherAsync(
            int teacherId,
            UpdateTeacherDto teacher,
            CancellationToken cancellationToken = default);

        Task<TeacherResponseDto> DeleteTeacherAsync(
            int teacherId,
            CancellationToken cancellationToken = default);
    }
}