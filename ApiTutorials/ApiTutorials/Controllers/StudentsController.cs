
using EducationManagementAPIs.DTOs.StudentDTOs;
using EducationManagementAPIs.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EducationManagementAPIs.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize(Roles = "Admin,Student")]
    public class StudentsController(IStudentServices studentServices) : ControllerBase
    {
        private readonly IStudentServices _studentServices = studentServices;

        [HttpGet]
        public async Task<IActionResult> GetStudents()
        {
            var studentResponse = await _studentServices.GetAllStudentsAsync();

            if (studentResponse.StatusCode == 200)
                return Ok(studentResponse.Students);

            return NotFound(studentResponse.Message);
        }

        [HttpGet("{StudentId}")]
        public async Task<IActionResult> GetStudentById(int StudentId)
        {
            var studentResponse = await _studentServices.GetStudentByIdAsync(StudentId);

            if (studentResponse.StatusCode == 200)
                return Ok(studentResponse.Students[0]);

            return NotFound(studentResponse.Message);
        }

        [HttpGet("{UserName}")]
        public async Task<IActionResult> GetStudentByName(string UserName)
        {
            var studentResponse = await _studentServices.GetStudentByNameAsync(UserName);

            if (studentResponse.StatusCode == 200)
                return Ok(studentResponse.Students[0]);

            return NotFound(studentResponse.Message);
        }

        [HttpPut("{StudentId}")]
        public async Task<IActionResult> UpdateStudent(
            int StudentId,
            [FromBody] UpdateStudentDto student)
        {
            var studentResponse = await _studentServices.UpdateStudentAsync(StudentId, student);

            if (studentResponse.StatusCode != 200)
                return BadRequest(studentResponse.Message);

            return Ok(studentResponse.Students[0]);
        }
    }
}
