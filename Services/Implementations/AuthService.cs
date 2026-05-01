using NexuxJob.API.Repositories.Interfaces; // Agregué este para IGenericRepository
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;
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
            // Validar si el usuario ya existe antes de registrar
            var existe = await _userRepo.GetFirstOrDefaultAsync(u => u.Email == dto.Email);
            if (existe != null) return null;

            // RNF-01: Encriptación con BCrypt
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            var nuevoUsuario = new Usuario
            {
                Email = dto.Email,
                PasswordHash = passwordHash,
                Role = dto.Role, // Candidato o Empresa
                Nombre = dto.Nombre
            };

            await _userRepo.AddAsync(nuevoUsuario);

            // Retornamos el login para que el usuario quede autenticado al registrarse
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

        public Task<bool> EliminarPerfilCompleto(string userId)
        {
            throw new NotImplementedException();
        }
    }
}