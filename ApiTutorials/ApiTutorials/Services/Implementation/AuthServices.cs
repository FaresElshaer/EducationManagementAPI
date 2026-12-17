
using EducationManagementAPIs.DTOs.AuthDTOs;
using EducationManagementAPIs.Models;
using EducationManagementAPIs.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EducationManagementAPIs.Services.Implementation
{
    public class AuthResponseDto
    {
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<string> UserRoles { get; set; } = new();
        public string? Token { get; set; }
    }

    public class AuthServices(
        UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager,
        IConfiguration configuration) : IAuthServices
    {
        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly RoleManager<ApplicationRole> _roleManager = roleManager;
        private readonly IConfiguration _configuration = configuration;

        public async Task<AuthResponseDto> RegisterAsync(
            RegisterDto registerDto,
            CancellationToken cancellationToken = default)
        {
            if (registerDto == null)
                return Response(400, "Invalid registration data.");

            var existingUser = await _userManager.FindByEmailAsync(
                registerDto.UserEmail);

            if (existingUser != null)
                return Response(400, "Email already exists.");

            const string defaultRole = "Student";

            if (!await _roleManager.RoleExistsAsync(defaultRole))
            {
                var roleResult = await _roleManager.CreateAsync(
                    new ApplicationRole
                    {
                        Name = defaultRole,
                        Description = "Student role",
                        CreatedDate = DateTime.UtcNow
                    });

                if (!roleResult.Succeeded)
                {
                    var errors = string.Join(
                        ", ",
                        roleResult.Errors.Select(e => e.Description));

                    return Response(500, errors);
                }
            }

            var user = new ApplicationUser
            {
                UserName = registerDto.UserName,
                Email = registerDto.UserEmail,
                UserAge = registerDto.UserAge
            };

            var createResult = await _userManager.CreateAsync(
                user,
                registerDto.Password);

            if (!createResult.Succeeded)
            {
                var errors = string.Join(
                    ", ",
                    createResult.Errors.Select(e => e.Description));

                return Response(400, errors);
            }

            var roleAssignment = await _userManager.AddToRoleAsync(
                user,
                defaultRole);

            if (!roleAssignment.Succeeded)
            {
                await _userManager.DeleteAsync(user);
                return Response(500, "Could not assign the default role.");
            }

            return new AuthResponseDto
            {
                StatusCode = 201,
                Message = "Registration successful.",
                UserRoles = new List<string> { defaultRole }
            };
        }

        public async Task<AuthResponseDto> LoginAsync(
            LoginDto loginDto,
            CancellationToken cancellationToken = default)
        {
            if (loginDto == null)
                return Response(400, "Invalid login data.");

            var user = await _userManager.FindByEmailAsync(
                loginDto.UserEmail);

            if (user == null)
                return Response(401, "Incorrect email or password.");

            var passwordValid = await _userManager.CheckPasswordAsync(
                user,
                loginDto.Password);

            if (!passwordValid)
                return Response(401, "Incorrect email or password.");

            var roles = await _userManager.GetRolesAsync(user);

            var token = GenerateJwtToken(user, roles);

            return new AuthResponseDto
            {
                StatusCode = 200,
                Message = "Login successful.",
                UserRoles = roles.ToList(),
                Token = token
            };
        }

        private string GenerateJwtToken(
            ApplicationUser user,
            IList<string> roles)
        {
            var jwtSettings = _configuration.GetSection("Jwt");

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings["Key"]!));

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName ?? string.Empty),
                new Claim(ClaimTypes.Email, user.Email ?? string.Empty)
            };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                    Convert.ToDouble(jwtSettings["DurationInMinutes"])),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private static AuthResponseDto Response(
            int statusCode,
            string message)
        {
            return new AuthResponseDto
            {
                StatusCode = statusCode,
                Message = message
            };
        }
    }
}
