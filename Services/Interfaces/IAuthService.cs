using NexuxJob.API.DTOs.Auth;
using NexuxJob.API.DTOs.Auth;

namespace NexuxJob.API.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto?> RegisterUser(RegisterDto registerDto);
        Task<AuthResponseDto?> Login(LoginDto loginDto);
        Task<bool> EliminarPerfilCompleto(string userId);
    }
}