using EducationManagementAPIs.DTOs.CourseDTOs;
using EducationManagementAPIs.Models;
using EducationManagementAPIs.Repositories.UnitOfWork;
using EducationManagementAPIs.Services.Interfaces;

namespace EducationManagementAPIs.Services.Implementation
{
    public class CourseResponseDto
    {
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<Course> Courses { get; set; } = [];
    }

    public class CourseServices(IUnitOfWork unitOfWork) : ICourseServices
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<CourseResponseDto> CreateCourseAsync(CreateCourseDto course, CancellationToken cancellationToken = default)
        {
            if (course == null)
            {
                return CourseResponse("Invalid course data", 400, null!);
            }

            var existingCourse = await _unitOfWork.Courses.GetCourseByNameAsync(course.CourseName, cancellationToken);
            if (existingCourse != null)
            {
                return CourseResponse("Course with the same course name already exists", 400, null!);
            }

            var newCourse = new Course { CourseName = course.CourseName };
            await _unitOfWork.Courses.CreateEntityAsync(newCourse, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return CourseResponse("Course created successfully", 201, [newCourse]);
        }

        public async Task<CourseResponseDto> DeleteCourseAsync(int courseId, CancellationToken cancellationToken = default)
        {
            if (courseId <= 0)
            {
                return CourseResponse("Invalid course ID", 400, null!);
            }

            var course = await _unitOfWork.Courses.GetEntityByIdAsync(courseId, cancellationToken);
            if (course == null)
            {
                return CourseResponse($"There is no course with the specified ID: {courseId}", 404, null!);
            }

            await _unitOfWork.Courses.DeleteEntityAsync(course, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return CourseResponse("Course deleted successfully", 200, []);
        }

        public async Task<CourseResponseDto> GetAllCoursesAsync(CancellationToken cancellationToken = default)
        {
            var courses = await _unitOfWork.Courses.GetAllEntitiesAsync(cancellationToken);
            if (courses == null || courses.Count == 0)
            {
                return CourseResponse("No courses found", 400, null!);
            }

            return CourseResponse("Courses retrieved successfully", 200, courses);
        }

        public async Task<CourseResponseDto> GetCourseByIdAsync(int courseId, CancellationToken cancellationToken = default)
        {
            if (courseId <= 0)
            {
                return CourseResponse("Invalid course ID", 400, null!);
            }

            var course = await _unitOfWork.Courses.GetEntityByIdAsync(courseId, cancellationToken);
            if (course == null)
            {
                return CourseResponse($"There is no course with the specified ID: {courseId}", 404, null!);
            }

            return CourseResponse("Course retrieved successfully", 200, [course]);
        }

        public async Task<CourseResponseDto> GetCourseByNameAsync(string courseName, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(courseName))
            {
                return CourseResponse("Invalid course name", 400, null!);
            }

            var course = await _unitOfWork.Courses.GetCourseByNameAsync(courseName, cancellationToken);
            if (course == null)
            {
                return CourseResponse($"There is no course with the specified course name: {courseName}", 404, null!);
            }

            return CourseResponse("Course retrieved successfully", 200, [course]);
        }

        public async Task<CourseResponseDto> UpdateCourseAsync(int courseId, UpdateCourseDto course, CancellationToken cancellationToken = default)
        {
            if (courseId <= 0)
            {
                return CourseResponse("Invalid course ID", 400, null!);
            }

            var existingCourse = await _unitOfWork.Courses.GetEntityByIdAsync(courseId, cancellationToken);
            if (existingCourse == null)
            {
                return CourseResponse($"There is no course with the specified ID: {courseId}", 404, null!);
            }

            await _unitOfWork.Courses.UpdateEntityAsync(courseId, new Course { CourseId = courseId, CourseName = course.CourseName }, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return CourseResponse("Course updated successfully", 200, [existingCourse]);
        }

        static CourseResponseDto CourseResponse(string message, int statusCode, List<Course> courses)
        {
            return new CourseResponseDto
            {
                StatusCode = statusCode,
                Message = message,
                Courses = courses
            };
        }
    }
}
