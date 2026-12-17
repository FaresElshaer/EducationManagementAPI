using EducationManagementAPIs.DTOs.TeacherDTOs;
using EducationManagementAPIs.Models;
using EducationManagementAPIs.Repositories.UnitOfWork;
using EducationManagementAPIs.Services.Interfaces;

namespace EducationManagementAPIs.Services.Implementation
{
    public class TeacherResponseDto
    {
        public int StatusCode { get; set; }

        public string Message { get; set; } = string.Empty;

        public List<Teacher> Teachers { get; set; } = [];
    }

    public class TeacherServices(IUnitOfWork unitOfWork)
        : ITeacherServices
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        // GET ALL TEACHERS
        public async Task<TeacherResponseDto> GetAllTeachersAsync(
            CancellationToken cancellationToken = default)
        {
            var teachers = await _unitOfWork.Teachers
                .GetAllEntitiesAsync(cancellationToken);

            if (teachers.Count == 0)
            {
                return TeacherResponse(
                    "No teachers found", 404, []);
            }

            return TeacherResponse(
                "Teachers retrieved successfully", 200, teachers);
        }

        // GET TEACHER BY ID
        public async Task<TeacherResponseDto> GetTeacherByIdAsync(
            int teacherId,
            CancellationToken cancellationToken = default)
        {
            if (teacherId <= 0)
            {
                return TeacherResponse(
                    "Invalid teacher ID", 400, []);
            }

            var teacher = await _unitOfWork.Teachers
                .GetEntityByIdAsync(teacherId, cancellationToken);

            if (teacher == null)
            {
                return TeacherResponse(
                    $"Teacher with ID {teacherId} not found", 404, []);
            }

            return TeacherResponse(
                "Teacher retrieved successfully", 200, [teacher]);
        }

        // GET TEACHER BY NAME
        public async Task<TeacherResponseDto> GetTeacherByNameAsync(
            string teacherName,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(teacherName))
            {
                return TeacherResponse(
                    "Invalid teacher name", 400, []);
            }

            var teacher = await _unitOfWork.Teachers
                .GetTeacherByNameAsync(teacherName, cancellationToken);

            if (teacher == null)
            {
                return TeacherResponse(
                    "Teacher not found", 404, []);
            }

            return TeacherResponse(
                "Teacher retrieved successfully", 200, [teacher]);
        }

        // CREATE TEACHER
        public async Task<TeacherResponseDto> CreateTeacherAsync(
            CreateTeacherDto teacher,
            CancellationToken cancellationToken = default)
        {
            if (teacher == null ||
                string.IsNullOrWhiteSpace(teacher.TeacherName))
            {
                return TeacherResponse(
                    "Invalid teacher data", 400, []);
            }

            var existingTeacher = await _unitOfWork.Teachers
                .GetTeacherByNameAsync(
                    teacher.TeacherName, cancellationToken);

            if (existingTeacher != null)
            {
                return TeacherResponse(
                    "Teacher already exists", 400, []);
            }

            var newTeacher = new Teacher
            {
                TeacherName = teacher.TeacherName
            };

            await _unitOfWork.Teachers
                .CreateEntityAsync(newTeacher, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return TeacherResponse(
                "Teacher created successfully", 201, [newTeacher]);
        }

        // UPDATE TEACHER
        public async Task<TeacherResponseDto> UpdateTeacherAsync(
            int teacherId,
            UpdateTeacherDto teacher,
            CancellationToken cancellationToken = default)
        {
            if (teacherId <= 0 ||
                string.IsNullOrWhiteSpace(teacher?.TeacherName))
            {
                return TeacherResponse(
                    "Invalid teacher data", 400, []);
            }

            var existingTeacher = await _unitOfWork.Teachers
                .GetEntityByIdAsync(teacherId, cancellationToken);

            if (existingTeacher == null)
            {
                return TeacherResponse(
                    "Teacher not found", 404, []);
            }

            existingTeacher.TeacherName = teacher.TeacherName;

            await _unitOfWork.Teachers.UpdateEntityAsync(
                teacherId, existingTeacher, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return TeacherResponse(
                "Teacher updated successfully", 200, [existingTeacher]);
        }

        // DELETE TEACHER
        public async Task<TeacherResponseDto> DeleteTeacherAsync(
            int teacherId,
            CancellationToken cancellationToken = default)
        {
            if (teacherId <= 0)
            {
                return TeacherResponse(
                    "Invalid teacher ID", 400, []);
            }

            var teacher = await _unitOfWork.Teachers
                .GetEntityByIdAsync(teacherId, cancellationToken);

            if (teacher == null)
            {
                return TeacherResponse(
                    "Teacher not found", 404, []);
            }

            await _unitOfWork.Teachers
                .DeleteEntityAsync(teacher, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return TeacherResponse(
                "Teacher deleted successfully", 200, []);
        }

        // RESPONSE HELPER
        private static TeacherResponseDto TeacherResponse(
            string message,
            int statusCode,
            List<Teacher> teachers)
        {
            return new TeacherResponseDto
            {
                Message = message,
                StatusCode = statusCode,
                Teachers = teachers
            };
        }
    }
}