using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexuxJob.API.Services.Interfaces;

[Authorize(Roles = "Admin")]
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
        // RF-S03: El Admin puede moderar contenido
        await _muroService.EliminarPost(id);
        return Ok("Publicación eliminada por el administrador.");
    }

    [HttpDelete("eliminar-perfil/{userId}")]
    public async Task<ActionResult> EliminarUsuario(string userId)
    {
        // RF-A02: Capacidad de eliminar perfiles definitivamente
        await _authService.EliminarPerfilCompleto(userId);
        return Ok("Usuario y sus datos relacionados han sido borrados.");
    }
}