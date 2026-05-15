using Microsoft.Extensions.Configuration;
using NexuxJob.API.DTOs.Auth;
using NexuxJob.API.Helpers;
using NexuxJob.API.Models;
using NexuxJob.API.Repositories.Interfaces;
using NexuxJob.API.Services.Interfaces;

namespace NexuxJob.API.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IGenericRepository<Usuario> _userRepo;
        private readonly IConfiguration _config;

        public AuthService(IGenericRepository<Usuario> userRepo, IConfiguration config)
        {
            _userRepo = userRepo;
            _config = config;
        }

        public async Task<AuthResponseDto?> RegisterUser(RegisterDto dto)
        {
            var existe = await _userRepo.GetFirstOrDefaultAsync(u => u.Email == dto.Email);
            if (existe != null) return null;

            // RNF-01: Encriptación de contraseña
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            var nuevoUsuario = new Usuario
            {
                Nombre = dto.Nombre,
                Apellido = dto.Apellido,
                Email = dto.Email,
                PasswordHash = passwordHash,
                Role = dto.Role // Se asigna el valor (ej: Role.Candidato)
            };

            await _userRepo.AddAsync(nuevoUsuario);

            return await Login(new LoginDto { Email = dto.Email, Password = dto.Password });
        }

        public async Task<AuthResponseDto?> Login(LoginDto dto)
        {
            var user = await _userRepo.GetFirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return null;

            return new AuthResponseDto
            {
                Token = JwtHelper.GenerateToken(user, _config),
                Email = user.Email,
                Role = user.Role
            };
        }

        public async Task<bool> EliminarPerfilCompleto(string userId)
        {
            // RF-A02: Eliminación definitiva de perfil
            var user = await _userRepo.GetFirstOrDefaultAsync(u => u.Id.ToString() == userId);
            if (user == null) return false;

            await _userRepo.DeleteAsync(user);
            return true;
        }
    }
}