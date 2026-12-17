using ApiTutorials.DTOs.AuthDTOs;
using ApiTutorials.Models;
using ApiTutorials.Repositories.GenericRepositories;

namespace ApiTutorials.Repositories.AuthRepositories
{
    public interface IAuthRepository : IGenericRepository<ApplicationUser>
    {
        Task<ApplicationUser> LoginAsync(LoginDto loginDto, CancellationToken cancellationToken = default);
        Task RegisterAsync(RegisterDto registerDto, CancellationToken cancellationToken = default);
        Task LogoutAsync(LogoutDto logoutDto, CancellationToken cancellationToken = default);
    }
}
