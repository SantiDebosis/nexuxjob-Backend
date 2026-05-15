using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexuxJob.API.Models;
using NexuxJob.API.Services.Interfaces;

namespace NexuxJob.API.Controllers
{
    [Authorize(Roles = Role.Admin)] // Cambiado de "Admin"
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly IMuroService _muroService;
        private readonly IAuthService _authService;

        public AdminController(IMuroService muroService, IAuthService authService)
        {
            _muroService = muroService;
            _authService = authService;
        }

        [HttpDelete("eliminar-post/{id}")]
        public async Task<ActionResult> EliminarPost(int id)
        {
            await _muroService.EliminarPost(id);
            return Ok("Publicación eliminada por el administrador.");
        }

        [HttpDelete("eliminar-perfil/{userId}")]
        public async Task<ActionResult> EliminarUsuario(string userId)
        {
            await _authService.EliminarPerfilCompleto(userId);
            return Ok("Usuario borrado definitivamente.");
        }
    }
}