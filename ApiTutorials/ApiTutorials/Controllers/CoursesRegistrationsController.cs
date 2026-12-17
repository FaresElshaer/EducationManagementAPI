using EducationManagementAPIs.DTOs.CourseRegistrationDTOs;
using EducationManagementAPIs.Models;
using EducationManagementAPIs.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EducationManagementAPIs.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CoursesRegistrationsController(ICourseRegistrationServices registrationServices) : ControllerBase
    {
        private readonly ICourseRegistrationServices _registrationServices = registrationServices;

        [HttpGet]
        public async Task<IActionResult> GetCoursesRegistrations()
        {
            if (IsAuthorized(HttpContext))
            {
                var response = await _registrationServices.GetCoursesRegistrationsAsync();
                if (response.StatusCode == 200)
                {
                    return Ok(response.CourseRegistrations);
                }
            }
            return Unauthorized("You are not authorized to access this resource.");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCourseRegistrationById(int id)
        {
            if (IsAuthorized(HttpContext))
            {
                var response = await _registrationServices.GetCourseRegistrationByIdAsync(id);
                if (response.StatusCode == 200)
                {
                    return Ok(response.CourseRegistrations[0]);
                }
                return NotFound(response.Message);
            }
            return Unauthorized("You are not authorized to access this resource.");
        }

        [HttpGet("{courseName}")]
        public async Task<IActionResult> GetStudentsByCourseName(string courseName)
        {
            if (IsAuthorized(HttpContext))
            {
                var response = await _registrationServices.GetStudentsByCourseNameAsync(courseName);
                if (response.StatusCode == 200)
                {
                    return Ok(response.Names);
                }
                return BadRequest(response.Message);
            }
            return Unauthorized("You are not authorized to access this resource.");
        }

        [HttpGet("{studentName}")]
        public async Task<IActionResult> GetCourseByStudentName(string studentName)
        {
            var response = await _registrationServices.GetCourseByStudentNameAsync(studentName);
            if (response.StatusCode == 200)
            {
                return Ok(response.Names);
            }
            return BadRequest(response.Message);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCourseRegistration([FromBody] CreateCourseRegistrationDto dto)
        {
            var response = await _registrationServices.CreateCourseRegistrationAsync(dto);
            if (response.StatusCode == 201)
            {
                return Ok(response.Message);
            }
            return BadRequest(response.Message);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCourseRegistration(int id, [FromBody] UpdateCourseRegistrationDto dto)
        {
            var response = await _registrationServices.UpdateCourseRegistrationAsync(id, dto);
            if (response.StatusCode == 200)
            {
                return Ok(response.Message);
            }
            return BadRequest(response.Message);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCourseRegistration(int id)
        {
            var response = await _registrationServices.DeleteCourseRegistrationAsync(id);
            if (response.StatusCode == 200)
            {
                return Ok(response.Message);
            }
            return BadRequest(response.Message);
        }

        static bool IsAuthorized(HttpContext httpContext)
        {
            var userEmail = httpContext.Session.GetString("UserEmail");
            var userRole = httpContext.Session.GetString("UserRole");
            return !string.IsNullOrEmpty(userEmail) &&
                   (userRole == "Admin" || userRole == "Teacher");
        }
    }
}
