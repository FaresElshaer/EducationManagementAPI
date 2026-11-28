using ApiTutorials.DTOs.StudentDTOs;
using ApiTutorials.Services.Implementation;

namespace ApiTutorials.Services.Interfaces
{
    public interface IStudentServices
    {
        Task<StudentResponseDto> GetAllStudentsAsync(CancellationToken cancellationToken = default);
        Task<StudentResponseDto> GetStudentByIdAsync(int studentId, CancellationToken cancellationToken = default);
        Task<StudentResponseDto> GetStudentByNameAsync(string studentName, CancellationToken cancellationToken = default);
        Task<StudentResponseDto> CreateStudentAsync(CreateStudentDto student, CancellationToken cancellationToken = default);
        Task<StudentResponseDto> UpdateStudentAsync(int studentId, UpdateStudentDto student, CancellationToken cancellationToken = default);
        Task<StudentResponseDto> DeleteStudentAsync(int studentId, CancellationToken cancellationToken = default);
    }
}
