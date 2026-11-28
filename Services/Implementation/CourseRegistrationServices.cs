using ApiTutorials.DTOs.CourseRegistrationDTOs;
using ApiTutorials.Models;
using ApiTutorials.Repositories.UnitOfWork;
using ApiTutorials.Services.Interfaces;

namespace ApiTutorials.Services.Implementation
{
    public class CourseRegistrationResponseDto
    {
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<CourseRegistrationDetailsDto> CourseRegistrations { get; set; } = [];
        public List<string?> Names { get; set; } = [];
    }

    public class CourseRegistrationServices(IUnitOfWork unitOfWork) : ICourseRegistrationServices
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<CourseRegistrationResponseDto> CreateCourseRegistrationAsync(CreateCourseRegistrationDto dto, CancellationToken cancellationToken = default)
        {
            if (dto == null)
            {
                return RegistrationResponse("Invalid registration data", 400);
            }

            var student = await _unitOfWork.Students.GetEntityByIdAsync(dto.StudentId, cancellationToken);
            if (student == null)
            {
                return RegistrationResponse($"There is no student with the specified ID: {dto.StudentId}", 404);
            }

            var course = await _unitOfWork.Courses.GetEntityByIdAsync(dto.CourseId, cancellationToken);
            if (course == null)
            {
                return RegistrationResponse($"There is no course with the specified ID: {dto.CourseId}", 404);
            }

            var existingRegistration = await _unitOfWork.CoursesRegistration.GetByStudentIdAndCourseIdAsync(dto.StudentId, dto.CourseId, cancellationToken);
            if (existingRegistration != null)
            {
                return RegistrationResponse("Student is already registered for this course", 400);
            }

            var newRegistration = new CourseRegistration
            {
                StudentId = dto.StudentId,
                CourseId = dto.CourseId,
                RegistrationDate = dto.RegistrationDate
            };

            await _unitOfWork.CoursesRegistration.CreateEntityAsync(newRegistration, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return RegistrationResponse("Course registration created successfully", 201);
        }

        public async Task<CourseRegistrationResponseDto> DeleteCourseRegistrationAsync(int id, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                return RegistrationResponse("Invalid registration ID", 400);
            }

            var existing = await _unitOfWork.CoursesRegistration.GetEntityByIdAsync(id, cancellationToken);
            if (existing == null)
            {
                return RegistrationResponse($"There is no registration with the specified ID: {id}", 404);
            }

            await _unitOfWork.CoursesRegistration.DeleteEntityAsync(existing, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return RegistrationResponse("Course registration deleted successfully", 200);
        }

        public async Task<CourseRegistrationResponseDto> GetCourseByStudentNameAsync(string studentName, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(studentName))
            {
                return RegistrationResponse("student name is required.", 400);
            }

            var student = await _unitOfWork.Students.GetStudentByNameAsync(studentName, cancellationToken);
            if (student == null)
            {
                return RegistrationResponse("there is no existing student with this name", 404);
            }

            var courseNames = await _unitOfWork.CoursesRegistration.GetCourseByStudentNameAsync(studentName, cancellationToken);
            return RegistrationResponse("Courses retrieved successfully", 200, names: courseNames);
        }

        public async Task<CourseRegistrationResponseDto> GetCourseRegistrationByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                return RegistrationResponse("Invalid registration ID", 400);
            }

            var existing = await _unitOfWork.CoursesRegistration.GetEntityByIdAsync(id, cancellationToken);
            if (existing == null)
            {
                return RegistrationResponse($"There is no registration with the specified ID: {id}", 404);
            }

            var student = await _unitOfWork.Students.GetEntityByIdAsync(existing.StudentId, cancellationToken);
            var course = await _unitOfWork.Courses.GetEntityByIdAsync(existing.CourseId, cancellationToken);

            var detail = new CourseRegistrationDetailsDto
            {
                CourseRegistrationId = existing.CourseRegistrationId,
                CourseName = course?.CourseName,
                StudentName = student?.StudentName
            };

            return RegistrationResponse("Course registration retrieved successfully", 200, [detail]);
        }

        public async Task<CourseRegistrationResponseDto> GetCoursesRegistrationsAsync(CancellationToken cancellationToken = default)
        {
            var registrations = await _unitOfWork.CoursesRegistration.GetCourseRegistrationsAsync(cancellationToken);
            if (registrations == null || registrations.Count == 0)
            {
                return RegistrationResponse("No courses registrations found.", 404);
            }

            return RegistrationResponse("Course registrations retrieved successfully", 200, registrations);
        }

        public async Task<CourseRegistrationResponseDto> GetStudentsByCourseNameAsync(string courseName, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(courseName))
            {
                return RegistrationResponse("Course name is required.", 400);
            }

            var course = await _unitOfWork.Courses.GetCourseByNameAsync(courseName, cancellationToken);
            if (course == null)
            {
                return RegistrationResponse("there is no existing courses match this name", 404);
            }

            var studentNames = await _unitOfWork.CoursesRegistration.GetStudentsByCourseNameAsync(courseName, cancellationToken);
            return RegistrationResponse("Students retrieved successfully", 200, names: studentNames);
        }

        public async Task<CourseRegistrationResponseDto> UpdateCourseRegistrationAsync(int id, UpdateCourseRegistrationDto dto, CancellationToken cancellationToken = default)
        {
            if (id <= 0)
            {
                return RegistrationResponse("Invalid registration ID", 400);
            }

            var existing = await _unitOfWork.CoursesRegistration.GetEntityByIdAsync(id, cancellationToken);
            if (existing == null)
            {
                return RegistrationResponse($"There is no registration with the specified ID: {id}", 404);
            }

            var student = await _unitOfWork.Students.GetEntityByIdAsync(dto.StudentId, cancellationToken);
            if (student == null)
            {
                return RegistrationResponse($"There is no student with the specified ID: {dto.StudentId}", 404);
            }

            var course = await _unitOfWork.Courses.GetEntityByIdAsync(dto.CourseId, cancellationToken);
            if (course == null)
            {
                return RegistrationResponse($"There is no course with the specified ID: {dto.CourseId}", 404);
            }

            await _unitOfWork.CoursesRegistration.UpdateEntityAsync(id, new CourseRegistration
            {
                CourseRegistrationId = id,
                StudentId = dto.StudentId,
                CourseId = dto.CourseId,
                RegistrationDate = dto.RegistrationDate
            });
            await _unitOfWork.SaveChangesAsync();
            return RegistrationResponse("Course registration updated successfully", 200);
        }

        static CourseRegistrationResponseDto RegistrationResponse(string message, int statusCode, List<CourseRegistrationDetailsDto>? registrations = null, List<string?>? names = null)
        {
            return new CourseRegistrationResponseDto
            {
                StatusCode = statusCode,
                Message = message,
                CourseRegistrations = registrations ?? [],
                Names = names ?? []
            };
        }
    }
}
