using ApiTutorials.DTOs.AuthDTOs;
using ApiTutorials.Services.Implementation;

namespace ApiTutorials.Services.Interfaces
{
    public interface IAuthServices
    {
        Task<AuthResponseDto> LoginAsync(LoginDto loginDto, CancellationToken cancellationToken = default);
        Task<AuthResponseDto> LogoutAsync(LogoutDto logoutDto, CancellationToken cancellationToken = default);
        Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto, CancellationToken cancellationToken = default);
    }
}
