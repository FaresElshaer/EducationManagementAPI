using ApiTutorials.DTOs.AuthDTOs;
using ApiTutorials.Models;
using ApiTutorials.Repositories.UnitOfWork;
using ApiTutorials.Services.Interfaces;

namespace ApiTutorials.Services.Implementation
{
    public class AuthResponseDto
    {
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public Roles UserRole { get; set; }
    }
    public class AuthServices(IUnitOfWork unitOfWork) : IAuthServices
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        public async Task<AuthResponseDto> LoginAsync(LoginDto loginDto, CancellationToken cancellationToken = default)
        {
            if (loginDto == null)
            {
                return AuthResponse(400, "Invalid login data", Roles.None);
            }

            var user = await _unitOfWork.AuthRepository.LoginAsync(loginDto, cancellationToken);

            if (user == null)
            {
                return AuthResponse(401, "Incorrect username or password", Roles.None);
            }

            return AuthResponse(200, "Login successful", user.Role);
        }

        public async Task<AuthResponseDto> LogoutAsync(LogoutDto logoutDto, CancellationToken cancellationToken = default)
        {
            if (logoutDto == null)
            {
                return AuthResponse(400, "Invalid logout data", Roles.None);
            }
            await _unitOfWork.AuthRepository.LogoutAsync(logoutDto, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return AuthResponse(200, "Logout successful", Roles.None);
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto, CancellationToken cancellationToken = default)
        {
            if (registerDto == null)
            {
                return AuthResponse(400, "Invalid registration data", Roles.None);
            }
            await _unitOfWork.AuthRepository.RegisterAsync(registerDto, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            var createdUser = (await _unitOfWork.AuthRepository.GetAllEntitiesAsync(cancellationToken)).LastOrDefault();
            if (createdUser == null)
            {
                return AuthResponse(500, "User registration failed", Roles.None);
            }
            return AuthResponse(201, "Registration successful", createdUser!.Role);
        }

        static AuthResponseDto AuthResponse(int statusCode, string message, Roles userRole)
        {
            return new AuthResponseDto()
            {
                StatusCode = statusCode,
                Message = message,
                UserRole = userRole
            };
        }
    }
}
