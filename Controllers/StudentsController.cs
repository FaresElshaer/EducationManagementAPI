using ApiTutorials.DTOs.StudentDTOs;
using ApiTutorials.Models;
using ApiTutorials.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApiTutorials.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class StudentsController(IStudentServices studentServices) : ControllerBase
    {
        private readonly IStudentServices _studentServices = studentServices;

        [HttpGet]
        public async Task<IActionResult> GetStudents()
        {
            if (IsAuthorized(HttpContext))
            {
                var studentResponse = await _studentServices.GetAllStudentsAsync();
                if (studentResponse.StatusCode == 200)
                {
                    return Ok(studentResponse.Students);
                }
                return NotFound(studentResponse.Message);
            }
            return Unauthorized("You are not authorized to access this resource.");
        }

        [HttpGet("{StudentId}")]
        public async Task<IActionResult> GetStudentById(int StudentId)
        {
            var studentResponse = await _studentServices.GetStudentByIdAsync(StudentId);
            if (studentResponse.StatusCode == 200)
            {
                return Ok(studentResponse.Students[0]);
            }
            return NotFound(studentResponse.Message);
        }

        [HttpGet("{UserName}")]
        public async Task<IActionResult> GetStudentByName(string UserName)
        {
            var studentResponse = await _studentServices.GetStudentByNameAsync(UserName);
            if (studentResponse.StatusCode == 200)
            {
                return Ok(studentResponse.Students[0]);
            }
            return NotFound(studentResponse.Message);
        }

        //[HttpPost]
        //public IActionResult CreateStudent([FromBody] CreateStudentDto student)
        //{
        //    var studentResponse = _studentServices.CreateStudent(student);
        //    if (studentResponse.StatusCode == 201)
        //    {
        //        return CreatedAtAction(nameof(GetStudentById), new { StudentId = studentResponse.Students[0].StudentId }, studentResponse.Students[0]);
        //    }
        //    return Ok(studentResponse.Students[0]);
        //}

        [HttpPut("{StudentId}")]
        public async Task<IActionResult> UpdateStudent(int StudentId, [FromBody] UpdateStudentDto student)
        {
            var studentResponse = await _studentServices.UpdateStudentAsync(StudentId, student);
            if (studentResponse.StatusCode != 200)
            {
                return BadRequest(studentResponse.Message);
            }
            return Ok(studentResponse.Students[0]);
        }

        //[HttpDelete("{StudentId}")]
        //public IActionResult DeleteStudent(int StudentId)
        //{
        //    var studentResponse = _studentServices.DeleteStudent(StudentId);
        //    if (studentResponse.StatusCode == 200)
        //    {
        //        return Ok(studentResponse.Message);
        //    }
        //    return BadRequest(studentResponse.Message);
        //}
        static bool IsAuthorized(HttpContext httpContext)
        {
            var userEmail = httpContext.Session.GetString("UserEmail");
            var userRole = httpContext.Session.GetString("UserRole");
            return !string.IsNullOrEmpty(userEmail) &&
                   (userRole == Roles.Admin.ToString() || userRole == Roles.Teacher.ToString());
        }
    }
}
