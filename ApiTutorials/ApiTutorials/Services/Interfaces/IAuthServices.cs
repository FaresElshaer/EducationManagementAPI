
using EducationManagementAPIs.DTOs.AuthDTOs;
using EducationManagementAPIs.Services.Implementation;

namespace EducationManagementAPIs.Services.Interfaces
{
    public interface IAuthServices
    {
        Task<AuthResponseDto> RegisterAsync(
            RegisterDto registerDto,
            CancellationToken cancellationToken = default);

        Task<AuthResponseDto> LoginAsync(
            LoginDto loginDto,
            CancellationToken cancellationToken = default);
    }
}
