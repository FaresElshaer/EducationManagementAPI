using EducationManagementAPIs.DTOs.TeacherDTOs;
using EducationManagementAPIs.Models;
using EducationManagementAPIs.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EducationManagementAPIs.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class TeachersController(
        ITeacherServices teacherServices) : ControllerBase
    {
        private readonly ITeacherServices _teacherServices =
            teacherServices;

        // GET ALL TEACHERS
        [HttpGet]
        public async Task<IActionResult> GetTeachers(
            CancellationToken cancellationToken)
        {
            var response = await _teacherServices
                .GetAllTeachersAsync(cancellationToken);

            if (response.StatusCode == 200)
            {
                return Ok(response.Teachers);
            }

            return NotFound(response.Message);
        }

        // GET TEACHER BY ID
        [HttpGet("{teacherId:int}")]
        public async Task<IActionResult> GetTeacherById(
            int teacherId,
            CancellationToken cancellationToken)
        {
            var response = await _teacherServices
                .GetTeacherByIdAsync(teacherId, cancellationToken);

            if (response.StatusCode == 200)
            {
                return Ok(response.Teachers[0]);
            }

            if (response.StatusCode == 400)
            {
                return BadRequest(response.Message);
            }

            return NotFound(response.Message);
        }

        // GET TEACHER BY NAME
        [HttpGet("{teacherName}")]
        public async Task<IActionResult> GetTeacherByName(
            string teacherName,
            CancellationToken cancellationToken)
        {
            var response = await _teacherServices
                .GetTeacherByNameAsync(teacherName, cancellationToken);

            if (response.StatusCode == 200)
            {
                return Ok(response.Teachers[0]);
            }

            if (response.StatusCode == 400)
            {
                return BadRequest(response.Message);
            }

            return NotFound(response.Message);
        }

        // CREATE TEACHER
        [HttpPost]
        public async Task<IActionResult> CreateTeacher(
            [FromBody] CreateTeacherDto teacher,
            CancellationToken cancellationToken)
        {
            if (!IsAuthorized(HttpContext))
            {
                return Unauthorized(
                    "You are not authorized to create a teacher.");
            }

            var response = await _teacherServices
                .CreateTeacherAsync(teacher, cancellationToken);

            if (response.StatusCode == 201)
            {
                return CreatedAtAction(
                    nameof(GetTeacherById),
                    new { teacherId = response.Teachers[0].TeacherId },
                    response.Teachers[0]);
            }

            return BadRequest(response.Message);
        }

        // UPDATE TEACHER
        [HttpPut("{teacherId:int}")]
        public async Task<IActionResult> UpdateTeacher(
            int teacherId,
            [FromBody] UpdateTeacherDto teacher,
            CancellationToken cancellationToken)
        {
            if (!IsAuthorized(HttpContext))
            {
                return Unauthorized(
                    "You are not authorized to update a teacher.");
            }

            var response = await _teacherServices
                .UpdateTeacherAsync(
                    teacherId, teacher, cancellationToken);

            if (response.StatusCode == 200)
            {
                return Ok(response.Teachers[0]);
            }

            if (response.StatusCode == 400)
            {
                return BadRequest(response.Message);
            }

            return NotFound(response.Message);
        }

        // DELETE TEACHER
        [HttpDelete("{teacherId:int}")]
        public async Task<IActionResult> DeleteTeacher(
            int teacherId,
            CancellationToken cancellationToken)
        {
            if (!IsAuthorized(HttpContext))
            {
                return Unauthorized(
                    "You are not authorized to delete a teacher.");
            }

            var response = await _teacherServices
                .DeleteTeacherAsync(teacherId, cancellationToken);

            if (response.StatusCode == 200)
            {
                return Ok(response.Message);
            }

            if (response.StatusCode == 400)
            {
                return BadRequest(response.Message);
            }

            return NotFound(response.Message);
        }

        private static bool IsAuthorized(HttpContext httpContext)
        {
            var userEmail = httpContext.Session.GetString("UserEmail");
            var userRole = httpContext.Session.GetString("UserRole");

            return !string.IsNullOrEmpty(userEmail) &&
                (userRole == "Admin" ||
                 userRole == "Teacher");
        }
    }
}