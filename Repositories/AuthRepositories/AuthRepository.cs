using ApiTutorials.Data;
using ApiTutorials.DTOs.AuthDTOs;
using ApiTutorials.Models;
using ApiTutorials.Repositories.GenericRepositories;
using Microsoft.EntityFrameworkCore;

namespace ApiTutorials.Repositories.AuthRepositories
{
    public class AuthRepository(ApplicationDbContext context) : GenericRepository<ApplicationUser>(context), IAuthRepository
    {
        private readonly ApplicationDbContext _context = context;

        public async Task<ApplicationUser> LoginAsync(LoginDto loginDto, CancellationToken cancellationToken = default)
        {
            return await _context.ApplicationUsers.FirstOrDefaultAsync(u => u.Email == loginDto.UserEmail && u.Password == loginDto.Password, cancellationToken)!;
        }

        public async Task LogoutAsync(LogoutDto logoutDto, CancellationToken cancellationToken = default)
        {
            var user = await _context.ApplicationUsers.FirstOrDefaultAsync(u => u.Email == logoutDto.UserEmail, cancellationToken);
            _context.ApplicationUsers.Remove(user!);
        }

        public async Task RegisterAsync(RegisterDto registerDto, CancellationToken cancellationToken = default)
        {
            _context.ApplicationUsers.Add(new ApplicationUser
            {
                Email = registerDto.UserEmail,
                Password = registerDto.Password,
                UserAge = registerDto.UserAge,
                UserName = registerDto.UserName,
                Role = registerDto.Role
            });
        }
    }
}
