using ApiTutorials.DTOs.CourseDTOs;
using ApiTutorials.Models;
using ApiTutorials.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApiTutorials.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CoursesController(ICourseServices courseServices) : ControllerBase
    {
        private readonly ICourseServices _courseServices = courseServices;

        [HttpGet]
        public async Task<IActionResult> GetCourses()
        {
            var courseResponse = await _courseServices.GetAllCoursesAsync();
            if (courseResponse.StatusCode == 200)
            {
                return Ok(courseResponse.Courses);
            }
            return NotFound(courseResponse.Message);
        }

        [HttpGet("{CourseId}")]
        public async Task<IActionResult> GetCourseByCourseId(int CourseId)
        {
            var courseResponse = await _courseServices.GetCourseByIdAsync(CourseId);
            if (courseResponse.StatusCode == 200)
            {
                return Ok(courseResponse.Courses[0]);
            }
            return NotFound(courseResponse.Message);
        }

        [HttpGet("{CourseName}")]
        public async Task<IActionResult> GetCourseByName(string CourseName)
        {
            var courseResponse = await _courseServices.GetCourseByNameAsync(CourseName);
            if (courseResponse.StatusCode == 200)
            {
                return Ok(courseResponse.Courses[0]);
            }
            return NotFound(courseResponse.Message);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCourse([FromBody] CreateCourseDto course)
        {
            if (IsAuthorized(HttpContext))
            {
                var courseResponse = await _courseServices.CreateCourseAsync(course);
                if (courseResponse.StatusCode == 201)
                {
                    return CreatedAtAction(nameof(GetCourseByCourseId), new { CourseId = courseResponse.Courses[0].CourseId }, courseResponse.Courses[0]);
                }
                return BadRequest(courseResponse.Message);
            }
            return Unauthorized("You are not authorized to create a course.");
        }

        [HttpPut("{CourseId}")]
        public async Task<IActionResult> UpdateCourse(int CourseId, [FromBody] UpdateCourseDto course)
        {
            if (IsAuthorized(HttpContext))
            {
                var courseResponse = await _courseServices.UpdateCourseAsync(CourseId, course);
                if (courseResponse.StatusCode != 200)
                {
                    return BadRequest(courseResponse.Message);
                }
                return Ok(courseResponse.Courses[0]);
            }
            return Unauthorized("You are not authorized to update a course.");
        }

        [HttpDelete("{CourseId}")]
        public async Task<IActionResult> DeleteCourse(int CourseId)
        {
            if (IsAuthorized(HttpContext))
            {
                var courseResponse = await _courseServices.DeleteCourseAsync(CourseId);
                if (courseResponse.StatusCode == 200)
                {
                    return Ok(courseResponse.Message);
                }
                return BadRequest(courseResponse.Message);
            }
            return Unauthorized("You are not authorized to delete a course.");
        }

        static bool IsAuthorized(HttpContext httpContext)
        {
            var userEmail = httpContext.Session.GetString("UserEmail");
            var userRole = httpContext.Session.GetString("UserRole");
            return !string.IsNullOrEmpty(userEmail) &&
                   (userRole == Roles.Admin.ToString() || userRole == Roles.Teacher.ToString());
        }
    }
}
