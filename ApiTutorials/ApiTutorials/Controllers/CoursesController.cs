
using EducationManagementAPIs.DTOs.CourseDTOs;
using EducationManagementAPIs.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EducationManagementAPIs.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    public class CoursesController(ICourseServices courseServices) : ControllerBase
    {
        private readonly ICourseServices _courseServices = courseServices;

        // Public endpoint
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetCourses()
        {
            var response = await _courseServices.GetAllCoursesAsync();

            if (response.StatusCode == 200)
                return Ok(response.Courses);

            return NotFound(response.Message);
        }

        // Public endpoint
        [HttpGet("{CourseId}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetCourseByCourseId(int CourseId)
        {
            var response = await _courseServices.GetCourseByIdAsync(CourseId);

            if (response.StatusCode == 200)
                return Ok(response.Courses[0]);

            return NotFound(response.Message);
        }

        // Public endpoint
        [HttpGet("{CourseName}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetCourseByName(string CourseName)
        {
            var response = await _courseServices.GetCourseByNameAsync(CourseName);

            if (response.StatusCode == 200)
                return Ok(response.Courses[0]);

            return NotFound(response.Message);
        }

        // Admin OR Teacher
        [HttpPost]
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<IActionResult> CreateCourse(
            [FromBody] CreateCourseDto course)
        {
            var response = await _courseServices.CreateCourseAsync(course);

            if (response.StatusCode == 201)
            {
                return CreatedAtAction(
                    nameof(GetCourseByCourseId),
                    new { CourseId = response.Courses[0].CourseId },
                    response.Courses[0]);
            }

            return BadRequest(response.Message);
        }

        // Admin OR Teacher
        [HttpPut("{CourseId}")]
        [Authorize(Roles = "Admin,Teacher")]
        public async Task<IActionResult> UpdateCourse(
            int CourseId,
            [FromBody] UpdateCourseDto course)
        {
            var response = await _courseServices.UpdateCourseAsync(CourseId, course);

            if (response.StatusCode != 200)
                return BadRequest(response.Message);

            return Ok(response.Courses[0]);
        }

        // Admin only
        [HttpDelete("{CourseId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteCourse(int CourseId)
        {
            var response = await _courseServices.DeleteCourseAsync(CourseId);

            if (response.StatusCode == 200)
                return Ok(response.Message);

            return BadRequest(response.Message);
        }
    }
}
