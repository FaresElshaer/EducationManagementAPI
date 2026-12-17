using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace EducationManagementAPIs.Controllers
{
    [Authorize]
    public class TestAuthrizationController
    {
        // Any authenticated user can access this endpoint
        [Authorize]
        [HttpGet]
        public IActionResult TestAuth()
        {
            return Ok("You are authenticated!");
        }

        // Only Admin can access
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult AdminOnly()
        {
            return Ok("Welcome Admin!");
        }

        // Only Student can access
        [Authorize(Roles = "Student")]
        [HttpGet]
        public IActionResult StudentOnly()
        {
            return Ok("Welcome Student!");
        }

        private IActionResult Ok(string v)
        {
            throw new NotImplementedException();
        }

        // Only Admin or Teacher can access
        [Authorize(Roles = "Admin,Teacher")]
        [HttpGet]
        public IActionResult AdminOrTeacher()
        {
            return Ok("Welcome Admin or Teacher!");
        }
    }
}
