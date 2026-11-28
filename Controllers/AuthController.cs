using ApiTutorials.DTOs.AuthDTOs;
using ApiTutorials.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApiTutorials.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AuthController(IAuthServices authServices, ILogger<AuthController> logger) : ControllerBase
    {
        private readonly IAuthServices _authServices = authServices;
        private readonly ILogger<AuthController> _logger = logger;

        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            _logger.LogInformation("Login attempt for user: {UserEmail}", loginDto.UserEmail);
            var response = await _authServices.LoginAsync(loginDto);
            if (response.StatusCode == 200)
            {
                HttpContext.Session.SetString("UserEmail", loginDto.UserEmail);
                HttpContext.Session.SetString("UserRole", response.UserRole.ToString());
                _logger.LogInformation("User {UserEmail} logged in successfully with role {UserRole}", loginDto.UserEmail, response.UserRole);
                return Ok(response);
            }
            _logger.LogWarning("Login failed for user: {UserEmail}", loginDto.UserEmail);
            return Unauthorized(response.Message);
        }

        [HttpPost]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            var response = await _authServices.RegisterAsync(registerDto);
            if (response.StatusCode == 201)
            {
                HttpContext.Session.SetString("UserEmail", registerDto.UserEmail);
                HttpContext.Session.SetString("UserRole", response.UserRole.ToString());
                return Ok(response);
            }
            return BadRequest(response.Message);
        }

        [HttpPost]
        public async Task<IActionResult> Logout([FromBody] LogoutDto logoutDto)
        {
            var response = await _authServices.LogoutAsync(logoutDto);
            if (response.StatusCode == 200)
            {
                HttpContext.Session.Remove("UserEmail");
                HttpContext.Session.Remove("UserRole");
                return Ok(response);
            }
            return Unauthorized(response.Message);
        }
    }
}
