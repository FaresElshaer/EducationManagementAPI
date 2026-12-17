using EducationManagementAPIs.DTOs.StudentDTOs;
using EducationManagementAPIs.Models;
using EducationManagementAPIs.Repositories.UnitOfWork;
using EducationManagementAPIs.Services.Interfaces;

namespace EducationManagementAPIs.Services.Implementation
{
    public class StudentResponseDto
    {
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<Student> Students { get; set; } = []; // new List<Student>();
    }
    public class StudentServices(IUnitOfWork unitOfWork) : IStudentServices
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<StudentResponseDto> CreateStudentAsync(CreateStudentDto student, CancellationToken cancellationToken = default)
        {
            if (student == null)
            {
                return StudentResponse("Invalid student", 400, null!);
            }

            var newUser = new Student { StudentName = student.StudentName };
            await _unitOfWork.Students.CreateEntityAsync(newUser, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return StudentResponse("Student created successfully", 201, [newUser]);
        }

        public async Task<StudentResponseDto> DeleteStudentAsync(int studentId, CancellationToken cancellationToken = default)
        {
            if (studentId <= 0)
            {
                return StudentResponse("Invalid student ID", 400, null!);
            }

            var student = await _unitOfWork.Students.GetEntityByIdAsync(studentId, cancellationToken);
            if (student == null)
            {
                return StudentResponse($"There is no student with the specified ID: {studentId}", 404, null!);
            }

            await _unitOfWork.Students.DeleteEntityAsync(student, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return StudentResponse("Student deleted successfully", 200, []);
        }

        public async Task<StudentResponseDto> GetAllStudentsAsync(CancellationToken cancellationToken = default)
        {
            var students = await _unitOfWork.Students.GetAllEntitiesAsync(cancellationToken);
            if (students == null || students.Count == 0)
            {
                return StudentResponse("No students found", 400, null!);
            }

            return StudentResponse("Students retrieved successfully", 200, students);
        }

        public async Task<StudentResponseDto> GetStudentByIdAsync(int studentId, CancellationToken cancellationToken = default)
        {
            if (studentId <= 0)
            {
                return StudentResponse("Invalid student ID", 400, null!);
            }

            var student = await _unitOfWork.Students.GetEntityByIdAsync(studentId, cancellationToken);
            if (student == null)
            {
                return StudentResponse($"There is no student with the specified ID: {studentId}", 404, null!);
            }

            return StudentResponse("Student retrieved successfully", 200, [student]);
        }

        public async Task<StudentResponseDto> GetStudentByNameAsync(string studentName, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(studentName))
            {
                return StudentResponse("Invalid student name", 400, null!);
            }

            var student = await _unitOfWork.Students.GetStudentByNameAsync(studentName, cancellationToken);
            if (student == null)
            {
                return StudentResponse($"There is no student with the specified name: {studentName}", 404, null!);
            }

            return StudentResponse("Student retrieved successfully", 200, [student]);
        }

        public async Task<StudentResponseDto> UpdateStudentAsync(int studentId, UpdateStudentDto student, CancellationToken cancellationToken = default)
        {
            if (studentId <= 0)
            {
                return StudentResponse("Invalid student ID", 400, null!);
            }

            var existingStudent = await _unitOfWork.Students.GetEntityByIdAsync(studentId, cancellationToken);
            if (existingStudent == null)
            {
                return StudentResponse($"There is no student with the specified ID: {studentId}", 404, null!);
            }

            await _unitOfWork.Students.UpdateEntityAsync(studentId, new Student { StudentId = studentId, StudentName = student.StudentName }, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return StudentResponse("Student updated successfully", 200, [existingStudent]);
        }

        static StudentResponseDto StudentResponse(string message, int statusCode, List<Student> students)
        {
            return new StudentResponseDto
            {
                StatusCode = statusCode,
                Message = message,
                Students = students
            };
        }
    }
}