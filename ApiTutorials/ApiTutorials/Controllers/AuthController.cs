using EducationManagementAPIs.DTOs.AuthDTOs;
using EducationManagementAPIs.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EducationManagementAPIs.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AuthController(
        IAuthServices authServices,
        ILogger<AuthController> logger) : ControllerBase
    {
        private readonly IAuthServices _authServices = authServices;
        private readonly ILogger<AuthController> _logger = logger;

        [HttpPost]
        [HttpPost]
        public async Task<IActionResult> Register(
    [FromBody] RegisterDto registerDto)
        {
            var response = await _authServices.RegisterAsync(registerDto);

            return StatusCode(response.StatusCode, response);
        }

        [HttpPost]
        public async Task<IActionResult> Login(
            [FromBody] LoginDto loginDto)
        {
            _logger.LogInformation(
                "Login attempt for user: {UserEmail}",
                loginDto.UserEmail);

            var response = await _authServices.LoginAsync(loginDto);

            if (response.StatusCode != 200)
            {
                _logger.LogWarning(
                    "Login failed for user: {UserEmail}",
                    loginDto.UserEmail);
            }

            return StatusCode(response.StatusCode, response);
        }
    }
}
