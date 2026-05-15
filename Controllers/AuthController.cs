using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using System;
using NexuxJob.API.DTOs.Auth;
using NexuxJob.API.Services.Interfaces;
using NexuxJob.API.Models; // Agregado para validaciones de Role si fueran necesarias

namespace NexuxJob.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto registerDto)
        {
            // Opcional: Podrías validar aquí que el registerDto.Role 
            // coincida con Role.Candidato o Role.Empresa antes de llamar al servicio.

            var response = await _authService.RegisterUser(registerDto);

            if (response == null)
                return BadRequest("El email ya está registrado.");

            SetTokenCookie(response.Token);

            return Ok(response);
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> Login(LoginDto loginDto)
        {
            var response = await _authService.Login(loginDto);

            if (response == null)
                return Unauthorized("Credenciales inválidas.");

            // Guardamos el token en una Cookie HttpOnly por seguridad
            SetTokenCookie(response.Token);

            return Ok(response);
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            Response.Cookies.Delete("X-Access-Token");
            return Ok(new { message = "Sesión cerrada correctamente" });
        }

        // Helper para centralizar la creación de la cookie
        private void SetTokenCookie(string token)
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,   // Protección XSS
                Expires = DateTime.Now.AddDays(7),
                Secure = true,     // Solo HTTPS
                SameSite = SameSiteMode.Strict, // Protección CSRF
                Path = "/"
            };

            Response.Cookies.Append("X-Access-Token", token, cookieOptions);
        }
    }
}